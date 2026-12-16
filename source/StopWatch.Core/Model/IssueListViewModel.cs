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
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace StopWatch
{
    /// <summary>
    /// The list of issue rows the main window shows.
    ///
    /// Replaces MainForm's InitializeIssueControls, which instantiated N
    /// controls and positioned them by hand at a fixed row height. The list is
    /// now a collection and the window is a view of it, which is what lets rows
    /// have the height their own content needs.
    /// </summary>
    internal class IssueListViewModel : INotifyPropertyChanged
    {
        #region public members
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Raised when any row's timer is started.</summary>
        public event EventHandler<IssueViewModel> TimerStarted;

        /// <summary>Raised when any row's timer is reset.</summary>
        public event EventHandler<IssueViewModel> TimerReset;

        /// <summary>Raised when the user asks to remove a row.</summary>
        public event EventHandler<IssueViewModel> RemoveRequested;

        public ObservableCollection<IssueViewModel> Issues { get; private set; }


        /// <summary>
        /// The selected row, or null while the list is empty. Exactly one row
        /// carries IsCurrent, which is what the row template highlights.
        /// </summary>
        public IssueViewModel Current
        {
            get { return currentIndex >= 0 && currentIndex < Issues.Count ? Issues[currentIndex] : null; }
        }


        public int CurrentIndex
        {
            get { return currentIndex; }
        }


        /// <summary>Sum of every row's elapsed time, as the bottom bar shows it.</summary>
        public TimeSpan TotalTime
        {
            get { return totalTime; }
        }


        public string TotalTimeText
        {
            get { return JiraTimeHelpers.TimeSpanToDisplayTime(totalTime); }
        }


        /// <summary>
        /// Whether another row can be added. False once the list has reached
        /// the configured maximum.
        /// </summary>
        public bool CanAdd
        {
            get { return Issues.Count < settings.MaxIssues; }
        }


        /// <summary>
        /// Whether rows can be removed. A single remaining row cannot be
        /// removed, which is what disabled the button before.
        /// </summary>
        public bool CanRemove
        {
            get { return Issues.Count > 1; }
        }


        /// <summary>
        /// Whether starting one more timer would exceed the configured
        /// concurrent-timer limit. Used to explain, on a paused row's
        /// start/stop button, why starting it will not do anything - the same
        /// "stay enabled, tooltip is the explanation" approach as <see cref="CanAdd"/>.
        /// Always false when multiple timers are not allowed, since the
        /// single-timer rule (not this limit) governs that case.
        /// </summary>
        public bool AtConcurrencyLimit
        {
            get { return settings.AllowMultipleTimers && RunningCount >= settings.MaxConcurrentTimers; }
        }


        /// <summary>How many timers run, in this list and in the connections that are not active.</summary>
        public int RunningCount
        {
            get { return Running.Count() + Background.RunningCount; }
        }


        /// <summary>The timers still running in the connections that are not active.</summary>
        public BackgroundTimers Background { get; private set; }


        /// <summary>The time in this list that has not been loaded to Jira.</summary>
        public TimeSpan PendingTime
        {
            get { return PersistedTimers.PendingTime(Issues.Select(i => i.Persist()), DateTime.Now); }
        }


        /// <summary>How much room each row takes. Persisted; see the issue-list spec.</summary>
        public ListDensity Density
        {
            get { return settings.ListDensity; }
            set
            {
                if (settings.ListDensity == value)
                    return;

                settings.ListDensity = value;
                Raise("Density");
            }
        }
        #endregion


        #region public methods
        public IssueListViewModel(Settings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            this.settings = settings;
            Background = new BackgroundTimers(settings);

            Issues = new ObservableCollection<IssueViewModel>();
            Issues.CollectionChanged += Issues_CollectionChanged;
        }


        /// <summary>
        /// Announces that <see cref="Density"/> changed after being written
        /// directly to Settings, as the settings dialog does, bypassing the
        /// property setter above and the change notification it would
        /// otherwise raise. Without this, the list keeps the row template it
        /// already had until the next restart, even though the new density is
        /// already saved.
        /// </summary>
        public void NotifyDensityChanged()
        {
            Raise("Density");
        }


        /// <summary>
        /// Same idea as <see cref="NotifyDensityChanged"/>, for the time
        /// display format: the settings dialog writes it to
        /// <see cref="JiraTimeHelpers.TimeDisplayFormat"/> directly, so the
        /// total and every row have to be told explicitly to re-read it.
        /// </summary>
        public void NotifyTimeDisplayFormatChanged()
        {
            Raise("TotalTimeText");

            foreach (IssueViewModel issue in Issues)
                issue.NotifyTimeDisplayFormatChanged();
        }


        /// <summary>
        /// Fills the list from what the last run saved, one row per persisted
        /// issue and at least one row always.
        /// </summary>
        public void Hydrate()
        {
            Hydrate(settings.SaveTimerState);
        }


        /// <summary>
        /// Captures the list for when its connection is active again, with
        /// its timers as closing the application would leave them.
        /// </summary>
        public void LeaveConnection()
        {
            Persist();
            PersistedTimers.ApplyExitSetting(settings.PersistedIssues, settings.SaveTimerState, DateTime.Now);
        }


        /// <summary>Fills the list with the rows of the connection that just became active, exactly as they were left.</summary>
        public void EnterConnection()
        {
            Background.ForgetLock();
            Hydrate(SaveTimerSetting.SaveRunActive);
        }


        private void Hydrate(SaveTimerSetting saveTimerState)
        {
            Issues.Clear();

            int count = Math.Max(1, Math.Min(settings.IssueCount, settings.MaxIssues));

            for (int i = 0; i < count; i++)
            {
                IssueViewModel issue = NewIssue();

                if (i < settings.PersistedIssues.Count)
                    issue.Hydrate(settings.PersistedIssues[i], saveTimerState);

                Issues.Add(issue);
            }

            SetCurrent(0);
            Refresh();
        }


        /// <summary>Captures the list for the next run.</summary>
        public void Persist()
        {
            settings.IssueCount = Issues.Count;

            settings.PersistedIssues.Clear();
            foreach (IssueViewModel issue in Issues)
                settings.PersistedIssues.Add(issue.Persist());
        }


        /// <summary>
        /// Adds a row, unless the list is already at the configured maximum.
        /// Returns the row that was added, or null when the limit stopped it.
        /// </summary>
        public IssueViewModel Add()
        {
            if (!CanAdd)
                return null;

            IssueViewModel issue = NewIssue();
            Issues.Add(issue);
            settings.IssueCount = Issues.Count;

            SetCurrent(Issues.Count - 1);
            return issue;
        }


        /// <summary>
        /// Removes a row, unless it is the last one left. Selection stays as
        /// close as it can to where it was.
        /// </summary>
        public void Remove(IssueViewModel issue)
        {
            if (issue == null || !CanRemove || !Issues.Contains(issue))
                return;

            int index = Issues.IndexOf(issue);

            issue.TimerStarted -= issue_TimerStarted;
            Issues.Remove(issue);
            settings.IssueCount = Issues.Count;

            SetCurrent(Math.Min(index, Issues.Count - 1));
            Refresh();
        }


        /// <summary>Moves a row to a different position, keeping it selected.</summary>
        public void Move(IssueViewModel issue, int newIndex)
        {
            if (issue == null || !Issues.Contains(issue))
                return;

            if (newIndex < 0 || newIndex >= Issues.Count)
                return;

            Issues.Move(Issues.IndexOf(issue), newIndex);
            SetCurrent(newIndex);
        }


        /// <summary>Moves a row one position up the list. Does nothing if it is already first.</summary>
        public void MoveUp(IssueViewModel issue)
        {
            if (issue == null || !Issues.Contains(issue))
                return;

            Move(issue, Issues.IndexOf(issue) - 1);
        }


        /// <summary>Moves a row one position down the list. Does nothing if it is already last.</summary>
        public void MoveDown(IssueViewModel issue)
        {
            if (issue == null || !Issues.Contains(issue))
                return;

            Move(issue, Issues.IndexOf(issue) + 1);
        }


        /// <summary>Selects the row above, or stays put at the top of the list.</summary>
        public void SelectPrevious()
        {
            if (currentIndex <= 0)
                return;

            SetCurrent(currentIndex - 1);
        }


        /// <summary>Selects the row below, or stays put at the bottom of the list.</summary>
        public void SelectNext()
        {
            if (currentIndex < 0 || currentIndex >= Issues.Count - 1)
                return;

            SetCurrent(currentIndex + 1);
        }


        public void SetCurrent(IssueViewModel issue)
        {
            if (issue == null || !Issues.Contains(issue))
                return;

            SetCurrent(Issues.IndexOf(issue));
        }


        public void SetCurrent(int index)
        {
            if (Issues.Count == 0)
            {
                currentIndex = -1;
                return;
            }

            currentIndex = Math.Max(0, Math.Min(index, Issues.Count - 1));

            for (int i = 0; i < Issues.Count; i++)
                Issues[i].IsCurrent = i == currentIndex;

            Raise("Current");
            Raise("CurrentIndex");
        }


        /// <summary>
        /// Re-reads every row's timer and the total. The window drives this on
        /// its tick, the same contract the other view models use.
        /// </summary>
        public void Refresh()
        {
            foreach (IssueViewModel issue in Issues)
                issue.Refresh();

            TimeSpan sum = TimeSpan.Zero;
            foreach (IssueViewModel issue in Issues)
                sum += issue.TimeElapsed;

            if (sum != totalTime)
            {
                totalTime = sum;
                Raise("TotalTime");
                Raise("TotalTimeText");
            }

            Raise("AtConcurrencyLimit");
        }


        /// <summary>
        /// Pauses every row but the one given. This is the single-timer rule,
        /// which used to live in MainForm's TimerStarted handler.
        /// </summary>
        public void PauseAllBut(IssueViewModel issue)
        {
            foreach (IssueViewModel other in Issues)
                if (other != issue)
                    other.Pause();
        }


        /// <summary>Every row whose timer is running, in the order shown.</summary>
        public IEnumerable<IssueViewModel> Running
        {
            get { return Issues.Where(i => i.WatchTimer.Running); }
        }


        /// <summary>
        /// Tells the list that the running set may have changed (a row
        /// started or paused), so that anything bound to
        /// <see cref="AtConcurrencyLimit"/> re-reads it. Explicit rather than
        /// automatic because starting is the only row transition this class
        /// hears about directly - pausing is called straight on the row from
        /// the window, mirroring how <see cref="CanAdd"/> is refreshed at its
        /// own call sites instead of on every possible mutation.
        /// </summary>
        public void NotifyRunningSetMayHaveChanged()
        {
            Raise("AtConcurrencyLimit");
        }
        #endregion


        #region private methods
        private IssueViewModel NewIssue()
        {
            IssueViewModel issue = new IssueViewModel();
            issue.TimerStarted += issue_TimerStarted;
            return issue;
        }


        private void issue_TimerStarted(object sender, EventArgs e)
        {
            EventHandler<IssueViewModel> handler = TimerStarted;
            if (handler != null)
                handler(this, (IssueViewModel)sender);
        }


        private void Issues_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Raise("CanAdd");
            Raise("CanRemove");

            for (int i = 0; i < Issues.Count; i++)
            {
                Issues[i].IsFirst = i == 0;
                Issues[i].IsLast = i == Issues.Count - 1;
            }
        }


        /// <summary>
        /// Reports a reset to whoever is listening. Rows do not raise this
        /// themselves, because a reset is driven from the window.
        /// </summary>
        public void NotifyReset(IssueViewModel issue)
        {
            Refresh();

            EventHandler<IssueViewModel> handler = TimerReset;
            if (handler != null)
                handler(this, issue);
        }


        /// <summary>Passes a row's remove request on to the window.</summary>
        public void RequestRemove(IssueViewModel issue)
        {
            EventHandler<IssueViewModel> handler = RemoveRequested;
            if (handler != null)
                handler(this, issue);
        }


        private void Raise(string property)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(property));
        }
        #endregion


        #region private members
        private readonly Settings settings;

        private int currentIndex = -1;
        private TimeSpan totalTime;
        #endregion
    }
}
