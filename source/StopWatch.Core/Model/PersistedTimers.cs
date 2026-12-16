using System;
using System.Collections.Generic;
using System.Linq;

namespace StopWatch
{
    /// <summary>What can be done to issue rows while they are only saved data, not rows on screen.</summary>
    internal static class PersistedTimers
    {
        /// <summary>Whether this much time can still be loaded to Jira, which rounds up to the minute.</summary>
        public static bool IsPending(TimeSpan elapsed)
        {
            return Math.Ceiling(elapsed.TotalMinutes) >= 1;
        }


        /// <summary>What the timer holds at <paramref name="now"/>, counting on if it was saved running.</summary>
        public static TimeSpan Elapsed(PersistedIssue issue, DateTime now)
        {
            return issue.TimerRunning ? issue.TotalTime + (now - issue.SessionStartTime) : issue.TotalTime;
        }


        /// <summary>The time of these rows that has not been loaded to Jira.</summary>
        public static TimeSpan PendingTime(IEnumerable<PersistedIssue> issues, DateTime now)
        {
            TimeSpan sum = TimeSpan.Zero;
            foreach (TimeSpan elapsed in issues.Select(i => Elapsed(i, now)).Where(IsPending))
                sum += elapsed;
            return sum;
        }


        /// <summary>Stops a saved timer, keeping what it had counted.</summary>
        public static void Pause(PersistedIssue issue, DateTime now)
        {
            if (!issue.TimerRunning)
                return;

            issue.TotalTime = Elapsed(issue, now);
            issue.TimerRunning = false;
        }


        public static void Resume(PersistedIssue issue, DateTime now)
        {
            if (issue.TimerRunning)
                return;

            issue.SessionStartTime = now;
            issue.TimerRunning = true;
        }


        /// <summary>
        /// Does to these rows what closing the application would. Applied when
        /// a connection is left, not when it is returned to: otherwise picking
        /// "reset" later would silently drop the time of connections out of sight.
        /// </summary>
        public static void ApplyExitSetting(List<PersistedIssue> issues, SaveTimerSetting setting, DateTime now)
        {
            for (int i = 0; i < issues.Count; i++)
            {
                if (setting == SaveTimerSetting.NoSave)
                    issues[i] = new PersistedIssue { Key = issues[i].Key };
                else if (setting == SaveTimerSetting.SavePause)
                    Pause(issues[i], now);
            }
        }
    }
}
