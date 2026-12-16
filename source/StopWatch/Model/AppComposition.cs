using System;
using System.Linq;
using StopWatch.Logging;
using StopWatch.Plugins;

namespace StopWatch
{
    /// <summary>
    /// The composition root: builds the Jira client, the issue services and
    /// the view models once, so that the main window and the plugin host are
    /// handed the same instances instead of the window constructing them
    /// itself.
    /// </summary>
    internal class AppComposition
    {
        public AppComposition(Settings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            this.settings = settings;

            JiraClient = NewJiraClient();
            activeJira = new ActiveJiraOperations(JiraClient);

            JiraService = new IssueJiraService(activeJira, settings);

            Action<string, Exception> log = (message, ex) => Logger.Instance.Log(message, ex);

            PluginJira = new PluginJiraApi(JiraService, activeJira, log);
            TimeLoadRegistry = new TimeLoadRegistry();
            TimeLoad = new TimeLoadPipeline(JiraService, TimeLoadRegistry, PluginJira, log);

            Issues = new IssueListViewModel(settings);

            ActiveTimer = new ActiveTimerViewModel(() => Issues.Issues.Cast<ITimerSource>(), () => settings.AllowMultipleTimers);
        }


        /// <summary>
        /// Starts over with a client for the active connection, still without
        /// credentials. The previous client is left alone, so whatever it was
        /// doing ends at the Jira it started with.
        /// </summary>
        public void ReplaceJiraClient()
        {
            JiraClient = NewJiraClient();
            activeJira.Current = JiraClient;
        }


        private JiraClient NewJiraClient()
        {
            var requestFactory = new JiraApiRequestFactory(new RestRequestFactory());
            var clientFactory = new RestClientFactory { BaseUrl = settings.JiraBaseUrl };

            return new JiraClient(requestFactory, new JiraApiRequester(clientFactory, requestFactory));
        }


        private readonly Settings settings;
        private readonly ActiveJiraOperations activeJira;


        /// <summary>The client of the active connection. Replaced on every change: do not keep it.</summary>
        public JiraClient JiraClient { get; private set; }

        public IssueJiraService JiraService { get; private set; }

        /// <summary>The Jira API plugins use. Shared, so the pipeline can count writes made through it.</summary>
        public PluginJiraApi PluginJira { get; private set; }

        public TimeLoadRegistry TimeLoadRegistry { get; private set; }

        public TimeLoadPipeline TimeLoad { get; private set; }

        public IssueListViewModel Issues { get; private set; }

        public ActiveTimerViewModel ActiveTimer { get; private set; }
    }
}
