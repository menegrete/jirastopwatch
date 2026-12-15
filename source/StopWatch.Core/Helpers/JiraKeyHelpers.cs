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

using System.Text.RegularExpressions;

namespace StopWatch
{
    static public class JiraKeyHelpers
    {
        public static string ParseUrlToKey(string text)
        {
            // An issue URL: take the key it points to, since the host may look
            // like a key too (https://jira-2.example.com/browse/KEY-123)
            Match m = new Regex(@"/browse/([A-Z0-9_]+-\d+)", RegexOptions.IgnoreCase).Match(text);

            if (m.Success)
                return m.Groups[1].Value;

            // If text contains a key, extract and return it
            m = new Regex(@"[A-Z0-9_]+-\d+", RegexOptions.IgnoreCase).Match(text);

            if (m.Success)
                return m.Value;

            // otherwise return original text
            return text;
        }


        /// <summary>
        /// The URL to browse to the given issue key, or null when no Jira base
        /// URL is configured yet.
        /// </summary>
        public static string BuildIssueUrl(string jiraBaseUrl, string issueKey)
        {
            if (string.IsNullOrEmpty(jiraBaseUrl))
                return null;

            string url = jiraBaseUrl;
            if (!url.EndsWith("/"))
                url += "/";

            return url + "browse/" + issueKey.Trim();
        }


        /// <summary>
        /// What copying the given issue puts on the clipboard. Falls back to
        /// the key when no Jira base URL is configured yet.
        /// </summary>
        public static string TextToCopy(CopyFormat format, string jiraBaseUrl, string issueKey)
        {
            if (format == CopyFormat.IssueUrl)
                return BuildIssueUrl(jiraBaseUrl, issueKey) ?? issueKey;

            return issueKey;
        }


        /// <summary>The format Shift copies: the one that is not configured.</summary>
        public static CopyFormat OtherFormat(CopyFormat format)
        {
            return format == CopyFormat.IssueUrl ? CopyFormat.IssueKey : CopyFormat.IssueUrl;
        }


        /// <summary>
        /// The tooltip of a copy button. Without a Jira base URL only the key
        /// can be copied, so Shift+click is not offered.
        /// </summary>
        /// <param name="subject">Whose key it is: "issue" or "parent issue".</param>
        public static string CopyToolTip(CopyFormat format, string jiraBaseUrl, string subject)
        {
            if (string.IsNullOrEmpty(jiraBaseUrl))
                return $"Copy {subject} key";

            return format == CopyFormat.IssueUrl
                ? $"Copy {subject} URL\nShift+click: copy key"
                : $"Copy {subject} key\nShift+click: copy URL";
        }
    }
}

