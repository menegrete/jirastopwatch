using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace StopWatch
{
    /// <summary>A connection as the settings dialog is editing it.</summary>
    internal class JiraConnectionDraft : INotifyPropertyChanged
    {
        private string name = "";
        private string apiToken = "";

        public event PropertyChangedEventHandler PropertyChanged;

        public string Id { get; set; } = "";

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }

        public string BaseUrl { get; set; } = "";
        public string Username { get; set; } = "";
        public string StartTransitions { get; set; } = "";

        /// <summary>What the token field shows.</summary>
        public string ApiToken
        {
            get { return apiToken; }
            set
            {
                apiToken = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ApiToken)));
            }
        }

        /// <summary>What the secret store is known to hold; only a difference from this is saved.</summary>
        public string SavedApiToken { get; set; } = "";

        /// <summary>Whether the token still has to be read from the secret store.</summary>
        public bool NeedsToken { get; set; }
    }


    /// <summary>What accepting the settings dialog did to the connections.</summary>
    internal class JiraConnectionChanges
    {
        public List<JiraConnection> TokenChanged { get; } = new List<JiraConnection>();
        public List<JiraConnection> Removed { get; } = new List<JiraConnection>();

        /// <summary>Whether another connection became active because the active one was removed.</summary>
        public bool ActiveReplaced { get; set; }
    }


    /// <summary>
    /// Adds, edits and removes connections on a copy, so that nothing happens
    /// until <see cref="Apply"/>. The copy leaves the issue rows out: the
    /// application keeps saving them while the dialog is open.
    /// </summary>
    internal class JiraConnectionEditor
    {
        private const string NewName = "New connection";

        private readonly Settings settings;
        private readonly ObservableCollection<JiraConnectionDraft> drafts;

        public JiraConnectionEditor(Settings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));

            drafts = new ObservableCollection<JiraConnectionDraft>(settings.Connections.Select(c => new JiraConnectionDraft
            {
                Id = c.Id,
                Name = c.Name,
                BaseUrl = c.BaseUrl,
                Username = c.Username,
                StartTransitions = c.StartTransitions,
                ApiToken = c.ApiToken ?? "",
                SavedApiToken = c.ApiToken ?? "",
                NeedsToken = c != settings.ActiveConnection && string.IsNullOrEmpty(c.ApiToken)
            }));
        }


        public IReadOnlyList<JiraConnectionDraft> Drafts
        {
            get { return drafts; }
        }


        public JiraConnectionDraft ActiveDraft
        {
            get { return drafts.FirstOrDefault(IsActive); }
        }


        public bool CanRemove
        {
            get { return drafts.Count > 1; }
        }


        public bool IsActive(JiraConnectionDraft draft)
        {
            return draft.Id == settings.ActiveConnection.Id;
        }


        /// <summary>The saved connection a draft stands for, or null for one just added.</summary>
        public JiraConnection SavedConnection(JiraConnectionDraft draft)
        {
            return settings.Connections.FirstOrDefault(c => c.Id == draft.Id);
        }


        public JiraConnectionDraft Add()
        {
            string name = NewName;
            for (int i = 2; drafts.Any(d => SameName(d.Name, name)); i++)
                name = NewName + " " + i;

            var draft = new JiraConnectionDraft { Name = name };
            drafts.Add(draft);
            return draft;
        }


        public void Remove(JiraConnectionDraft draft)
        {
            if (CanRemove)
                drafts.Remove(draft);
        }


        /// <summary>
        /// The first draft that cannot be saved and why; both null when all
        /// can. Of two with the same name, the one just named is at fault and
        /// not the one that already had it.
        /// </summary>
        public (JiraConnectionDraft Draft, string Error) Validate()
        {
            foreach (JiraConnectionDraft draft in drafts)
            {
                if (string.IsNullOrWhiteSpace(draft.Name))
                    return (draft, "Every connection needs a name.");

                List<JiraConnectionDraft> sameName = drafts.Where(d => SameName(d.Name, draft.Name)).ToList();
                if (sameName.Count > 1)
                    return (sameName.FirstOrDefault(d => !SameName(d.Name, SavedConnection(d)?.Name)) ?? draft, $"There is more than one connection named \"{draft.Name.Trim()}\".");
            }

            return (null, null);
        }


        /// <summary>Writes the drafts to the settings. Tokens are left for the caller to store.</summary>
        public JiraConnectionChanges Apply()
        {
            var changes = new JiraConnectionChanges();
            JiraConnection activeBefore = settings.ActiveConnection;
            var result = new List<JiraConnection>();

            foreach (JiraConnectionDraft draft in drafts)
            {
                JiraConnection connection = SavedConnection(draft) ?? JiraConnection.Create();
                connection.Name = draft.Name.Trim();
                connection.BaseUrl = draft.BaseUrl ?? "";
                connection.Username = draft.Username ?? "";
                connection.StartTransitions = draft.StartTransitions ?? "";

                string token = draft.ApiToken ?? "";
                if (token != draft.SavedApiToken)
                {
                    connection.ApiToken = token;
                    changes.TokenChanged.Add(connection);
                }

                result.Add(connection);
            }

            changes.Removed.AddRange(settings.Connections.Where(c => !result.Contains(c)));
            settings.ReplaceConnections(result);
            changes.ActiveReplaced = settings.ActiveConnection != activeBefore;
            return changes;
        }


        private static bool SameName(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
