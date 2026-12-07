// Settings > Touchpad Gestures. MacDock only reads Windows' touchpad settings; it never changes them.

using System;
using System.Collections.Generic;

namespace MacDock
{
    sealed partial class SettingsForm
    {
        // Windows' own multi-finger gestures that are switched on and would react at the same time.
        static string WindowsGestureConflicts()
        {
            var on = new List<string>();
            foreach (string[] g in new[] { new[] { "ThreeFingerSlideEnabled", "three-finger swipes" }, new[] { "FourFingerSlideEnabled", "four-finger swipes" }, new[] { "ThreeFingerTapEnabled", "the three-finger tap" } })
            {
                try
                {
                    object v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\PrecisionTouchPad", g[0], null);
                    if (v == null || (v is int && (int)v != 0)) on.Add(Lang.T(g[1]));
                }
                catch { }
            }
            return string.Join(Lang.T(" and "), on);
        }

        void TouchpadGesturesPage()
        {
            bool pad = TouchpadReader.Present();
            Head(Lang.T("Touchpad gestures"));
            var c = NewCard();
            Toggle(c, Lang.T("macOS-style gestures"), GestureActions.Enabled, v => SetCfg.SetBool("mac-gestures", v));
            Note(pad ? Lang.T("Precision touchpad found. Changes apply at once.")
                     : Lang.T("No precision touchpad found, so gestures will not work here."));

            Head(Lang.T("Mission Control and desktops"));
            c = NewCard();
            Switch(c, Lang.T("Swipe up: Mission Control"), "up");
            Switch(c, Lang.T("Swipe down: App Expose"), "down");
            Switch(c, Lang.T("Swipe sideways: switch desktops"), "sides");
            Switch(c, Lang.T("Natural desktop direction"), "natural");
            Switch(c, Lang.T("Five fingers up: Stage Manager"), "five-up");
            Note(Lang.T("Swipes use three or four fingers. Desktops use the count that apps below don't."));

            Head(Lang.T("Launchpad and desktop"));
            c = NewCard();
            FingerRow(c, Lang.T("Pinch: Launchpad"), "pinch", "five-pinch");
            FingerRow(c, Lang.T("Spread: show desktop"), "spread", "five-spread");
            Note(Lang.T("Thumb + 3 means your thumb and three fingers."));

            Head(Lang.T("Swipe between apps"));
            c = NewCard();
            Switch(c, Lang.T("Swipe sideways between apps"), "apps");
            Choice(c, Lang.T("Fingers"), "gesture-apps-fingers", new[] { "3", "4", Lang.T("3 or 4") }, new[] { "three", "four", "both" }, 1);
            Switch(c, Lang.T("Natural direction"), "apps-natural");
            Switch(c, Lang.T("Start again past the last app"), "apps-wrap");
            Note(Lang.T("Apps slide with your fingers. Natural direction: they follow your fingers."));

            Head(Lang.T("Edge swipes"));
            c = NewCard();
            int edge = !SetCfg.GetBool("gesture-edge", true) ? 0 : SetCfg.Get("gesture-edge-opens") == "control" ? 2 : 1;
            PickerRow(c, Lang.T("From the right edge"), new[] { Lang.T("Off"), Lang.T("Notifications"), Lang.T("Control Center") }, edge, i =>
            {
                SetCfg.SetBool("gesture-edge", i != 0);
                if (i != 0) SetCfg.Set("gesture-edge-opens", i == 2 ? "control" : "notifications", false);
                return true;
            }, Lang.T("Couldn't save"));
            Switch(c, Lang.T("From the left edge: Widgets"), "edge-left");
            Note(Lang.T("Swipe in with two fingers."));

            Head(Lang.T("Point and click"));
            c = NewCard();
            Switch(c, Lang.T("Three-finger tap: Look up"), "lookup");

            Head(Lang.T("Zoom and rotate"));
            c = NewCard();
            Switch(c, Lang.T("Zoom"), "zoom");
            Switch(c, Lang.T("Rotate with two fingers"), "rotate");
            Note(Lang.T("Zoom: pinch, Ctrl+scroll or two-finger double-tap, in Quick Look pictures and Notes. Rotate: Quick Look."));

            Head(Lang.T("Three-finger drag"));
            c = NewCard();
            Toggle(c, Lang.T("Three-finger drag"), SetCfg.GetBool("gesture-drag", false), v => SetCfg.SetBool("gesture-drag", v));
            Choice(c, Lang.T("Pointer speed while dragging"), "gesture-drag-speed", new[] { Lang.T("Slow"), Lang.T("Normal"), Lang.T("Fast"), Lang.T("Faster") }, new[] { "slow", "normal", "fast", "faster" }, 1);
            Choice(c, Lang.T("Keep dragging after lifting"), "gesture-drag-hold", new[] { Lang.T("Off"), Lang.T("0.3 s"), Lang.T("0.6 s"), Lang.T("1 s") }, new[] { "off", "short", "medium", "long" }, 1);
            Choice(c, Lang.T("Drag start distance"), "gesture-drag-start", new[] { Lang.T("Short"), Lang.T("Normal"), Lang.T("Long") }, new[] { "short", "normal", "long" }, 1);
            Note(Lang.T("Drag moves windows and selects text. While on, swipes need four fingers."));

            Head(Lang.T("Feel"));
            c = NewCard();
            string s = SetCfg.Get("gesture-sensitivity");
            PickerRow(c, Lang.T("Sensitivity"), new[] { Lang.T("Low"), Lang.T("Medium"), Lang.T("High") }, s == "low" ? 0 : s == "high" ? 2 : 1,
                i => { SetCfg.Set("gesture-sensitivity", i == 0 ? "low" : i == 2 ? "high" : "medium", false); return true; }, Lang.T("Couldn't save"));

            Head(Lang.T("Windows gestures"));
            c = NewCard();
            Link(c, Lang.T("Open Windows touchpad settings"), null, () => { try { System.Diagnostics.Process.Start("ms-settings:devices-touchpad"); } catch (Exception ex) { Program.Log(ex); } });
            string clash = WindowsGestureConflicts();
            Note(clash.Length == 0 ? Lang.T("Only MacDock reacts to three- and four-finger gestures.")
                : string.Format(Lang.T("Windows also reacts to {0}. Set these to Nothing there."), clash));
        }

        // One picker over two saved switches (thumb + 3 fingers, and five fingers); every combination stays reachable.
        void FingerRow(SetCard c, string label, string four, string five)
        {
            int at = (SetCfg.GetBool("gesture-" + four, true) ? 1 : 0) + (SetCfg.GetBool("gesture-" + five, true) ? 2 : 0);
            PickerRow(c, label, new[] { Lang.T("Off"), Lang.T("Thumb + 3"), Lang.T("Five fingers"), Lang.T("Either") }, at, i =>
            {
                SetCfg.SetBool("gesture-" + four, (i & 1) != 0);
                SetCfg.SetBool("gesture-" + five, (i & 2) != 0);
                return true;
            }, Lang.T("Couldn't save"));
        }

        void Choice(SetCard c, string label, string key, string[] names, string[] values, int fallback)
        {
            int at = Array.IndexOf(values, SetCfg.Get(key));
            PickerRow(c, label, names, at < 0 ? fallback : at, i => { SetCfg.Set(key, values[i], false); return true; }, Lang.T("Couldn't save"));
        }

        void Switch(SetCard c, string label, string key)
        {
            Toggle(c, label, SetCfg.GetBool("gesture-" + key, true), v => SetCfg.SetBool("gesture-" + key, v));
        }
    }
}
