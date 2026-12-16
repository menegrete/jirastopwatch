using System;
using System.Collections.Generic;

namespace StopWatch
{
    /// <summary>
    /// The Jira of the active connection. Handed out once and kept, while the
    /// client behind it is replaced on every connection change. A client is
    /// never re-pointed, so a request in flight ends where it started.
    ///
    /// Calls that belong together have to share one client, taken with
    /// <see cref="JiraOperationsExtensions.Pinned"/>, or a connection change
    /// could split them between two Jiras.
    /// </summary>
    internal class ActiveJiraOperations : IJiraOperations
    {
        private volatile IJiraOperations current;

        public ActiveJiraOperations(IJiraOperations current)
        {
            Current = current;
        }


        public IJiraOperations Current
        {
            get { return current; }
            set { current = value ?? throw new ArgumentNullException(nameof(value)); }
        }


        public bool SessionValid
        {
            get { return current.SessionValid; }
        }

        public IssueSummaryResult GetIssueSummary(string key, bool addProjectName) => current.GetIssueSummary(key, addProjectName);

        public TimetrackingFields GetIssueTimetracking(string key) => current.GetIssueTimetracking(key);

        public JiraResult<string> PostWorklog(string key, DateTimeOffset startTime, TimeSpan time, string comment, EstimateUpdateMethods estimateUpdateMethod, string estimateUpdateValue) =>
            current.PostWorklog(key, startTime, time, comment, estimateUpdateMethod, estimateUpdateValue);

        public JiraResult PostComment(string key, string comment) => current.PostComment(key, comment);

        public JiraResult<IReadOnlyList<JiraIssueInfo>> SearchIssues(string jql) => current.SearchIssues(jql);

        public JiraResult<IReadOnlyList<JiraIssueInfo>> GetSubtasks(string parentKey) => current.GetSubtasks(parentKey);

        public JiraResult<IReadOnlyList<JiraIssueType>> GetSubtaskTypes(string projectKey) => current.GetSubtaskTypes(projectKey);

        public JiraResult<string> CreateSubtask(string parentKey, string summary, string issueTypeId) => current.CreateSubtask(parentKey, summary, issueTypeId);
    }


    internal static class JiraOperationsExtensions
    {
        /// <summary>The client in use right now, which later connection changes do not affect.</summary>
        public static IJiraOperations Pinned(this IJiraOperations jira)
        {
            return jira is ActiveJiraOperations active ? active.Current : jira;
        }
    }
}
