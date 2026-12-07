// Settings > Dynamic Island pages: General, Widgets, Now Playing, Alerts, Pop-ups, Gestures, Advanced (Internet: NetCfg.cs).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace MacDock
{
    sealed partial class SettingsForm
    {
        // General and appearance.
        void IslandPage()
        {
            Head(Lang.T("General and size"));
            SetCard c = NewCard();
            Toggle(c, Lang.T("Show Dynamic Island"), SetCfg.GetBool("island", true), v => { SetCfg.SetBool("island", v); IslandForm.SetEnabled(v); });
            {
                SetRow sizeRow = null;
                int span = IslandCfg.MaxSize - IslandCfg.MinSize;
                sizeRow = SliderRow(c, string.Format(Lang.T("Island size  {0}%"), IslandCfg.Size), (IslandCfg.Size - IslandCfg.MinSize) / (double)span, true, v =>
                {
                    int pct = IslandCfg.MinSize + (int)Math.Round(v * span / 5) * 5; // 5% steps
                    if (pct == IslandCfg.Size) return;
                    IslandCfg.Size = pct;
                    sizeRow.Label = string.Format(Lang.T("Island size  {0}%"), pct); sizeRow.Invalidate();
                });
            }

            {
                string[] tiles = { "medium", "large", "small" }, names = { Lang.T("Medium"), Lang.T("Large"), Lang.T("Small") };
                int at = Math.Max(0, Array.IndexOf(tiles, SetCfg.Get("island-tile-size")));
                Link(c, Lang.T("Tile size"), names[at], () =>
                {
                    SetCfg.Set("island-tile-size", tiles[(at + 1) % tiles.Length], false);
                    IslandForm.RefreshSize(); // the open island takes the new tiles at once
                    BuildPage(current);
                });
            }

            Head(Lang.T("Features"));
            SubPageCard("island-widgets", "island-alerts", "island-popups", "island-gestures", "island-internet", "island-advanced");

            IslandTabBarSettings();

            IslandFeelSettings();

            CardColourSettings();

            AppStyleSettings();
        }

        // Everything that is a card in the island, grouped by type.
        void IslandWidgetsPage()
        {
            Head(Lang.T("Smart Stack"));
            SetCard c = NewCard();
            HubToggle(c, Lang.T("Smart Stack (swipe between cards)"), "island-stack", true);
            HubToggle(c, Lang.T("Stack depth animation"), "island-stack-depth", true);

            CardOrderSettings();

            PlaceCardSettings();

            Head(Lang.T("Productivity"));
            c = NewCard();
            HubToggle(c, Lang.T("Quick notes and reminders"), "island-notes", true);
            HubToggle(c, Lang.T("Timer and stopwatch"), "island-timer", true);
            HubToggle(c, Lang.T("Screen Time (count app use, kept on this PC)"), "screentime-on", true);

            Head(Lang.T("Activities and sharing"));
            LiveAndShareSettings();

            Head(Lang.T("Focus and health"));
            c = NewCard();
            HubToggle(c, Lang.T("Do Not Disturb switcher (Focus tab)"), "island-dnd", true);
            HubToggle(c, Lang.T("Pomodoro timer"), "island-pomodoro", true);
            HubToggle(c, Lang.T("Water reminders"), "island-water", true);
            HubToggle(c, Lang.T("Stand-up reminders"), "island-stand", true);
            HubToggle(c, Lang.T("Focus and habit rings"), "island-rings", true);
            CycleRow(c, Lang.T("Focus length"), "island-pomo-focus", new[] { 15, 25, 30, 45, 50, 60 }, 25, Lang.T(" min"));
            CycleRow(c, Lang.T("Break length"), "island-pomo-break", new[] { 5, 10, 15 }, 5, Lang.T(" min"));
            CycleRow(c, Lang.T("Daily water goal"), "island-water-goal", new[] { 4, 6, 8, 10, 12 }, 8, Lang.T(" glasses"));
            CycleRow(c, Lang.T("Water reminder every"), "island-water-every", new[] { 30, 45, 60, 90, 120 }, 60, Lang.T(" min"));
            CycleRow(c, Lang.T("Stand-up reminder every"), "island-stand-every", new[] { 30, 45, 60, 90 }, 45, Lang.T(" min"));
            Note(Lang.T("Open the Focus tab for the timer and trackers."));

            Head(Lang.T("Calendar"));
            c = NewCard();
            HubToggle(c, Lang.T("Next meeting with Join button"), "island-calendar", true);
            Field(c, Lang.T("Calendar link or .ics file"), SetCfg.Get("island-ics"), null, true, v => SetCfg.Set("island-ics", v.Length == 0 ? null : v, true));
            Note(Lang.T("Paste a secret iCal address or the path to an .ics file."));
            c = NewCard();
            CalendarRegionSettings(c);
            Note(Lang.T("Tap the calendar card for the month view."));

            Head(Lang.T("Media"));
            c = NewCard();
            HubToggle(c, Lang.T("Screenshot actions"), "island-screenshot", true);

            CaptureLink();

            Head(Lang.T("Weather and info"));
            WeatherSettings();

            Head(Lang.T("Tools"));
            c = NewCard();
            HubToggle(c, Lang.T("Quick toggles (Wi-Fi, Bluetooth, Night Light, volume)"), "island-toggles", true);
            ControlsCardToggle(c);
            HubToggle(c, Lang.T("Calculator and converter"), "island-calc", true);
            Note(Lang.T("Currency and translation need Island Internet switches."));

            OnlineAndSearchSettings();

            Head(Lang.T("Shelf and clipboard"));
            c = NewCard();
            HubToggle(c, Lang.T("File shelf (drag files onto the island)"), "island-shelf", true);
            HubToggle(c, Lang.T("Drop actions (File Share, LocalSend, zip, copy path)"), "island-actions", true);
            HubToggle(c, Lang.T("Clipboard shelf (recent text, images and files)"), "island-clipboard", false);

            ImageToolsSettings();

            PinnedAppSettings();

            AiAppsSettings();

            Head(Lang.T("System"));
            c = NewCard();
            HubToggle(c, Lang.T("System glance (CPU, memory, network, Bluetooth battery)"), "island-glance", true);
            HubToggle(c, Lang.T("Storage category breakdown"), "island-storage-categories", true);

            LenovoSettings();

            IslandPlusSettings();
        }

        void IslandNowPlayingPage()
        {
            Head(Lang.T("Now Playing"));
            SetCard c = NewCard();
            HubToggle(c, Lang.T("Now Playing (artwork, scrubber, visualizer)"), "island-media", true);
            HubToggle(c, Lang.T("Now Playing on top (pinned above the Smart Stack)"), "island-np-strip", true);
            HubToggle(c, Lang.T("New song in Now Playing"), "island-pop-track", true);

            Head(Lang.T("Music"));
            c = NewCard();
            MusicAppPicker(c);
            Note(Lang.T("Opens when you press play and nothing is playing."));

            Head(Lang.T("Lyrics"));
            c = NewCard();
            HubToggle(c, Lang.T("Show lyrics in the expanded card"), LyricsFeed.Key, true);
            HubToggle(c, Lang.T("Show lyrics in the playing pill"), LyricsFeed.PillKey, true);
            Note(Lang.T("Sends song details to lrclib.net; needs internet features."));
            c = NewCard();
            Link(c, Lang.T("Internet features"), null, () => GoTo("island-internet", true));
        }

        // "Last played" or one of the installed music players, each with its icon.
        void MusicAppPicker(SetCard c)
        {
            string chosen = SetCfg.Get(MediaFeed.MusicAppKey);
            // The scan of the Start menu takes a second or more: the page opens at once and fills the list when it is done.
            List<MusicApps.App> apps = MusicApps.Cached(chosen);
            if (apps == null)
            {
                apps = new List<MusicApps.App>();
                MusicApps.Warm(chosen, () => OnUi(() => { if (current == "island-nowplaying") BuildPage(current); }));
            }
            var names = new[] { Lang.T("Last played") }.Concat(apps.Select(a => a.Name)).ToArray();
            int at = apps.FindIndex(a => a.Value == chosen) + 1;
            Program.Log("MUSIC apps: " + string.Join(", ", names));
            SetRow row = PickerRow(c, Lang.T("Default music app"), names, at, i => { SetCfg.Set(MediaFeed.MusicAppKey, i == 0 ? null : apps[i - 1].Value, true); return true; }, Lang.T("Couldn't save"));
            var picker = (SetPicker)row.Widget;
            var icons = picker.Icons = new Image[names.Length];
            var load = new System.Threading.Thread(() =>
            {
                for (int i = 0; i < apps.Count; i++)
                    try { icons[i + 1] = ShellIcons.Load(apps[i].Icon, 36); }
                    catch (Exception ex) { Program.Log(ex); }
                OnUi(() => { if (!picker.IsDisposed) picker.Invalidate(); });
            }) { IsBackground = true };
            load.SetApartmentState(System.Threading.ApartmentState.STA); // the shell's icon factory needs it
            load.Start();
        }

        void IslandAlertsPage()
        {
            Head(Lang.T("Notifications"));
            SetCard c = NewCard();
            HubToggle(c, Lang.T("App notifications"), "island-notifs", true);
            HubToggle(c, Lang.T("Group notifications by app"), "island-notifs-group", true);
            HubToggle(c, Lang.T("Show sender photos"), "island-sender-photos", true);
            HubToggle(c, Lang.T("Initials avatar fallback"), "island-initials-avatar", true);
            HubToggle(c, Lang.T("Quick look on tap (instead of opening the app)"), "island-quicklook", true);
            HubToggle(c, Lang.T("Swipe a notification right to snooze its app for 1 hour"), "island-snooze", true);
            Info(c, Lang.T("Quick reply"), Lang.T("Unavailable"));
            Link(c, Lang.T("Windows notification settings"), null, () => SetUi.OpenTarget("ms-settings:notifications"));
            Link(c, Lang.T("Focus settings"), null, () => SetUi.OpenTarget("ms-settings:quiethours"));
            Note(Lang.T("Follows your Windows notification and Focus settings."));
            c = NewCard();
            var styles = new[] { "island", "banner", "both" };
            Choice(c, Lang.T("Show app notifications in"), "notif-style", new[] { Lang.T("Island"), Lang.T("Top-right banner"), Lang.T("Both") }, styles, Array.IndexOf(styles, ToastMirror.Style));
            Note(Lang.T("To avoid two banners, turn off an app's banners in Windows notification settings."));

            Head(Lang.T("Live activities"));
            c = NewCard();
            HubToggle(c, Lang.T("Live activities (timers, downloads, charging)"), "island-activities", true);
            HubToggle(c, Lang.T("File copy progress"), "island-copyprogress", true);
            HubToggle(c, Lang.T("Download tracker"), "island-downloads", true);
            HubToggle(c, Lang.T("Meeting controls"), "island-meeting", true);
            HubToggle(c, Lang.T("Screen recording controls"), "island-capture", true);
            Note(Lang.T("Meeting mute switches the Windows microphone."));

            FocusModeSettings();
        }

        void IslandPopupsPage()
        {
            Head(Lang.T("Pop-ups"));
            SetCard c = NewCard();
            HubToggle(c, Lang.T("Volume pop-up"), "island-volume", true);
            HubToggle(c, Lang.T("Brightness pop-up"), "island-brightness", true);
            HubToggle(c, Lang.T("Caps Lock and Num Lock alerts"), "island-locks", true);
            HubToggle(c, Lang.T("Do Not Disturb pop-up"), "island-dndpop", true);
            HubToggle(c, Lang.T("Charging pop-up and activity (plug in or unplug)"), "island-power", true);
            HubToggle(c, Lang.T("Low battery pop-up (this PC)"), "island-lowbattery", true);
            HubToggle(c, Lang.T("Copied pop-up (clipboard)"), "island-copypop", true);
            HubToggle(c, Lang.T("Sounds"), "island-sounds", false);
            HubToggle(c, Lang.T("Timer and reminder sounds"), "island-mac-sounds", true);

            DevicePopSettings(); // includes More pop-ups
        }

        void IslandGesturesPage()
        {
            Head(Lang.T("Gestures"));
            SetCard c = NewCard();
            IslandGestureSettings(c);
            HubToggle(c, Lang.T("Pinch to close, spread to open (touchpad)"), "island-pinch", true);

            Head(Lang.T("Edit mode"));
            c = NewCard();
            HubToggle(c, Lang.T("Drag a card out of the island to pin it"), "island-pinout", true);
            Link(c, Lang.T("Card order and hidden cards"), null, () => GoTo("island-widgets", true));

            Head(Lang.T("Keyboard shortcuts"));
            c = NewCard();
            HotkeyRow(c, Lang.T("Quick note"), "hotkey-island-note", IslandForm.DefaultNoteKey);
            HotkeyRow(c, Lang.T("Calculator"), "hotkey-island-calc", IslandForm.DefaultCalcKey);
        }

        void IslandAdvancedPage()
        {
            Head(Lang.T("Privacy"));
            SetCard c = NewCard();
            HubToggle(c, Lang.T("Mic and camera in-use dots"), "island-privacy", true);
            HubToggle(c, Lang.T("Show which app uses mic, camera or screen"), "island-privacy-apps", true);
        }
    }
}
