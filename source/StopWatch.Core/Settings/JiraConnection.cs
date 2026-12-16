using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StopWatch
{
    /// <summary>
    /// One saved Jira: where it is, who to be there, and the issue rows that
    /// belong to it. Stored as JSON in user.config, without the API token,
    /// which lives in the secret store under <see cref="TokenKey"/>.
    /// </summary>
    internal class JiraConnection
    {
        /// <summary>What a connection is called when there is no URL to name it after.</summary>
        public const string DefaultName = "Default";

        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = DefaultName;
        public string BaseUrl { get; set; } = "";
        public string Username { get; set; } = "";

        /// <summary>Transitions to look for when a timer starts, one per line.</summary>
        public string StartTransitions { get; set; } = "";

        /// <summary>
        /// The secret store key of the API token. The connection migrated from
        /// the single-connection settings keeps <see cref="SecretKeys.JiraApiToken"/>,
        /// so that its token never has to be moved.
        /// </summary>
        public string TokenKey { get; set; } = "";

        public int IssueCount { get; set; }
        public List<PersistedIssue> PersistedIssues { get; set; } = new List<PersistedIssue>();

        /// <summary>The token, once read from the secret store; never serialized.</summary>
        [JsonIgnore]
        public string ApiToken { get; set; } = "";


        /// <summary>A connection the user adds, with a token key of its own.</summary>
        public static JiraConnection Create()
        {
            var connection = new JiraConnection();
            connection.TokenKey = SecretKeys.JiraApiToken + ":" + connection.Id;
            return connection;
        }


        /// <summary>The connection that stands for the settings of a version that had only one.</summary>
        public static JiraConnection FromSingleConnection(string baseUrl, string username, string startTransitions, int issueCount, List<PersistedIssue> issues)
        {
            return new JiraConnection
            {
                Name = NameFor(baseUrl),
                BaseUrl = baseUrl ?? "",
                Username = username ?? "",
                StartTransitions = startTransitions ?? "",
                TokenKey = SecretKeys.JiraApiToken,
                IssueCount = issueCount,
                PersistedIssues = issues ?? new List<PersistedIssue>()
            };
        }


        private static string NameFor(string baseUrl)
        {
            return Uri.TryCreate((baseUrl ?? "").Trim(), UriKind.Absolute, out Uri uri) && !string.IsNullOrEmpty(uri.Host)
                ? uri.Host
                : DefaultName;
        }
    }
}
