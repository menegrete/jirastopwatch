/**
 * Copyright 2023 Y. Meyer-Norwood
 * Copyright 2020 Dan Tulloh
 * Copyright 2016 Carsten Gehling
 *
 * For a full list of contributing authors, see:
 *
 *     https://jirastopwatch.com/contributors
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at:
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace StopWatch
{
    internal class JiraClient : IJiraOperations
    {
        public bool SessionValid { get; private set; }

        public string ErrorMessage { get; private set; }

        #region public methods
        public JiraClient(IJiraApiRequestFactory jiraApiRequestFactory, IJiraApiRequester jiraApiRequester)
        {
            this.jiraApiRequestFactory = jiraApiRequestFactory;
            this.jiraApiRequester = jiraApiRequester;

            SessionValid = false;
            ErrorMessage = "";
        }


        /// <summary>
        /// Sets the credentials and reads the server's time tracking
        /// configuration with them; null when that fails.
        /// </summary>
        public TimeTrackingConfiguration Authenticate(string username, string apiToken)
        {
            SessionValid = false;
            jiraApiRequester.SetAuthentication(username, apiToken);
            return GetTimeTrackingConfiguration();
        }


        public bool ValidateSession()
        {
            SessionValid = false;

            var request = jiraApiRequestFactory.CreateValidateSessionRequest();
            try
            {
                jiraApiRequester.DoAuthenticatedRequest<object>(request);
                SessionValid = true;
                return true;
            }
            catch (RequestDeniedException)
            {
                ErrorMessage = jiraApiRequester.ErrorMessage;
                return false;
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                // No credentials to validate a session with yet - not a
                // connection failure, just nothing to report as connected.
                return false;
            }
        }



        public IssueSummaryResult GetIssueSummary(string key, bool addProjectName)
        {
            var request = jiraApiRequestFactory.CreateGetIssueSummaryRequest(key);
            try
            {
                var issue = jiraApiRequester.DoAuthenticatedRequest<Issue>(request).Fields;

                bool isSubtask = issue.IssueType?.Subtask == true;
                string parentSummary = issue.Parent?.Fields?.Summary;
                string parentKey = isSubtask ? issue.Parent?.Key : null;

                string summary = issue.Summary;
                if (isSubtask && !string.IsNullOrEmpty(parentSummary))
                    summary = parentSummary + " / " + summary;

                return new IssueSummaryResult
                {
                    Summary = addProjectName ? issue.Project.Name + ": " + summary : summary,
                    ParentKey = parentKey ?? "",
                    StatusName = issue.Status?.Name ?? "",
                    StatusCategory = ToStatusCategory(issue.Status)
                };
            }
            catch (RequestDeniedException)
            {
                return new IssueSummaryResult();
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                return new IssueSummaryResult();
            }
        }

        /// <summary>
        /// Maps Jira's status category key. A status whose category is missing
        /// or unknown still is a status, so it reads as to-do rather than none.
        /// </summary>
        private static IssueStatusCategory ToStatusCategory(StatusFields status)
        {
            if (string.IsNullOrEmpty(status?.Name))
                return IssueStatusCategory.None;

            switch (status.StatusCategory?.Key)
            {
                case "indeterminate":
                    return IssueStatusCategory.InProgress;
                case "done":
                    return IssueStatusCategory.Done;
                default:
                    return IssueStatusCategory.ToDo;
            }
        }

        public TimetrackingFields GetIssueTimetracking(string key)
        {
            var request = jiraApiRequestFactory.CreateGetIssueTimetrackingRequest(key);
            try
            {
                return jiraApiRequester.DoAuthenticatedRequest<Issue>(request).Fields.Timetracking;
            }
            catch (RequestDeniedException)
            {
                return null;
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                return null;
            }
        }


        public TimeTrackingConfiguration GetTimeTrackingConfiguration()
        {
            var request = jiraApiRequestFactory.CreateGetConfigurationRequest();
            try
            {
                return jiraApiRequester.DoAuthenticatedRequest<JiraConfiguration>(request).timeTrackingConfiguration;
            }
            catch (RequestDeniedException)
            {
                return null;
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                return null;
            }
        }

        public JiraResult<string> PostWorklog(string key, DateTimeOffset startTime, TimeSpan time, string comment, EstimateUpdateMethods estimateUpdateMethod, string estimateUpdateValue)
        {
            var request = jiraApiRequestFactory.CreatePostWorklogRequest(key, startTime, time, comment, estimateUpdateMethod, estimateUpdateValue);
            return Execute(() => jiraApiRequester.DoAuthenticatedRequest<CreatedWorklog>(request)?.Id ?? "");
        }


        public JiraResult PostComment(string key, string comment)
        {
            var request = jiraApiRequestFactory.CreatePostCommentRequest(key, comment);
            return Execute<object>(() => jiraApiRequester.DoAuthenticatedRequest<object>(request));
        }


        public JiraResult<IReadOnlyList<JiraIssueInfo>> SearchIssues(string jql)
        {
            return Execute<IReadOnlyList<JiraIssueInfo>>(() =>
            {
                var issues = new List<JiraIssueInfo>();
                string nextPageToken = null;
                do
                {
                    var request = jiraApiRequestFactory.CreateSearchIssuesRequest(jql, nextPageToken);
                    SearchResults page = jiraApiRequester.DoAuthenticatedRequest<SearchResults>(request);
                    if (page?.Issues != null)
                        issues.AddRange(page.Issues.Select(ToIssueInfo));

                    nextPageToken = page?.NextPageToken;
                } while (!string.IsNullOrEmpty(nextPageToken));

                return issues;
            });
        }


        public JiraResult<IReadOnlyList<JiraIssueInfo>> GetSubtasks(string parentKey)
        {
            return SearchIssues(string.Format("parent = \"{0}\"", parentKey.Trim().Replace("\"", "\\\"")));
        }


        public JiraResult<IReadOnlyList<JiraIssueType>> GetSubtaskTypes(string projectKey)
        {
            var request = jiraApiRequestFactory.CreateGetProjectRequest(projectKey);
            return Execute<IReadOnlyList<JiraIssueType>>(() =>
            {
                ProjectDetails project = jiraApiRequester.DoAuthenticatedRequest<ProjectDetails>(request);
                return (project?.IssueTypes ?? new List<IssueTypeFields>())
                    .Where(t => t.Subtask)
                    .Select(t => new JiraIssueType { Id = t.Id ?? "", Name = t.Name ?? "" })
                    .ToList();
            });
        }


        public JiraResult<string> CreateSubtask(string parentKey, string summary, string issueTypeId)
        {
            // Jira wants the project alongside the parent, and a key is always PROJECT-NUMBER.
            int dash = parentKey?.LastIndexOf('-') ?? -1;
            if (dash <= 0)
                return JiraResult<string>.Fail(JiraFailureReason.Validation, string.Format("'{0}' is not an issue key.", parentKey));

            var request = jiraApiRequestFactory.CreateCreateSubtaskRequest(parentKey.Substring(0, dash), parentKey, summary, issueTypeId);
            return Execute(() => jiraApiRequester.DoAuthenticatedRequest<CreatedIssue>(request)?.Key ?? "");
        }


        public AvailableTransitions GetAvailableTransitions(string key)
        {
            var request = jiraApiRequestFactory.CreateGetAvailableTransitions(key);
            try
            {
                return jiraApiRequester.DoAuthenticatedRequest<AvailableTransitions>(request);
            }
            catch (RequestDeniedException)
            {
                return null;
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                return null;
            }
        }


        public bool DoTransition(string key, int transitionId)
        {
            var request = jiraApiRequestFactory.CreateDoTransition(key, transitionId);
            try
            {
                jiraApiRequester.DoAuthenticatedRequest<object>(request);
                return true;
            }
            catch (RequestDeniedException)
            {
                return false;
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                return false;
            }
        }
        #endregion

        #region private members
        /// <summary>
        /// Runs a request and folds its exceptions into the result, keeping what
        /// Jira said about why it failed.
        /// </summary>
        private static JiraResult<T> Execute<T>(Func<T> action)
        {
            try
            {
                return JiraResult<T>.Ok(action());
            }
            catch (RequestDeniedException ex)
            {
                return JiraResult<T>.Fail(JiraErrors.ReasonFor(ex), JiraErrors.MessageFor(ex));
            }
            catch (UsernameAndApiTokenNotSetException)
            {
                return JiraResult<T>.Fail(JiraFailureReason.Unauthorized, "No Jira username and API token are set.");
            }
        }


        private static JiraIssueInfo ToIssueInfo(Issue issue)
        {
            IssueFields fields = issue.Fields;
            return new JiraIssueInfo
            {
                Key = issue.Key ?? "",
                Summary = fields?.Summary ?? "",
                IssueTypeId = fields?.IssueType?.Id ?? "",
                IssueTypeName = fields?.IssueType?.Name ?? "",
                IsSubtask = fields?.IssueType?.Subtask == true,
                ParentKey = fields?.Parent?.Key ?? "",
                ProjectKey = fields?.Project?.Key ?? "",
                Status = fields?.Status?.Name ?? ""
            };
        }


        private IJiraApiRequestFactory jiraApiRequestFactory;
        private IJiraApiRequester jiraApiRequester;
        #endregion
    }
}
