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
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StopWatch
{
    /// <summary>
    /// Asks for confirmation before something discards time not loaded to
    /// Jira: removing a row or a connection, or changing connection while
    /// timers are set to reset. Cancel is both the default (Enter) and the escape
    /// (Esc) button, so neither key discards the time.
    ///
    /// Closes with true to confirm, false to cancel.
    /// </summary>
    internal partial class ConfirmRemoveWindow : Window
    {
        #region public methods
        public ConfirmRemoveWindow()
        {
            // Designer / previewer only.
            InitializeComponent();
        }


        public ConfirmRemoveWindow(string issueKey, TimeSpan pendingTime, bool running)
            : this(
                "Remove issue row",
                $"{(string.IsNullOrEmpty(issueKey) ? "This row" : issueKey)} has {JiraTimeHelpers.TimeSpanToDisplayTime(pendingTime)} that hasn't been loaded to Jira. Remove it anyway?",
                "Remove")
        {
            tbRunning.IsVisible = running;
        }


        public ConfirmRemoveWindow(string title, string message, string confirmText)
            : this()
        {
            Title = title;
            tbMessage.Text = message;
            btnRemove.Content = confirmText;

            Opened += (s, e) =>
            {
                if (OperatingSystem.IsWindows())
                    NativeMethods.SetTitleBarDarkMode(this, StopWatch.Theme.Current.Mode == ThemeMode.Dark);

                // Enter must land on Cancel, never on the other button.
                btnCancel.Focus();
            };
        }
        #endregion


        #region private eventhandlers
        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            Close(true);
        }


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close(false);
        }
        #endregion
    }
}
