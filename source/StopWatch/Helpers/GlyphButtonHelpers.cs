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
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace StopWatch
{
    /// <summary>Shared behaviour for the small glyph-only icon buttons (<c>glyph</c> class), used by both the main window's row templates and the mini view's.</summary>
    static internal class GlyphButtonHelpers
    {
        /// <summary>
        /// Swaps a copy icon's glyph for a check mark for a moment, then
        /// restores it. Purely visual - nothing here is persisted, so a row
        /// refresh mid-flash simply leaves the timer to restore the glyph.
        /// </summary>
        public static void FlashCopyConfirmation(Button button)
        {
            Path glyph = button.Content as Path;
            if (glyph == null)
                return;

            Geometry check = button.FindResource("GlyphCheck") as Geometry;
            if (check == null)
                return;

            Geometry original = glyph.Data;
            glyph.Data = check;

            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                glyph.Data = original;
            };
            timer.Start();
        }


        /// <summary>
        /// Whether the Click being handled right now was made with Shift held.
        /// Only meaningful inside a Click handler of a window that called
        /// <see cref="TrackShiftClick"/>.
        /// </summary>
        public static bool IsShiftClick { get; private set; }


        /// <summary>
        /// Keeps <see cref="IsShiftClick"/> up to date for the window's
        /// buttons. Avalonia's Click event carries no key modifiers, but a
        /// button raises it while handling PointerReleased: the flag is set on
        /// the way down to the button and cleared on the way back up, so it
        /// never leaks into a later click or one made from the keyboard.
        /// </summary>
        public static void TrackShiftClick(Window window)
        {
            window.AddHandler(InputElement.PointerReleasedEvent,
                (s, e) => IsShiftClick = e.KeyModifiers.HasFlag(KeyModifiers.Shift),
                RoutingStrategies.Tunnel, handledEventsToo: true);
            window.AddHandler(InputElement.PointerReleasedEvent,
                (s, e) => IsShiftClick = false,
                RoutingStrategies.Bubble, handledEventsToo: true);
        }


        /// <summary>
        /// Sets the copy buttons' tooltips, which the window's XAML reads as
        /// resources, to what they copy with the current settings.
        /// </summary>
        public static void ApplyCopyToolTips(Window window, Settings settings)
        {
            window.Resources["CopyIssueToolTip"] = JiraKeyHelpers.CopyToolTip(settings.CopyFormat, settings.JiraBaseUrl, "issue");
            window.Resources["CopyParentToolTip"] = JiraKeyHelpers.CopyToolTip(settings.CopyFormat, settings.JiraBaseUrl, "parent issue");
        }
    }
}
