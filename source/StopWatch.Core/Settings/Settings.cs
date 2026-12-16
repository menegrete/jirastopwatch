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
using System.Configuration;
using System.Formats.Nrbf;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using StopWatch.Logging;

namespace StopWatch
{
    public enum SaveTimerSetting
    {
        NoSave,
        SavePause,
        SaveRunActive
    }

    public enum PauseAndResumeSetting
    {
        NoPause,
        Pause,
        PauseAndResume
    }

    public enum WorklogCommentSetting
    {
        WorklogOnly,
        CommentOnly,
        WorklogAndComment
    }

    /// <summary>
    /// How much room each issue row takes. Compact is what the WinForms window
    /// looked like; spacious trades height for legibility. See the issue-list
    /// spec, "El usuario elige la densidad de la lista".
    /// </summary>
    public enum ListDensity
    {
        Compact = 0,
        Spacious = 1
    }

    /// <summary>
    /// Where minimizing the main window with the native Windows control sends
    /// it. See the minimize-behavior spec, "El usuario elige adónde va la
    /// ventana principal al minimizarla".
    /// </summary>
    public enum MinimizeBehavior
    {
        MiniView = 0,
        Tray = 1,
        TaskbarWidget = 2
    }

    /// <summary>
    /// How the elapsed time of a row (and the list's total) is presented in
    /// the Main Window. Purely cosmetic - it never affects what gets posted
    /// to Jira as a worklog. See the issue-list spec, "El usuario elige el
    /// formato de presentación del tiempo".
    /// </summary>
    public enum TimeDisplayFormat
    {
        Jira = 0,
        Clock = 1
    }

    /// <summary>
    /// What the copy actions put on the clipboard. See the copy-issue-key
    /// spec, "El usuario elige si se copia el key o la URL".
    /// </summary>
    public enum CopyFormat
    {
        IssueKey = 0,
        IssueUrl = 1
    }

    internal sealed class Settings
    {
        public static readonly Settings Instance = new Settings();

        #region public members
        /// <summary>Every saved Jira connection; never empty.</summary>
        public IReadOnlyList<JiraConnection> Connections
        {
            get { return connections; }
        }

        /// <summary>
        /// The connection in use. The members below that describe "the" Jira
        /// and its issue rows read and write this one.
        /// </summary>
        public JiraConnection ActiveConnection { get; private set; }

        public string JiraBaseUrl
        {
            get { return ActiveConnection.BaseUrl; }
            set { ActiveConnection.BaseUrl = value; }
        }

        public bool AlwaysOnTop { get; set; }
        public bool MinimizeToTray { get; set; }

        /// <summary>
        /// Where minimizing the main window sends it. Replaces
        /// <see cref="MinimizeToTray"/>, which stays only as a one-time
        /// migration source - see <see cref="ReadSettings"/>.
        /// </summary>
        public MinimizeBehavior MinimizeBehavior { get; set; }

        public int IssueCount
        {
            get { return ActiveConnection.IssueCount; }
            set { ActiveConnection.IssueCount = value; }
        }

        public bool AllowMultipleTimers { get; set; }

        /// <summary>
        /// The most timers that may run at once when <see cref="AllowMultipleTimers"/>
        /// is on. Ignored when it is off, since at most one timer runs then anyway.
        /// </summary>
        public int MaxConcurrentTimers { get; set; }

        public bool IncludeProjectName { get; set; }

        public SaveTimerSetting SaveTimerState { get; set; }
        public ThemeMode Theme { get; set; }
        public PauseAndResumeSetting PauseOnSessionLock { get; set; }
        public WorklogCommentSetting PostWorklogComment { get; set; }

        public string Username
        {
            get { return ActiveConnection.Username; }
            set { ActiveConnection.Username = value; }
        }

        public string ApiToken
        {
            get { return ActiveConnection.ApiToken; }
            set { ActiveConnection.ApiToken = value; }
        }

        public bool FirstRun { get; set; }

        public List<PersistedIssue> PersistedIssues
        {
            get { return ActiveConnection.PersistedIssues; }
        }

        public string StartTransitions
        {
            get { return ActiveConnection.StartTransitions; }
            set { ActiveConnection.StartTransitions = value; }
        }

        public bool LoggingEnabled { get; set; }

        public int MaxIssues { get; set; }

        /// <summary>
        /// Where the mini timer view was left, as "x,y" in virtual screen
        /// coordinates. Empty until the user has moved it at least once.
        /// Run it through <see cref="ScreenPlacement"/> before using it: the
        /// screen it refers to may not exist any more.
        /// </summary>
        public string MiniViewLocation { get; set; }

        /// <summary>
        /// Width the user dragged the mini view to, in device-independent
        /// units. 0 means "never resized": the window uses its default width.
        /// </summary>
        public int MiniViewWidth { get; set; }

        /// <summary>How much room each issue row takes.</summary>
        public ListDensity ListDensity { get; set; }

        /// <summary>How the elapsed time of a row and the list's total are presented.</summary>
        public TimeDisplayFormat TimeDisplayFormat { get; set; }

        /// <summary>What the copy actions copy: the issue's key or its URL.</summary>
        public CopyFormat CopyFormat { get; set; }

        /// <summary>
        /// The width the user left the main window at. The height is not saved:
        /// it is derived from the rows. Run it through
        /// <see cref="ScreenPlacement"/> before using it - the screen it was
        /// saved on may be smaller now.
        /// </summary>
        public int MainWindowWidth { get; set; }

        /// <summary>
        /// Whether the app checks for, downloads and stages newer releases on
        /// its own. On by default; turning it off skips the startup check
        /// entirely. See the auto-update spec, "El usuario puede desactivar
        /// el chequeo de actualizaciones".
        /// </summary>
        public bool CheckForUpdates { get; set; }

        /// <summary>
        /// Whether the update check also considers beta (pre-release)
        /// versions. Off by default; only meaningful while
        /// <see cref="CheckForUpdates"/> is on. See the auto-update spec,
        /// "El usuario puede suscribirse a las versiones beta".
        /// </summary>
        public bool SubscribeToBetaReleases { get; set; }

        /// <summary>
        /// Which single monitor (0 = primary, 1+ = secondary, in the same
        /// order Avalonia's <c>Screens.All</c> would, once sorted by position) shows the taskbar widget when
        /// <see cref="MinimizeBehavior"/> is <see cref="MinimizeBehavior.TaskbarWidget"/>.
        /// Falls back to the primary monitor (0) if that monitor is not
        /// currently connected. See the taskbar-widget-view spec, "El
        /// usuario elige en qué monitor aparece el widget".
        /// </summary>
        public int TaskbarWidgetMonitor { get; set; }

        /// <summary>
        /// Where the main window was left, as "x,y" in virtual screen
        /// coordinates. Empty until the user has moved it at least once. Run
        /// it through <see cref="ScreenPlacement"/> before using it: the
        /// screen it refers to may not exist any more.
        /// </summary>
        public string MainWindowLocation { get; set; }

        /// <summary>
        /// Whether the main window was left maximized. Minimized is never
        /// recorded here - see the main-window-placement spec, "Minimizing
        /// does not change the remembered state".
        /// </summary>
        public bool MainWindowMaximized { get; set; }
        #endregion


        #region secret protection
        /// <summary>
        /// The platform's secret store, set once by the app at startup
        /// (DPAPI blob in user.config on Windows, the keyring on Linux). The
        /// API token lives only there and in <see cref="ApiToken"/>; it is
        /// read and written by <see cref="LoadApiTokenAsync"/> and
        /// <see cref="SaveApiTokenAsync"/>, never by <see cref="Load"/> or
        /// <see cref="Save"/>, because a keyring can block for a long time.
        /// </summary>
        public static ISecretStore SecretStore { get; set; }

        private static ISecretStore RequireSecretStore() =>
            SecretStore ?? throw new InvalidOperationException("Settings.SecretStore has not been set.");

        /// <summary>
        /// Fills <see cref="ApiToken"/> from the secret store ("" if none is
        /// stored). Throws <see cref="SecretStoreException"/>; the token then stays "".
        /// </summary>
        public Task LoadApiTokenAsync()
        {
            return LoadApiTokenAsync(ActiveConnection);
        }

        public async Task LoadApiTokenAsync(JiraConnection connection)
        {
            connection.ApiToken = "";
            connection.ApiToken = await RequireSecretStore().GetAsync(connection.TokenKey).ConfigureAwait(false) ?? "";
        }

        /// <summary>
        /// Stores <see cref="ApiToken"/> in the secret store, or removes it
        /// when empty. Throws <see cref="SecretStoreException"/>.
        /// </summary>
        public Task SaveApiTokenAsync()
        {
            return SaveApiTokenAsync(ActiveConnection);
        }

        public async Task SaveApiTokenAsync(JiraConnection connection)
        {
            string token = connection.ApiToken;
            if (string.IsNullOrEmpty(token))
                await DeleteApiTokenAsync(connection).ConfigureAwait(false);
            else
                await RequireSecretStore().SetAsync(connection.TokenKey, token).ConfigureAwait(false);
        }

        public Task DeleteApiTokenAsync(JiraConnection connection)
        {
            return RequireSecretStore().DeleteAsync(connection.TokenKey);
        }

        /// <summary>
        /// The (DPAPI-protected) blob the Windows secret store keeps in
        /// user.config under <paramref name="key"/>, "" if none. The original
        /// key keeps its own property, so tokens saved by earlier versions
        /// stay readable; the others share a JSON dictionary.
        /// </summary>
        public static string ReadApiTokenBlob(string key)
        {
            lock (Instance._writeLock)
            {
                if (key == SecretKeys.JiraApiToken)
                    return Properties.Settings.Default.ApiToken ?? "";

                return ReadTokenBlobs().TryGetValue(key, out string blob) ? blob : "";
            }
        }

        public static void WriteApiTokenBlob(string key, string blob)
        {
            lock (Instance._writeLock)
            {
                if (key == SecretKeys.JiraApiToken)
                {
                    Properties.Settings.Default.ApiToken = blob ?? "";
                }
                else
                {
                    Dictionary<string, string> blobs = ReadTokenBlobs();
                    if (string.IsNullOrEmpty(blob))
                        blobs.Remove(key);
                    else
                        blobs[key] = blob;
                    Properties.Settings.Default.ApiTokens = JsonSerializer.Serialize(blobs);
                }

                Properties.Settings.Default.Save();
            }
        }

        private static Dictionary<string, string> ReadTokenBlobs()
        {
            string json = Properties.Settings.Default.ApiTokens;
            try
            {
                if (!string.IsNullOrEmpty(json))
                    return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
            }
            catch (JsonException ex)
            {
                Logger.Instance.Log("The saved API tokens could not be read.", ex);
            }

            return new Dictionary<string, string>();
        }
        #endregion


        #region public methods
        public bool Load()
        {
            try
            {
                ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);
            }
            catch (ConfigurationErrorsException ex)
            {
                string filename = ex.Filename;
                if (File.Exists(filename))
                    File.Delete(filename);

                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.Reload();
                Properties.Settings.Default.UpgradeRequired = false;
                Properties.Settings.Default.FirstRun = true;
                Properties.Settings.Default.Save();

                ReadSettings();
                return false;
            }

            // Check for upgrade because of application version change
            if (Properties.Settings.Default.UpgradeRequired)
            {
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.UpgradeRequired = false;
                Properties.Settings.Default.Save();
            }

            ReadSettings();

            return true;
        }

        /// <summary>Makes another saved connection the one in use.</summary>
        public void Activate(JiraConnection connection)
        {
            if (!connections.Contains(connection))
                throw new ArgumentException("Not one of the saved connections.", nameof(connection));

            ActiveConnection = connection;
        }


        /// <summary>
        /// Replaces the saved connections. If the active one is no longer
        /// among them, the first one becomes active.
        /// </summary>
        public void ReplaceConnections(IEnumerable<JiraConnection> replacement)
        {
            List<JiraConnection> list = replacement.ToList();
            if (list.Count == 0)
                throw new ArgumentException("At least one connection is needed.", nameof(replacement));

            connections = list;
            if (!connections.Contains(ActiveConnection))
                ActiveConnection = connections[0];
        }


        internal static string WriteConnections(IEnumerable<JiraConnection> connections)
        {
            return JsonSerializer.Serialize(connections);
        }


        /// <summary>The saved connections, or null when there are none or they cannot be read.</summary>
        internal static List<JiraConnection> ParseConnections(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                List<JiraConnection> list = JsonSerializer.Deserialize<List<JiraConnection>>(json);
                if (list == null || list.Count == 0 || list.Contains(null))
                    return null;

                foreach (JiraConnection connection in list)
                    connection.PersistedIssues ??= new List<PersistedIssue>();

                return list;
            }
            catch (JsonException ex)
            {
                Logger.Instance.Log("The saved Jira connections could not be read; starting from the single-connection settings.", ex);
                return null;
            }
        }


        /// <summary>
        /// Loads the connections, turning the settings of a version that had
        /// only one into the first of them. Those settings are left as they
        /// were. Internal so that the migration can be tested.
        /// </summary>
        internal void ReadConnections()
        {
            Properties.Settings stored = Properties.Settings.Default;

            List<JiraConnection> saved = ParseConnections(stored.JiraConnections);
            if (saved == null)
            {
                saved = new List<JiraConnection>
                {
                    JiraConnection.FromSingleConnection(stored.JiraBaseUrl, stored.Username, stored.StartTransitions, stored.IssueCount, ReadIssues(stored.PersistedIssues))
                };

                // Still the sample URL a new installation starts with.
                if (stored.JiraBaseUrl == stored.Properties[nameof(stored.JiraBaseUrl)].DefaultValue as string)
                    saved[0].Name = JiraConnection.DefaultName;

                stored.JiraConnections = WriteConnections(saved);
                stored.ActiveJiraConnectionId = saved[0].Id;
                stored.Save();
            }

            ReplaceConnections(saved);
            Activate(saved.FirstOrDefault(c => c.Id == stored.ActiveJiraConnectionId) ?? saved[0]);
        }


        private void ReadSettings()
        {
            ReadConnections();

            this.AlwaysOnTop = Properties.Settings.Default.AlwaysOnTop;
            this.IncludeProjectName = Properties.Settings.Default.IncludeProjectName;
            this.MinimizeToTray = Properties.Settings.Default.MinimizeToTray;
            if (!Properties.Settings.Default.MinimizeBehaviorMigrated)
            {
                this.MinimizeBehavior = MigrateMinimizeBehavior(this.MinimizeToTray);
                Properties.Settings.Default.MinimizeBehavior = (int)this.MinimizeBehavior;
                Properties.Settings.Default.MinimizeBehaviorMigrated = true;
                Properties.Settings.Default.Save();
            }
            else
            {
                this.MinimizeBehavior = (MinimizeBehavior)Properties.Settings.Default.MinimizeBehavior;
            }
            this.FirstRun = Properties.Settings.Default.FirstRun;
            this.SaveTimerState = (SaveTimerSetting)Properties.Settings.Default.SaveTimerState;
            this.Theme = (ThemeMode)Properties.Settings.Default.Theme;
            this.PauseOnSessionLock = (PauseAndResumeSetting)Properties.Settings.Default.PauseOnSessionLock;
            this.PostWorklogComment = (WorklogCommentSetting)Properties.Settings.Default.PostWorklogComment;

            this.AllowMultipleTimers = Properties.Settings.Default.AllowMultipleTimers;
            this.MaxConcurrentTimers = Properties.Settings.Default.MaxConcurrentTimers;

            this.LoggingEnabled = Properties.Settings.Default.LoggingEnabled;

            this.MaxIssues = Properties.Settings.Default.MaxIssues;

            this.MiniViewLocation = Properties.Settings.Default.MiniViewLocation ?? "";

            this.MiniViewWidth = Properties.Settings.Default.MiniViewWidth;

            this.ListDensity = (ListDensity)Properties.Settings.Default.ListDensity;

            this.TimeDisplayFormat = (TimeDisplayFormat)Properties.Settings.Default.TimeDisplayFormat;
            JiraTimeHelpers.TimeDisplayFormat = this.TimeDisplayFormat;

            this.CopyFormat = (CopyFormat)Properties.Settings.Default.CopyFormat;

            this.MainWindowWidth = Properties.Settings.Default.MainWindowWidth;

            this.CheckForUpdates = Properties.Settings.Default.CheckForUpdates;
            this.SubscribeToBetaReleases = Properties.Settings.Default.SubscribeToBetaReleases;

            this.TaskbarWidgetMonitor = Properties.Settings.Default.TaskbarWidgetMonitor;

            this.MainWindowLocation = Properties.Settings.Default.MainWindowLocation ?? "";

            this.MainWindowMaximized = Properties.Settings.Default.MainWindowMaximized;
        }


        public void Save()
        {
            lock (_writeLock)
            {
                Properties.Settings.Default.JiraConnections = WriteConnections(connections);
                Properties.Settings.Default.ActiveJiraConnectionId = ActiveConnection.Id;

                Properties.Settings.Default.AlwaysOnTop = this.AlwaysOnTop;
                Properties.Settings.Default.MinimizeToTray = this.MinimizeToTray;
                Properties.Settings.Default.MinimizeBehavior = (int)this.MinimizeBehavior;
                Properties.Settings.Default.IncludeProjectName = this.IncludeProjectName;

                Properties.Settings.Default.FirstRun = this.FirstRun;
                Properties.Settings.Default.SaveTimerState = (int)this.SaveTimerState;
                Properties.Settings.Default.Theme = (int)this.Theme;
                Properties.Settings.Default.PauseOnSessionLock = (int)this.PauseOnSessionLock;
                Properties.Settings.Default.PostWorklogComment = (int)this.PostWorklogComment;

                Properties.Settings.Default.AllowMultipleTimers = this.AllowMultipleTimers;
                Properties.Settings.Default.MaxConcurrentTimers = this.MaxConcurrentTimers;

                Properties.Settings.Default.LoggingEnabled = this.LoggingEnabled;

                Properties.Settings.Default.MaxIssues = this.MaxIssues;

                Properties.Settings.Default.MiniViewLocation = this.MiniViewLocation ?? "";

                Properties.Settings.Default.MiniViewWidth = this.MiniViewWidth;

                Properties.Settings.Default.ListDensity = (int)this.ListDensity;

                Properties.Settings.Default.TimeDisplayFormat = (int)this.TimeDisplayFormat;
                JiraTimeHelpers.TimeDisplayFormat = this.TimeDisplayFormat;

                Properties.Settings.Default.CopyFormat = (int)this.CopyFormat;

                Properties.Settings.Default.MainWindowWidth = this.MainWindowWidth;

                Properties.Settings.Default.CheckForUpdates = this.CheckForUpdates;
                Properties.Settings.Default.SubscribeToBetaReleases = this.SubscribeToBetaReleases;

                Properties.Settings.Default.TaskbarWidgetMonitor = this.TaskbarWidgetMonitor;

                Properties.Settings.Default.MainWindowLocation = this.MainWindowLocation ?? "";

                Properties.Settings.Default.MainWindowMaximized = this.MainWindowMaximized;

                Properties.Settings.Default.Save();
            }
        }

        public List<PersistedIssue> ReadIssues(string data)
        {
            if (string.IsNullOrEmpty(data))
                return new List<PersistedIssue>();

            // Going-forward format: a plain JSON array.
            if (data.TrimStart().StartsWith("["))
                return JsonSerializer.Deserialize<List<PersistedIssue>>(data) ?? new List<PersistedIssue>();

            // Anything else is a pre-upgrade BinaryFormatter blob. Decode it with
            // System.Formats.Nrbf (safe: it walks the record graph without ever
            // instantiating/executing the serialized types) and immediately
            // re-save as JSON, so this path only ever runs once per installation.
            try
            {
                List<PersistedIssue> issues = ReadLegacyIssues(data);

                Properties.Settings.Default.PersistedIssues = WriteIssues(issues);
                Properties.Settings.Default.Save();

                return issues;
            }
            catch (Exception ex)
            {
                Logger.Instance.Log("Failed to read legacy persisted issues; starting with an empty list.", ex);
                return new List<PersistedIssue>();
            }
        }


        public string WriteIssues(List<PersistedIssue> issues)
        {
            return JsonSerializer.Serialize(issues);
        }


        /// <summary>
        /// One-time mapping from the retired <see cref="MinimizeToTray"/> bool
        /// to the new setting. Internal (not private) so it's directly
        /// testable without going through <see cref="Properties.Settings.Default"/>.
        /// </summary>
        internal static MinimizeBehavior MigrateMinimizeBehavior(bool minimizeToTray)
        {
            return minimizeToTray ? MinimizeBehavior.Tray : MinimizeBehavior.MiniView;
        }
        #endregion


        #region legacy BinaryFormatter migration
        private static List<PersistedIssue> ReadLegacyIssues(string data)
        {
            byte[] bytes = Convert.FromBase64String(data);

            using (MemoryStream ms = new MemoryStream(bytes))
            {
                ClassRecord listRecord = (ClassRecord)NrbfDecoder.Decode(ms);

                int count = (int)listRecord.GetRawValue("_size");
                SZArrayRecord<SerializationRecord> items = (SZArrayRecord<SerializationRecord>)listRecord.GetRawValue("_items");
                SerializationRecord[] array = items.GetArray();

                List<PersistedIssue> issues = new List<PersistedIssue>();
                for (int i = 0; i < count; i++)
                    issues.Add(ReadLegacyIssue((ClassRecord)array[i]));

                return issues;
            }
        }


        // PersistedIssue's auto-properties are read back by their compiler-generated
        // backing field names ("<PropertyName>k__BackingField"), which is how
        // BinaryFormatter recorded them.
        private static PersistedIssue ReadLegacyIssue(ClassRecord record)
        {
            return new PersistedIssue
            {
                Key = (string)record.GetRawValue("<Key>k__BackingField"),
                TimerRunning = (bool)record.GetRawValue("<TimerRunning>k__BackingField"),
                InitialStartTime = ReadLegacyDateTimeOffset(record.GetRawValue("<InitialStartTime>k__BackingField")),
                SessionStartTime = (DateTime)record.GetRawValue("<SessionStartTime>k__BackingField"),
                TotalTime = (TimeSpan)record.GetRawValue("<TotalTime>k__BackingField"),
                Comment = (string)record.GetRawValue("<Comment>k__BackingField"),
                EstimateUpdateMethod = (EstimateUpdateMethods)(int)((ClassRecord)record.GetRawValue("<EstimateUpdateMethod>k__BackingField")).GetRawValue("value__"),
                EstimateUpdateValue = (string)record.GetRawValue("<EstimateUpdateValue>k__BackingField"),
            };
        }


        // DateTimeOffset serializes itself (ISerializable) as an internal UTC-ish
        // "DateTime" field plus an "OffsetMinutes" field - not as the local/clock
        // value its own public members expose. Reconstructing it means treating
        // that field as UTC and then converting to the recorded offset.
        private static DateTimeOffset? ReadLegacyDateTimeOffset(object raw)
        {
            if (raw is null)
                return null;

            ClassRecord dtoRecord = (ClassRecord)raw;
            DateTime utcish = (DateTime)dtoRecord.GetRawValue("DateTime");
            short offsetMinutes = (short)dtoRecord.GetRawValue("OffsetMinutes");

            return new DateTimeOffset(DateTime.SpecifyKind(utcish, DateTimeKind.Utc)).ToOffset(TimeSpan.FromMinutes(offsetMinutes));
        }
        #endregion


        #region private methods
        /// <summary>
        /// Internal rather than private so that a test can hand a service its
        /// own settings instead of mutating the process-wide
        /// <see cref="Instance"/>. The application still uses only Instance.
        /// </summary>
        internal Settings()
        {
            ActiveConnection = JiraConnection.FromSingleConnection("", "", "", 0, null);
            connections = new List<JiraConnection> { ActiveConnection };
        }
        #endregion


        private List<JiraConnection> connections;


        private Object _writeLock = new Object(); 
    }
}
