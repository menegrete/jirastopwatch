namespace StopWatchTest
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq;
    using NUnit.Framework;
    using StopWatch;


    /// <summary>The saved connections, and the migration from the version that had only one.</summary>
    [TestFixture]
    [NonParallelizable]
    public class JiraConnectionsTest
    {
        private static StopWatch.Properties.Settings Stored
        {
            get { return StopWatch.Properties.Settings.Default; }
        }

        private Dictionary<string, object> original;

        private static readonly string[] Touched =
        {
            "JiraConnections", "ActiveJiraConnectionId", "ApiTokens", "ApiToken",
            "JiraBaseUrl", "Username", "StartTransitions", "IssueCount", "PersistedIssues"
        };

        [SetUp]
        public void SetUp()
        {
            original = Touched.ToDictionary(n => n, n => Stored[n]);
            Stored.JiraConnections = "";
            Stored.ActiveJiraConnectionId = "";
            Stored.ApiTokens = "";
        }

        [TearDown]
        public void TearDown()
        {
            foreach (KeyValuePair<string, object> setting in original)
                Stored[setting.Key] = setting.Value;
            Stored.Save();
        }


        [Test]
        public void Connections_RoundTrip_WithTheirRows_AndWithoutTheToken()
        {
            JiraConnection first = JiraConnection.Create();
            first.Name = "One";
            first.BaseUrl = "https://one.example.com";
            first.Username = "me";
            first.StartTransitions = "In Progress";
            first.ApiToken = "s3cret";
            first.IssueCount = 2;
            first.PersistedIssues.Add(new PersistedIssue { Key = "OPS-7", TotalTime = TimeSpan.FromMinutes(5) });
            JiraConnection second = JiraConnection.Create();
            second.Name = "Two";
            second.PersistedIssues.Add(new PersistedIssue { Key = "OPS-7", TotalTime = TimeSpan.FromMinutes(9) });

            string json = Settings.WriteConnections(new[] { first, second });
            List<JiraConnection> read = Settings.ParseConnections(json);

            Assert.That(json, Does.Not.Contain("s3cret"));
            Assert.That(read.Select(c => c.Name), Is.EqualTo(new[] { "One", "Two" }));
            Assert.That(read[0].Id, Is.EqualTo(first.Id));
            Assert.That(read[0].BaseUrl, Is.EqualTo("https://one.example.com"));
            Assert.That(read[0].Username, Is.EqualTo("me"));
            Assert.That(read[0].StartTransitions, Is.EqualTo("In Progress"));
            Assert.That(read[0].TokenKey, Is.EqualTo(first.TokenKey));
            Assert.That(read[0].IssueCount, Is.EqualTo(2));
            Assert.That(read[0].PersistedIssues.Single().TotalTime, Is.EqualTo(TimeSpan.FromMinutes(5)));
            Assert.That(read[1].PersistedIssues.Single().TotalTime, Is.EqualTo(TimeSpan.FromMinutes(9)));
            Assert.That(first.TokenKey, Is.Not.EqualTo(second.TokenKey));
        }


        [Test]
        public void SettingsMembers_FollowTheActiveConnection()
        {
            var settings = new Settings { JiraBaseUrl = "https://one", Username = "u1", StartTransitions = "t1", ApiToken = "k1", IssueCount = 1 };
            settings.PersistedIssues.Add(new PersistedIssue { Key = "A-1" });
            JiraConnection second = JiraConnection.Create();
            second.BaseUrl = "https://two";
            settings.ReplaceConnections(settings.Connections.Append(second));

            settings.Activate(second);

            Assert.That(settings.JiraBaseUrl, Is.EqualTo("https://two"));
            Assert.That(settings.Username, Is.Empty);
            Assert.That(settings.StartTransitions, Is.Empty);
            Assert.That(settings.ApiToken, Is.Empty);
            Assert.That(settings.IssueCount, Is.Zero);
            Assert.That(settings.PersistedIssues, Is.Empty);

            settings.Activate(settings.Connections[0]);
            Assert.That(settings.JiraBaseUrl, Is.EqualTo("https://one"));
            Assert.That(settings.PersistedIssues.Single().Key, Is.EqualTo("A-1"));
        }


        [Test]
        public void Migration_TurnsTheSingleConnectionIntoTheFirstOne()
        {
            Stored.JiraBaseUrl = "https://empresa.atlassian.net/";
            Stored.Username = "me@example.com";
            Stored.StartTransitions = "In Progress";
            Stored.IssueCount = 3;
            Stored.PersistedIssues = Settings.Instance.WriteIssues(new List<PersistedIssue> { new PersistedIssue { Key = "A-1", TotalTime = TimeSpan.FromMinutes(4) } });
            var settings = new Settings();

            settings.ReadConnections();

            JiraConnection connection = settings.Connections.Single();
            Assert.That(connection, Is.SameAs(settings.ActiveConnection));
            Assert.That(connection.Name, Is.EqualTo("empresa.atlassian.net"));
            Assert.That(connection.BaseUrl, Is.EqualTo("https://empresa.atlassian.net/"));
            Assert.That(connection.Username, Is.EqualTo("me@example.com"));
            Assert.That(connection.StartTransitions, Is.EqualTo("In Progress"));
            Assert.That(connection.IssueCount, Is.EqualTo(3));
            Assert.That(connection.PersistedIssues.Single().TotalTime, Is.EqualTo(TimeSpan.FromMinutes(4)));
            Assert.That(connection.TokenKey, Is.EqualTo(SecretKeys.JiraApiToken));
        }


        [TestCase("")]
        [TestCase("not a url")]
        public void Migration_WithoutAValidUrl_UsesTheDefaultName(string url)
        {
            Stored.JiraBaseUrl = url;
            var settings = new Settings();

            settings.ReadConnections();

            Assert.That(settings.ActiveConnection.Name, Is.EqualTo("Default"));
        }


        [Test]
        public void ANewInstallation_StartsWithTheDefaultName()
        {
            Stored.JiraBaseUrl = (string)Stored.Properties["JiraBaseUrl"].DefaultValue;
            var settings = new Settings();

            settings.ReadConnections();

            Assert.That(settings.ActiveConnection.Name, Is.EqualTo("Default"));
        }


        [Test]
        public void Migration_ReadsRowsInTheOldBinaryFormat()
        {
            Stored.PersistedIssues = SettingsTest.LegacyBlob;
            var settings = new Settings();

            settings.ReadConnections();

            Assert.That(settings.PersistedIssues.Select(i => i.Key), Is.EqualTo(new[] { "ABC-123", "XYZ-9" }));
        }


        [Test]
        public void Migration_RunsOnlyOnce()
        {
            Stored.JiraBaseUrl = "https://before";
            new Settings().ReadConnections();
            Stored.JiraBaseUrl = "https://after";
            var settings = new Settings();

            settings.ReadConnections();

            Assert.That(settings.JiraBaseUrl, Is.EqualTo("https://before"));
        }


        [Test]
        public void UnreadableConnections_AreMigratedAgain()
        {
            Stored.JiraConnections = "[{ broken";
            Stored.JiraBaseUrl = "https://fallback";
            var settings = new Settings();

            settings.ReadConnections();

            Assert.That(settings.JiraBaseUrl, Is.EqualTo("https://fallback"));
        }


        [Test]
        public void TheLastActiveConnection_IsActiveAgain()
        {
            JiraConnection first = JiraConnection.Create();
            JiraConnection second = JiraConnection.Create();
            Stored.JiraConnections = Settings.WriteConnections(new[] { first, second });
            Stored.ActiveJiraConnectionId = second.Id;
            var settings = new Settings();

            settings.ReadConnections();

            Assert.That(settings.ActiveConnection.Id, Is.EqualTo(second.Id));
        }


        [Test]
        public void TokenBlobs_AreKeptApart()
        {
            Settings.WriteApiTokenBlob(SecretKeys.JiraApiToken, "first");
            Settings.WriteApiTokenBlob("jira-api-token:b", "second");
            Settings.WriteApiTokenBlob("jira-api-token:c", "third");

            Settings.WriteApiTokenBlob("jira-api-token:b", "");

            Assert.That(Stored.ApiToken, Is.EqualTo("first"));
            Assert.That(Settings.ReadApiTokenBlob(SecretKeys.JiraApiToken), Is.EqualTo("first"));
            Assert.That(Settings.ReadApiTokenBlob("jira-api-token:b"), Is.Empty);
            Assert.That(Settings.ReadApiTokenBlob("jira-api-token:c"), Is.EqualTo("third"));
        }
    }


    [TestFixture]
    public class JiraConnectionEditorTest
    {
        private Settings settings;
        private JiraConnection first;
        private JiraConnection second;

        [SetUp]
        public void SetUp()
        {
            settings = new Settings();
            first = settings.ActiveConnection;
            first.Name = "One";
            first.ApiToken = "k1";
            second = JiraConnection.Create();
            second.Name = "Two";
            settings.ReplaceConnections(new[] { first, second });
        }


        [Test]
        public void NothingChanges_UntilApplied()
        {
            var editor = new JiraConnectionEditor(settings);
            editor.Drafts[0].Name = "Renamed";
            editor.Add();
            editor.Remove(editor.Drafts[1]);

            Assert.That(settings.Connections, Is.EqualTo(new[] { first, second }));
            Assert.That(first.Name, Is.EqualTo("One"));
        }


        [Test]
        public void Apply_EditsInPlace_AndKeepsTheRows()
        {
            first.PersistedIssues.Add(new PersistedIssue { Key = "A-1" });
            var editor = new JiraConnectionEditor(settings);
            editor.Drafts[0].Name = " Renamed ";
            editor.Drafts[0].BaseUrl = "https://new";

            JiraConnectionChanges changes = editor.Apply();

            Assert.That(settings.ActiveConnection, Is.SameAs(first));
            Assert.That(first.Name, Is.EqualTo("Renamed"));
            Assert.That(first.BaseUrl, Is.EqualTo("https://new"));
            Assert.That(first.PersistedIssues, Has.Count.EqualTo(1));
            Assert.That(changes.TokenChanged, Is.Empty);
            Assert.That(changes.ActiveReplaced, Is.False);
        }


        [Test]
        public void Apply_AddsAConnection_WithoutActivatingIt()
        {
            var editor = new JiraConnectionEditor(settings);
            JiraConnectionDraft draft = editor.Add();
            draft.Name = "Three";
            draft.ApiToken = "k3";

            JiraConnectionChanges changes = editor.Apply();

            Assert.That(settings.Connections.Select(c => c.Name), Is.EqualTo(new[] { "One", "Two", "Three" }));
            Assert.That(settings.ActiveConnection, Is.SameAs(first));
            Assert.That(changes.TokenChanged.Single(), Is.SameAs(settings.Connections[2]));
            Assert.That(settings.Connections[2].ApiToken, Is.EqualTo("k3"));
        }


        [Test]
        public void Apply_RemovingTheActiveOne_ActivatesTheFirstLeft()
        {
            var editor = new JiraConnectionEditor(settings);
            editor.Remove(editor.ActiveDraft);

            JiraConnectionChanges changes = editor.Apply();

            Assert.That(settings.ActiveConnection, Is.SameAs(second));
            Assert.That(changes.ActiveReplaced, Is.True);
            Assert.That(changes.Removed, Is.EqualTo(new[] { first }));
        }


        [Test]
        public void TheLastOne_CannotBeRemoved()
        {
            var editor = new JiraConnectionEditor(settings);
            editor.Remove(editor.Drafts[0]);

            Assert.That(editor.CanRemove, Is.False);
            editor.Remove(editor.Drafts[0]);
            Assert.That(editor.Drafts, Has.Count.EqualTo(1));
        }


        [TestCase("  ")]
        [TestCase("two ")]
        public void Validate_RejectsEmptyAndRepeatedNames(string name)
        {
            var editor = new JiraConnectionEditor(settings);
            editor.Drafts[0].Name = name;

            (JiraConnectionDraft draft, string error) = editor.Validate();

            Assert.That(draft, Is.SameAs(editor.Drafts[0]));
            Assert.That(error, Is.Not.Empty);
        }


        [Test]
        public void Validate_BlamesTheAddedConnection_NotTheOneThatHadTheName()
        {
            var editor = new JiraConnectionEditor(settings);
            JiraConnectionDraft added = editor.Add();
            added.Name = "One";

            Assert.That(editor.Validate().Draft, Is.SameAs(added));
        }


        [Test]
        public void AddedConnections_GetDifferentNames()
        {
            var editor = new JiraConnectionEditor(settings);
            editor.Add();
            editor.Add();

            Assert.That(editor.Validate().Draft, Is.Null);
        }


        [Test]
        public void ATokenThatWasNeverRead_IsNotOverwritten()
        {
            var editor = new JiraConnectionEditor(settings);

            Assert.That(editor.Drafts[1].NeedsToken, Is.True);
            Assert.That(editor.Apply().TokenChanged, Is.Empty);
        }
    }


    /// <summary>What happens to rows and timers when the active connection changes.</summary>
    [TestFixture]
    public class ConnectionSwitchTest
    {
        private Settings settings;
        private IssueListViewModel list;
        private JiraConnection first;
        private JiraConnection second;

        [SetUp]
        public void SetUp()
        {
            settings = new Settings { MaxIssues = 10, SaveTimerState = SaveTimerSetting.SaveRunActive };
            first = settings.ActiveConnection;
            second = JiraConnection.Create();
            settings.ReplaceConnections(new[] { first, second });

            list = new IssueListViewModel(settings);
            list.Hydrate();
            list.Issues[0].IssueKey = "OPS-7";
        }


        private void SwitchTo(JiraConnection target)
        {
            list.LeaveConnection();
            settings.Activate(target);
            list.EnterConnection();
        }

        private static PersistedIssue Running(int minutesAgo)
        {
            return new PersistedIssue { Key = "X-1", TimerRunning = true, SessionStartTime = DateTime.Now.AddMinutes(-minutesAgo) };
        }


        [Test]
        public void ANewConnection_ShowsOneEmptyRow()
        {
            SwitchTo(second);

            Assert.That(list.Issues, Has.Count.EqualTo(1));
            Assert.That(list.Issues[0].IssueKey, Is.Null.Or.Empty);
        }


        [Test]
        public void TheSameKey_KeepsItsOwnTimeInEachConnection()
        {
            list.Issues[0].SetTimeElapsed(TimeSpan.FromMinutes(5));
            SwitchTo(second);
            list.Issues[0].IssueKey = "OPS-7";
            list.Issues[0].SetTimeElapsed(TimeSpan.FromMinutes(9));

            SwitchTo(first);

            Assert.That(list.Issues[0].WatchTimer.TimeElapsed, Is.EqualTo(TimeSpan.FromMinutes(5)));
            Assert.That(second.PersistedIssues.Single().TotalTime, Is.EqualTo(TimeSpan.FromMinutes(9)));
        }


        [Test]
        public void SavePause_LeavesTheTimerPausedWithItsTime()
        {
            settings.SaveTimerState = SaveTimerSetting.SavePause;
            list.Issues[0].SetTimeElapsed(TimeSpan.FromMinutes(5));
            list.Issues[0].WatchTimer.Start();

            SwitchTo(second);
            SwitchTo(first);

            Assert.That(list.Issues[0].WatchTimer.Running, Is.False);
            Assert.That(list.Issues[0].WatchTimer.TimeElapsed, Is.EqualTo(TimeSpan.FromMinutes(5)).Within(TimeSpan.FromSeconds(5)));
        }


        [Test]
        public void SaveRunActive_CountsTheTimeSpentAway()
        {
            list.Issues[0].WatchTimer.Start();
            SwitchTo(second);
            first.PersistedIssues[0].SessionStartTime = DateTime.Now.AddMinutes(-10);

            SwitchTo(first);

            Assert.That(list.Issues[0].WatchTimer.Running, Is.True);
            Assert.That(list.Issues[0].WatchTimer.TimeElapsed, Is.EqualTo(TimeSpan.FromMinutes(10)).Within(TimeSpan.FromSeconds(5)));
        }


        [Test]
        public void NoSave_KeepsTheRowsWithoutTime()
        {
            settings.SaveTimerState = SaveTimerSetting.NoSave;
            list.Issues[0].SetTimeElapsed(TimeSpan.FromMinutes(5));

            SwitchTo(second);
            settings.SaveTimerState = SaveTimerSetting.SavePause;
            SwitchTo(first);

            Assert.That(list.Issues[0].IssueKey, Is.EqualTo("OPS-7"));
            Assert.That(list.Issues[0].WatchTimer.TimeElapsed, Is.EqualTo(TimeSpan.Zero));
        }


        [Test]
        public void ChoosingResetLater_DoesNotDropTimeOutOfSight()
        {
            settings.SaveTimerState = SaveTimerSetting.SavePause;
            list.Issues[0].SetTimeElapsed(TimeSpan.FromMinutes(5));
            SwitchTo(second);
            settings.SaveTimerState = SaveTimerSetting.NoSave;

            SwitchTo(first);

            Assert.That(list.Issues[0].WatchTimer.TimeElapsed, Is.EqualTo(TimeSpan.FromMinutes(5)));
        }


        [Test]
        public void Background_PauseAll_KeepsTheTimeUntilNow_AndLeavesTheActiveConnection()
        {
            second.PersistedIssues.Add(Running(10));
            first.PersistedIssues.Add(Running(10));

            list.Background.PauseAll();

            Assert.That(second.PersistedIssues[0].TimerRunning, Is.False);
            Assert.That(second.PersistedIssues[0].TotalTime, Is.EqualTo(TimeSpan.FromMinutes(10)).Within(TimeSpan.FromSeconds(5)));
            Assert.That(first.PersistedIssues[0].TimerRunning, Is.True);
        }


        [Test]
        public void Background_LockPausesAndUnlockResumes()
        {
            second.PersistedIssues.Add(Running(10));

            list.Background.PauseForLock();
            Assert.That(list.Background.RunningCount, Is.Zero);

            list.Background.ResumeAfterLock();
            Assert.That(list.Background.RunningCount, Is.EqualTo(1));
            Assert.That(second.PersistedIssues[0].TotalTime, Is.EqualTo(TimeSpan.FromMinutes(10)).Within(TimeSpan.FromSeconds(5)));
        }


        [Test]
        public void AtConcurrencyLimit_CountsTimersOfOtherConnections()
        {
            settings.AllowMultipleTimers = true;
            settings.MaxConcurrentTimers = 2;
            second.PersistedIssues.Add(Running(1));
            Assert.That(list.AtConcurrencyLimit, Is.False);

            list.Issues[0].WatchTimer.Start();

            Assert.That(list.RunningCount, Is.EqualTo(2));
            Assert.That(list.AtConcurrencyLimit, Is.True);
        }


        [Test]
        public void PendingTime_AddsUpWhatCanStillBeLoaded()
        {
            DateTime now = DateTime.Now;
            var rows = new List<PersistedIssue>
            {
                new PersistedIssue(),
                new PersistedIssue { TotalTime = TimeSpan.FromSeconds(30) },
                new PersistedIssue { TotalTime = TimeSpan.FromMinutes(5) },
                new PersistedIssue { TotalTime = TimeSpan.FromMinutes(1), TimerRunning = true, SessionStartTime = now.AddMinutes(-2) }
            };

            Assert.That(PersistedTimers.PendingTime(rows, now), Is.EqualTo(new TimeSpan(0, 8, 30)));
            Assert.That(PersistedTimers.PendingTime(rows.Take(1), now), Is.EqualTo(TimeSpan.Zero));
            Assert.That(list.PendingTime, Is.EqualTo(TimeSpan.Zero));
        }
    }


    [TestFixture]
    public class ActiveJiraOperationsTest
    {
        [Test]
        public async Task ALoadInFlight_EndsInTheClientItStartedWith()
        {
            var entered = new ManualResetEventSlim();
            var release = new ManualResetEventSlim();
            var before = new Mock<IJiraOperations>();
            var after = new Mock<IJiraOperations>();
            before.Setup(j => j.PostComment("A-1", "c")).Returns(() =>
            {
                entered.Set();
                release.Wait(TimeSpan.FromSeconds(10));
                return JiraResult.Ok();
            });
            before.Setup(j => j.PostWorklog("A-1", It.IsAny<DateTimeOffset>(), It.IsAny<TimeSpan>(), It.IsAny<string>(), It.IsAny<EstimateUpdateMethods>(), It.IsAny<string>())).Returns(JiraResult<string>.Ok("1"));
            after.Setup(j => j.PostComment("A-1", "c")).Returns(JiraResult.Ok());
            after.Setup(j => j.PostWorklog("A-1", It.IsAny<DateTimeOffset>(), It.IsAny<TimeSpan>(), It.IsAny<string>(), It.IsAny<EstimateUpdateMethods>(), It.IsAny<string>())).Returns(JiraResult<string>.Ok("2"));

            var active = new ActiveJiraOperations(before.Object);
            var service = new IssueJiraService(active, new Settings { PostWorklogComment = WorklogCommentSetting.WorklogAndComment });

            Task<PostWorklogResult> first = service.PostWorklogAsync("A-1", DateTimeOffset.Now, TimeSpan.FromMinutes(1), "c", EstimateUpdateMethods.Auto, "");
            Assert.That(entered.Wait(TimeSpan.FromSeconds(10)), Is.True);
            active.Current = after.Object;
            release.Set();
            await first;

            before.Verify(j => j.PostWorklog("A-1", It.IsAny<DateTimeOffset>(), It.IsAny<TimeSpan>(), It.IsAny<string>(), It.IsAny<EstimateUpdateMethods>(), It.IsAny<string>()), Times.Once());
            after.VerifyNoOtherCalls();

            await service.PostWorklogAsync("A-1", DateTimeOffset.Now, TimeSpan.FromMinutes(1), "c", EstimateUpdateMethods.Auto, "");
            after.Verify(j => j.PostWorklog("A-1", It.IsAny<DateTimeOffset>(), It.IsAny<TimeSpan>(), It.IsAny<string>(), It.IsAny<EstimateUpdateMethods>(), It.IsAny<string>()), Times.Once());
        }
    }
}
