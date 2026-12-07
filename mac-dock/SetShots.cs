// Settings page "Screenshots & Recording": where screenshots and screen recordings are saved.

using System;
using System.Windows.Forms;

namespace MacDock
{
    sealed partial class SettingsForm
    {
        void CapturePage()
        {
            Head(Lang.T("Screenshots"));
            SetCard c = NewCard();
            FolderRows(c, "screenshots", ShotFolder.Current, ShotFolder.Default, ShotFolder.Choose, ShotFolder.Reset, ShotFolder.Open);
            Note(Lang.T("Used by every MacDock screenshot tool."));

            Head(Lang.T("Screen recording"));
            SubPageCard("capture-recording");

            Head(Lang.T("Keyboard shortcuts"));
            c = NewCard();
            foreach (string[] s in CaptureKeys.Slots) HotkeyRow(c, s[1], s[0], Lang.T("None"), true);
            Note(Lang.T("Click, then press keys. Esc cancels; the x or a right-click clears."));

            CaptureAfterRows();
        }

        void RecordingPage()
        {
            Head(Lang.T("Sound"));
            SetCard c = NewCard();
            Toggle(c, Lang.T("Record system audio"), RecCfg.System, v => RecCfg.System = v);
            Toggle(c, Lang.T("Record microphone"), RecCfg.Mic, v => RecCfg.Mic = v);
            var mics = RecMixer.Microphones();
            int at = mics.FindIndex(m => m.Key == RecCfg.MicId);
            Link(c, Lang.T("Microphone"), at < 0 ? Lang.T("System default") : mics[at].Value, () =>
            {
                RecCfg.MicId = at + 1 < mics.Count ? mics[at + 1].Key : null;
                BuildPage(current);
            });
            Head(Lang.T("Video"));
            c = NewCard();
            Toggle(c, Lang.T("Show mouse pointer"), RecCfg.Cursor, v => RecCfg.Cursor = v);
            Toggle(c, Lang.T("Show mouse clicks"), RecCfg.Clicks, v => RecCfg.Clicks = v);
            CycleRow(c, Lang.T("Countdown before recording"), "rec-timer", new[] { 0, 5, 10 }, 0, Lang.T(" s"));
            string[] q = { Lang.T("Low"), Lang.T("Medium"), Lang.T("High") };
            Link(c, Lang.T("Video quality"), q[RecCfg.Quality], () => { RecCfg.Quality = (RecCfg.Quality + 1) % 3; BuildPage(current); });
            CycleRow(c, Lang.T("Frame rate (up to)"), "rec-fps", new[] { 60, 30 }, 60, " fps");
            Toggle(c, Lang.T("Remember last selection"), RecCfg.Remember, v => RecCfg.Remember = v);
            Toggle(c, Lang.T("Esc cancels recording"), RecCfg.Esc, v => RecCfg.Esc = v);
            Link(c, Lang.T("Open recording toolbar"), null, ScreenCapture.ToggleRecord);
            Note(Lang.T("Esc discards the video; other apps don't get Esc while recording. Window recordings don't show click rings."));
            Head(Lang.T("Save recordings"));
            c = NewCard();
            FolderRows(c, "recordings", RecordFolder.Current, RecordFolder.Default, RecordFolder.Choose, RecordFolder.Reset, RecordFolder.Open);
            Note(Lang.T("Falls back to %LOCALAPPDATA%\\MacDock\\Recordings."));
        }

        void CaptureAfterRows()
        {
            Head(Lang.T("After capture"));
            SetCard c = NewCard();
            string after = CaptureAfter.Choice;
            Link(c, Lang.T("Show thumbnail in"), after == "island" ? Lang.T("Dynamic Island") : after == "both" ? Lang.T("Both") : Lang.T("Floating thumbnail"), () =>
            {
                CaptureAfter.Choice = after == "island" ? "floating" : after == "floating" ? "both" : "island";
                BuildPage(current);
            });
            Toggle(c, Lang.T("Open captures in Quick Look"), CaptureOpen.On, v => CaptureOpen.On = v);
            Toggle(c, Lang.T("Also from Dock stacks and search"), CaptureOpen.Everywhere, v => CaptureOpen.Everywhere = v);
            Toggle(c, Lang.T("Show thumbnail after recording"), RecCfg.Thumb, v => RecCfg.Thumb = v);
            Toggle(c, Lang.T("Copy recording to clipboard"), RecCfg.Clipboard, v => RecCfg.Clipboard = v);
            Note(Lang.T("Windows file associations are not changed."));

            Head(Lang.T("Auto delete"));
            c = NewCard();
            Link(c, Lang.T("Delete old screenshots and recordings"), CaptureCleanup.Label, () => { CaptureCleanup.Cycle(); BuildPage(current); });
            Note(Lang.T("Older MacDock captures go to the Recycle Bin."));
        }

        void FolderRows(SetCard c, string what, string folder, string standard, Func<string, string> choose, Action reset, Action open)
        {
            Info(c, Lang.T("Save to"), folder);
            Link(c, string.Format(Lang.T("Choose {0} folder..."), Lang.T(what)), null, () =>
            {
                using (var d = new MacFolderDialog { Description = string.Format(Lang.T("Choose where MacDock saves {0} (any drive)"), Lang.T(what)), ShowNewFolderButton = true })
                {
                    if (System.IO.Directory.Exists(folder)) d.SelectedPath = folder;
                    if (d.ShowDialog(this) != DialogResult.OK) return;
                    string why = choose(d.SelectedPath);
                    if (why != null) MacBox.Show(this, string.Format(Lang.T("MacDock can't save {0} there:\n\n{1}\n\nThe previous folder is unchanged."), Lang.T(what), why), "MacDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else BeginInvoke((Action)(() => BuildPage(current)));
                }
            });
            Link(c, string.Format(Lang.T("Open {0} folder"), Lang.T(what)), null, open);
            Link(c, string.Format(Lang.T("Reset {0} folder to default"), Lang.T(what)), standard, () => { reset(); BeginInvoke((Action)(() => BuildPage(current))); });
        }

        // Pointer left on the pages that used to hold the folder setting.
        void CaptureLink()
        {
            Head(Lang.T("Screenshots"));
            SetCard c = NewCard();
            Link(c, Lang.T("Screenshot and recording folders"), null, () => BeginInvoke((Action)(() => GoTo("capture", true))));
        }
    }
}
