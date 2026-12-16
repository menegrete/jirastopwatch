using System;
using System.Collections.Generic;
using System.Linq;

namespace StopWatch
{
    /// <summary>
    /// The timers that keep running in connections other than the active one.
    /// They have no row on screen: they are saved data whose elapsed time is
    /// worked out from when they were left.
    /// </summary>
    internal class BackgroundTimers
    {
        private readonly Settings settings;
        private PersistedIssue pausedByLock;

        public BackgroundTimers(Settings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }


        public int RunningCount
        {
            get { return Running.Count(); }
        }


        public void PauseAll()
        {
            DateTime now = DateTime.Now;
            foreach (PersistedIssue issue in Running.ToList())
                PersistedTimers.Pause(issue, now);
        }


        /// <summary>Pauses the first one running and remembers it, as the session lock does with the rows on screen.</summary>
        public void PauseForLock()
        {
            pausedByLock = Running.FirstOrDefault();
            if (pausedByLock != null)
                PersistedTimers.Pause(pausedByLock, DateTime.Now);
        }


        public void ResumeAfterLock()
        {
            if (pausedByLock != null)
                PersistedTimers.Resume(pausedByLock, DateTime.Now);
            pausedByLock = null;
        }


        /// <summary>Drops what the last lock paused; its connection may be on screen by now.</summary>
        public void ForgetLock()
        {
            pausedByLock = null;
        }


        private IEnumerable<PersistedIssue> Running
        {
            get
            {
                return settings.Connections
                    .Where(c => c != settings.ActiveConnection)
                    .SelectMany(c => c.PersistedIssues)
                    .Where(i => i.TimerRunning);
            }
        }
    }
}
