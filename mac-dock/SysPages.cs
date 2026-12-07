// The Windows settings inside MacDock Settings (sidebar section "System"). Rows change the real Windows setting where
// Windows allows it without administrator rights; the rest are "... in Windows Settings" rows. Each page has its own
// switch (dock.txt: syspanel-<page>) that hides these controls.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MacDock
{
    sealed partial class SettingsForm
    {
        const string CdsRoot = @"Software\Microsoft\Windows\CurrentVersion\";
        const string Consent = CdsRoot + @"CapabilityAccessManager\ConsentStore\";
        const string NotifRoot = CdsRoot + @"Notifications\Settings";

        // ----- slow queries run off the UI thread; the page rebuilds when the answer arrives -----

        sealed class Loaded { public object Value; public int At; public bool Busy, Ready; }
        readonly Dictionary<string, Loaded> sysData = new Dictionary<string, Loaded>();

        T Load<T>(string name, Func<T> fetch)
        {
            Loaded d;
            if (!sysData.TryGetValue(name, out d)) sysData[name] = d = new Loaded();
            if (!d.Busy && (!d.Ready || unchecked(Environment.TickCount - d.At) > 8000))
            {
                d.Busy = true;
                string page = current;
                System.Threading.Tasks.Task.Run(() =>
                {
                    object v = null;
                    try { v = fetch(); } catch (Exception ex) { Program.Log(ex); }
                    OnUi(() =>
                    {
                        d.Value = v; d.Ready = true; d.Busy = false; d.At = Environment.TickCount;
                        if (current == page) BuildPage(page);
                    });
                });
            }
            return d.Value is T ? (T)d.Value : default(T);
        }

        // Forgets every cached answer and redraws (after a change).
        void Reload()
        {
            foreach (var d in sysData.Values) d.At = unchecked(Environment.TickCount - 60000);
            if (current.StartsWith("sys-")) BuildPage(current);
        }

        // ----- row helpers -----

        SetCard Group(string title) { Head(title); return NewCard(); }

        void Win(SetCard c, string label, string uri) { Link(c, label, Lang.T("Windows Settings"), () => SetUi.OpenTarget(uri)); }

        // A per-user DWORD switch.
        void RegSwitch(SetCard c, string label, string path, string name, int on, int off, int fallback, string broadcast)
        {
            Toggle(c, label, SysNative.Int(path, name, fallback) == on, v =>
            {
                if (!SysNative.Write(path, name, v ? on : off)) SetStatus(Lang.T("Windows refused the change."));
                if (broadcast != null) SetUi.BroadcastSettingChange(broadcast);
            });
        }

        void Pick(SetCard c, string label, string[] options, int index, Func<int, bool> apply)
        {
            PickerRow(c, label, options, index, apply, string.Format(Lang.T("Windows refused the change to \"{0}\"."), label));
        }

        void Act(SetCard c, string label, string value, Func<bool> work)
        {
            Link(c, label, value, () => System.Threading.Tasks.Task.Run(() =>
            {
                bool ok = false;
                try { ok = work(); } catch (Exception ex) { Program.Log(ex); }
                OnUi(() => { SetStatus(ok ? "" : string.Format(Lang.T("Couldn't do \"{0}\"."), label)); Reload(); });
            }));
        }

        void Level(SetCard c, string label, int value, int lo, int hi, Action<int> set)
        {
            int cur = Math.Max(lo, Math.Min(hi, value));
            SliderRow(c, label, (cur - lo) / (double)(hi - lo), value >= 0, f =>
            {
                int v = lo + (int)Math.Round(f * (hi - lo));
                if (v != cur) { cur = v; set(v); }
            });
        }

        // ----- entry -----

        void SysPanel(string key)
        {
            string cfg = "syspanel-" + key.Substring(4);
            bool on = SetCfg.GetBool(cfg, true);
            if (on)
            {
                switch (key)
                {
                    case "sys-network": NetworkPanel(); break;
                    case "sys-display": DisplayPanel(); break;
                    case "sys-power": PowerPanel(); break;
                    case "sys-personal": PersonalPanel(); break;
                    case "sys-notif": FocusPanel(); break;
                    case "sys-input": InputPanel(); break;
                    case "sys-system": SystemPanel(); break;
                    case "sys-apps": AppsPanel(); break;
                    case "sys-time": TimePanel(); break;
                    case "sys-update": UpdatePanel(); break;
                    case "sys-accounts": AccountsPanel(); break;
                    case "sys-privacy": PrivacyPanel(); break;
                    case "sys-access": AccessPanel(); break;
                    case "sys-devices": DevicesPanel(); break;
                }
            }
            SetCard c = Group("MacDock");
            Toggle(c, Lang.T("Show these controls"), on, v => { SetCfg.SetBool(cfg, v); BeginInvoke((Action)(() => BuildPage(key))); });
            if (statusNote == null || statusNote.IsDisposed) statusNote = Note("");
        }

        // ----- sub-pages -----

        void SysSubPage(string key)
        {
            statusNote = null;
            switch (key)
            {
                case "sys-display-sound": SoundPanel(); break;
                case "sys-network-wifi": WifiPanel(); break;
                case "sys-network-bluetooth": BluetoothPanel(); break;
                case "sys-network-advanced": ConnectionPanel(); break;
                case "sys-notif-apps": NotifAppsPanel(); break;
                case "sys-privacy-permissions": PermissionsPanel(); break;
                case "sys-apps-startup": StartupPanel(); break;
                case "sys-apps-installed": InstalledPanel(); break;
            }
            if (statusNote == null || statusNote.IsDisposed) statusNote = Note("");
        }

        void More(params string[] keys) { Head(Lang.T("More settings")); SubPageCard(keys); }

        // ----- network -----

        void NetworkPanel() { More("sys-network-wifi", "sys-network-bluetooth", "sys-network-advanced"); }

        void WifiPanel()
        {
            SetCard c = Group(Lang.T("Wi-Fi networks"));
            var nets = Load("wifi", () => Wifi.Scan(false));
            if (nets == null) Info(c, Lang.T("Searching..."), null);
            else
            {
                foreach (WifiNetwork n in nets.Take(10))
                {
                    WifiNetwork net = n;
                    Link(c, Typography.Safe(net.Name), net.Connected ? Lang.T("Connected") : net.Security + "  " + net.Signal + "%", () =>
                    {
                        if (!net.Connected && net.Enterprise && net.Profile == null) { SetUi.OpenTarget("ms-settings:network-wifi"); return; }
                        if (!net.Connected && net.Secured && net.Profile == null) { WifiPasswordForm.Ask(net, null); return; }
                        System.Threading.Tasks.Task.Run(() =>
                        {
                            string error = net.Connected ? Wifi.Disconnect(net) : Wifi.Connect(net, null);
                            OnUi(() => { SetStatus(error ?? ""); Reload(); });
                        });
                    });
                }
                if (nets.Count == 0) Info(c, Wifi.LocationBlocked ? Lang.T("Location access is off") : Lang.T("No networks found"), null);
            }
            Act(c, Lang.T("Scan again"), null, () => { Wifi.Scan(true); return true; });

            var saved = Load("wifi-saved", SysNative.SavedWifi);
            if (saved != null && saved.Count > 0)
            {
                c = Group(Lang.T("Saved networks"));
                foreach (var s in saved)
                {
                    var p = s;
                    Link(c, Typography.Safe(p.Value), Lang.T("Forget"), Confirm(string.Format(Lang.T("Forget the network \"{0}\"?"), p.Value), () => { SysNative.ForgetWifi(p.Key, p.Value); Reload(); }));
                }
            }

        }

        void BluetoothPanel()
        {
            SetCard c = Group(Lang.T("Bluetooth devices"));
            var bt = Load("bt", BtClassic.Paired);
            if (bt == null) Info(c, Lang.T("Searching..."), null);
            else foreach (BtDevice d in bt)
            {
                BtDevice dev = d;
                Act(c, Typography.Safe(dev.Name), dev.Connected ? Lang.T("Disconnect") : Lang.T("Connect"), () => BtClassic.SetConnected(dev.Address, !dev.Connected));
            }
            var found = BtScan.Devices();
            foreach (string[] f in found)
            {
                string id = f[0];
                Act(c, Typography.Safe(f[1]), f[2], () => BtScan.Pair(id));
            }
            Link(c, Lang.T("Search for new devices"), null, () =>
            {
                int scan = BtScan.Start();
                var timer = new Timer { Interval = 2000 };
                int ticks = 0, seen = -1;
                timer.Tick += (s, e) =>
                {
                    if (++ticks > 15 || current != "sys-network-bluetooth" || IsDisposed) { timer.Dispose(); BtScan.Stop(scan); return; }
                    if (seen != BtScan.Version) { seen = BtScan.Version; BuildPage(current); }
                };
                timer.Start();
                SetStatus(Lang.T("Searching for 30 seconds..."));
            });
            Win(c, Lang.T("Battery levels and pairing codes"), "ms-settings:bluetooth");

        }

        void ConnectionPanel()
        {
            SetCard c = Group(Lang.T("Hotspot and VPN"));
            ToggleAsync(c, Lang.T("Mobile hotspot"), Load<object>("hotspot", () => SysNative.Hotspot()) as bool?, SysNative.SetHotspot, Lang.T("Windows couldn't change the hotspot."), Reload);
            Win(c, Lang.T("Hotspot name and password"), "ms-settings:network-mobilehotspot");
            foreach (string v in SysNative.VpnNames())
            {
                string name = v;
                bool up = SysNative.VpnUp(name);
                Act(c, Typography.Safe(name), up ? Lang.T("Disconnect") : Lang.T("Connect"), () => SysNative.Run("rasdial.exe", "\"" + name + "\"" + (up ? " /disconnect" : "")));
            }
            Win(c, Lang.T("Add or edit a VPN"), "ms-settings:network-vpn");

            c = Group(Lang.T("Connections"));
            foreach (var n in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (n.OperationalStatus != OperationalStatus.Up || n.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                var ip = n.GetIPProperties();
                var v4 = ip.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                if (v4 == null) continue;
                Info(c, Typography.Safe(n.Name), v4.Address.ToString());
                Info(c, "   DNS", string.Join(", ", ip.DnsAddresses.Where(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).Select(a => a.ToString()).ToArray()));
                var st = n.GetIPv4Statistics();
                Info(c, Lang.T("   Data since start"), "↓ " + Bytes(st.BytesReceived) + "   ↑ " + Bytes(st.BytesSent));
            }
            Win(c, Lang.T("Change IP or DNS (needs administrator)"), "ms-settings:network-status");
            Win(c, Lang.T("Metered connection"), "ms-settings:network-status");
            Win(c, Lang.T("Data usage by app"), "ms-settings:datausage");

            c = Group(Lang.T("Proxy"));
            const string inet = CdsRoot + "Internet Settings";
            Toggle(c, Lang.T("Use a proxy server"), SysNative.Int(inet, "ProxyEnable", 0) == 1, v => { SysNative.Write(inet, "ProxyEnable", v ? 1 : 0); SysNative.ProxyChanged(); });
            Field(c, Lang.T("Address:port"), SysNative.Reg(inet, "ProxyServer") as string, null, false, v => { SysNative.Write(inet, "ProxyServer", v); SysNative.ProxyChanged(); });
        }

        static string Bytes(long bytes)
        {
            return bytes >= 1L << 30 ? (bytes / (double)(1L << 30)).ToString("0.0") + " GB" : (bytes >> 20) + " MB";
        }

        // ----- display and sound -----

        void DisplayPanel()
        {
            SetCard c = Group(Lang.T("Screen"));
            if (NightLight.IsOn().HasValue)
            {
                if (NightLight.NeedsRead) Load<object>("night", () => { NightLight.ReadActual(); return true; });
                Level(c, Lang.T("Night light strength"), NightLight.Strength(), 0, 100, NightLight.SetStrengthLatest);
            }
            Win(c, Lang.T("Night light schedule"), "ms-settings:nightlight");
            object hdr = Load<object>("hdr", () => SysNative.Hdr());
            if (hdr != null) ToggleAsync(c, "HDR", (bool)hdr, SysNative.SetHdr, Lang.T("Windows couldn't change HDR."), Reload);
            else Win(c, Lang.T("HDR (not reported by this display)"), "ms-settings:display-hdr");
            const string gpu = @"Software\Microsoft\DirectX\UserGpuPreferences";
            string dx = SysNative.Reg(gpu, "DirectXUserGlobalSettings") as string ?? "";
            Toggle(c, Lang.T("Auto HDR for games"), dx.Contains("AutoHDREnable=1"), v =>
            {
                var parts = dx.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Where(p => !p.StartsWith("AutoHDREnable=")).ToList();
                parts.Add("AutoHDREnable=" + (v ? "1" : "0"));
                dx = string.Join(";", parts.ToArray()) + ";";
                SysNative.Write(gpu, "DirectXUserGlobalSettings", dx);
            });

            var now = SysNative.CurrentMode();
            var modes = SysNative.Modes();
            var sizes = modes.Select(m => m.dmPelsWidth + " × " + m.dmPelsHeight).Distinct().Reverse().ToArray();
            Pick(c, Lang.T("Resolution (main display)"), sizes, Array.IndexOf(sizes, now.dmPelsWidth + " × " + now.dmPelsHeight), i =>
            {
                var best = modes.Where(m => m.dmPelsWidth + " × " + m.dmPelsHeight == sizes[i]).OrderByDescending(m => m.dmDisplayFrequency).First();
                best.dmDisplayOrientation = now.dmDisplayOrientation;
                return TryMode(best);
            });
            var rates = modes.Where(m => m.dmPelsWidth == now.dmPelsWidth && m.dmPelsHeight == now.dmPelsHeight).Select(m => m.dmDisplayFrequency).Distinct().OrderBy(r => r).ToList();
            Pick(c, Lang.T("Refresh rate"), rates.Select(r => r + " Hz").ToArray(), rates.IndexOf(now.dmDisplayFrequency), i =>
            {
                var m = SysNative.CurrentMode(); m.dmDisplayFrequency = rates[i]; return TryMode(m);
            });
            Pick(c, Lang.T("Orientation"), new[] { Lang.T("Landscape"), Lang.T("Portrait"), Lang.T("Landscape (flipped)"), Lang.T("Portrait (flipped)") }, now.dmDisplayOrientation, i =>
            {
                var m = SysNative.CurrentMode();
                if (((m.dmDisplayOrientation ^ i) & 1) != 0) { int w = m.dmPelsWidth; m.dmPelsWidth = m.dmPelsHeight; m.dmPelsHeight = w; }
                m.dmDisplayOrientation = i;
                return TryMode(m);
            });
            Win(c, Lang.T("Scale"), "ms-settings:display");
            Link(c, Lang.T("Color profile"), Lang.T("Color Management"), () => SetUi.OpenTarget("colorcpl.exe"));
            Pick(c, Lang.T("Adaptive brightness (plugged in and battery)"), new[] { Lang.T("Off"), Lang.T("On") }, SetSys.Index(true, SetSys.SubVideo, "fbd9aa66-9553-4097-ba44-ed6e9d65eab8"), i => SetPower("SUB_VIDEO", "ADAPTBRIGHT", i));
            TimeoutRow(c, Lang.T("Turn display off - plugged in"), SetSys.ScreenOffMinutes(true), m => SetSys.SetScreenOff(true, m));

            c = Group(Lang.T("Multiple displays"));
            Act(c, Lang.T("PC screen only"), null, () => SysNative.Topology(1));
            Act(c, Lang.T("Duplicate"), null, () => SysNative.Topology(2));
            Act(c, Lang.T("Extend"), null, () => SysNative.Topology(4));
            Act(c, Lang.T("Second screen only"), null, () => SysNative.Topology(8));

            More("sys-display-sound");
        }

        void SoundPanel()
        {
            SetCard c = Group(Lang.T("Sound devices"));
            string outId = null, inId = null;
            var outs = Audio.Outputs(out outId);
            if (outs.Count > 0) Pick(c, Lang.T("Output"), outs.Select(o => Typography.Safe(o.Value)).ToArray(), outs.FindIndex(o => o.Key == outId), i => { Audio.SetDefault(outs[i].Key); return true; });
            var ins = SysNative.Inputs(out inId);
            if (ins.Count > 0) Pick(c, Lang.T("Input"), ins.Select(o => Typography.Safe(o.Value)).ToArray(), ins.FindIndex(o => o.Key == inId), i => { Audio.SetDefault(ins[i].Key); return true; });
            float mic = SysNative.MicLevel;
            Level(c, Lang.T("Input volume"), mic < 0 ? -1 : (int)Math.Round(mic * 100), 0, 100, v => SysNative.SetMicLevel(v / 100f));

            var apps = AppVolume.List();
            if (apps.Count > 0)
            {
                c = Group(Lang.T("App volume"));
                foreach (AppSession s in apps)
                {
                    AppSession app = s;
                    Level(c, Typography.Safe(app.Name), (int)Math.Round(app.Level * 100), 0, 100, v => app.Set(v / 100f));
                }
            }

            c = Group(Lang.T("Sound options"));
            const string audio = @"Software\Microsoft\Multimedia\Audio";
            RegSwitch(c, Lang.T("Mono audio"), audio, "AccessibilityMonoMixState", 1, 0, 0, "Audio");
            Win(c, Lang.T("Spatial sound, effects and enhancements"), "ms-settings:sound-defaultoutputproperties");
            Link(c, Lang.T("Alert and startup sounds"), Lang.T("Sound panel"), () => SysNative.Run("control.exe", "mmsys.cpl,,2", 0));
        }

        // Applies a display mode and puts the old one back after 15 s unless it is confirmed.
        bool TryMode(SysNative.DEVMODE mode)
        {
            var before = SysNative.CurrentMode();
            if (!SysNative.Apply(mode)) return false;
            OnUi(() =>
            {
                bool done = false;
                var timer = new Timer { Interval = 15000 };
                timer.Tick += (s, e) => { timer.Stop(); if (!done) { done = true; SysNative.Apply(before); } };
                timer.Start();
                bool keep = MacBox.Show(Lang.T("Keep this display setting? It reverts in 15 seconds."), "MacDock", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
                timer.Dispose();
                if (!done && !keep) SysNative.Apply(before);
                done = true;
                Reload();
            });
            return true;
        }

        static bool SetPower(string sub, string setting, int value)
        {
            return SetSys.Powercfg("/setacvalueindex SCHEME_CURRENT " + sub + " " + setting + " " + value)
                && SetSys.Powercfg("/setdcvalueindex SCHEME_CURRENT " + sub + " " + setting + " " + value)
                && SetSys.Powercfg("/setactive SCHEME_CURRENT");
        }

        // ----- power -----

        void PowerPanel()
        {
            SetCard c = Group(Lang.T("Buttons and lid (plugged in and battery)"));
            string[] what = { Lang.T("Do nothing"), Lang.T("Sleep"), Lang.T("Hibernate"), Lang.T("Shut down") };
            Pick(c, Lang.T("When I close the lid"), what, SetSys.Index(true, SetSys.SubButtons, "5ca83367-6e45-459f-a27b-476b1d01c936"), i => SetPower("SUB_BUTTONS", "LIDACTION", i));
            Pick(c, Lang.T("When I press the power button"), what, SetSys.Index(true, SetSys.SubButtons, "7648efa3-dd9c-4e3e-b566-50f929386280"), i => SetPower("SUB_BUTTONS", "PBUTTONACTION", i));
            Link(c, Lang.T("Hibernate"), null, () => { if (!Application.SetSuspendState(PowerState.Hibernate, false, false)) SetStatus(Lang.T("Hibernate is turned off on this PC.")); });
        }

        // ----- personalization -----

        void PersonalPanel()
        {
            SetCard c = Group(Lang.T("Taskbar and desktop"));
            Toggle(c, Lang.T("Automatically hide the taskbar"), SysNative.TaskbarAutoHide, v => SysNative.TaskbarAutoHide = v);
            Pick(c, Lang.T("Taskbar alignment"), new[] { Lang.T("Left"), Lang.T("Center") }, SysNative.Int(Advanced, "TaskbarAl", 1), i => { bool ok = SysNative.Write(Advanced, "TaskbarAl", i); SetUi.BroadcastSettingChange("TraySettings"); return ok; });
            RegSwitch(c, Lang.T("Hide desktop icons (after Explorer restarts)"), Advanced, "HideIcons", 1, 0, 0, "ShellState");
            RegSwitch(c, Lang.T("Show file name extensions"), Advanced, "HideFileExt", 0, 1, 1, "ShellState");
            RegSwitch(c, Lang.T("Show hidden files"), Advanced, "Hidden", 1, 2, 2, "ShellState");

            c = Group(Lang.T("Look"));
            Win(c, Lang.T("Accent color"), "ms-settings:colors");
            Win(c, Lang.T("Themes"), "ms-settings:themes");
            Win(c, Lang.T("Lock screen"), "ms-settings:lockscreen");
            Win(c, Lang.T("Start menu folders"), "ms-settings:personalization-start-places");
            Win(c, Lang.T("Fonts"), "ms-settings:fonts");
            Win(c, Lang.T("Text size"), "ms-settings:easeofaccess-display");
            Win(c, Lang.T("Mouse pointer size and color"), "ms-settings:easeofaccess-mousepointer");
        }

        // ----- focus and notifications -----

        void FocusPanel()
        {
            SetCard c = Group(Lang.T("Focus"));
            Toggle(c, Lang.T("Do Not Disturb"), DoNotDisturb.IsOn(), DoNotDisturb.Set);
            Win(c, Lang.T("Focus sessions and automatic rules"), "ms-settings:quiethours");

            c = Group(Lang.T("Notifications"));
            RegSwitch(c, Lang.T("Notifications"), CdsRoot + "PushNotifications", "ToastEnabled", 1, 0, 1, null);
            RegSwitch(c, Lang.T("Notification sounds"), NotifRoot, "NOC_GLOBAL_SETTING_ALLOW_NOTIFICATION_SOUND", 1, 0, 1, null);
            RegSwitch(c, Lang.T("Show on the lock screen"), NotifRoot, "NOC_GLOBAL_SETTING_ALLOW_TOASTS_ABOVE_LOCK", 1, 0, 1, null);

            More("sys-notif-apps");
        }

        void NotifAppsPanel()
        {
            SetCard c = Group(Lang.T("Apps"));
            using (var k = Registry.CurrentUser.OpenSubKey(NotifRoot))
                if (k != null)
                    foreach (string id in k.GetSubKeyNames().OrderBy(AppName))
                        RegSwitch(c, AppName(id), NotifRoot + "\\" + id, "Enabled", 1, 0, 1, null);
        }

        // "Microsoft.WindowsStore_8wekyb3d8bbwe!App" -> "WindowsStore"; a desktop path -> its file name.
        static string AppName(string id)
        {
            string s = id;
            if (s.Contains("#")) s = Path.GetFileNameWithoutExtension(s.Substring(s.LastIndexOf('#') + 1));
            else
            {
                int cut = s.IndexOfAny(new[] { '_', '!' });
                if (cut > 0) s = s.Substring(0, cut);
                if (s.Contains(".") && !s.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) s = s.Substring(s.LastIndexOf('.') + 1);
            }
            return Typography.Safe(s);
        }

        // ----- input -----

        void InputPanel()
        {
            SetCard c = Group(Lang.T("Keyboard"));
            foreach (InputLanguage l in InputLanguage.InstalledInputLanguages)
                Info(c, Typography.Safe(l.Culture.EnglishName), Typography.Safe(l.LayoutName));
            Win(c, Lang.T("Add or change layouts and languages"), "ms-settings:regionlanguage");
            Level(c, Lang.T("Key repeat rate"), SysNative.SpiGet(0x0A), 0, 31, v => SysNative.SpiParam(0x0B, v));
            Pick(c, Lang.T("Delay until repeat"), new[] { Lang.T("Short"), Lang.T("Medium"), Lang.T("Long"), Lang.T("Longest") }, SysNative.SpiGet(0x16), i => SysNative.SpiParam(0x17, i));
            Link(c, Lang.T("On-screen keyboard"), null, () => SetUi.OpenTarget("osk.exe"));
            Link(c, Lang.T("Emoji panel"), "Win + .", () => SysNative.WinChord(false, 0xBE));
            Link(c, Lang.T("Voice typing"), "Win + H", () => SysNative.WinChord(false, 0x48));

            c = Group(Lang.T("Mouse"));
            Level(c, Lang.T("Pointer speed"), SysNative.SpiGet(0x70), 1, 20, v => SysNative.SpiValue(0x71, v));
            Pick(c, Lang.T("Primary button"), new[] { Lang.T("Left"), Lang.T("Right") }, SysNative.GetSystemMetrics(23) != 0 ? 1 : 0, i => { SysNative.SwapMouseButton(i == 1); SysNative.Write(@"Control Panel\Mouse", "SwapMouseButtons", i.ToString()); return true; });
            Toggle(c, Lang.T("Enhance pointer precision"), SysNative.Precision(), v => SysNative.SetPrecision(v));
            Level(c, Lang.T("Lines to scroll"), SysNative.SpiGet(0x68), 1, 20, v => SysNative.SpiParam(0x69, v));
            Toggle(c, Lang.T("Pointer trails"), SysNative.SpiGet(0x5E) > 1, v => SysNative.SpiParam(0x5D, v ? 7 : 0));

            const string pad = CdsRoot + "PrecisionTouchPad";
            c = Group(Lang.T("Touchpad (applies after sign-out)"));
            RegSwitch(c, Lang.T("Touchpad"), pad + @"\Status", "Enabled", 1, 0, 1, null);
            Level(c, Lang.T("Touchpad speed"), SysNative.Int(pad, "CursorSpeed", 10), 1, 20, v => SysNative.Write(pad, "CursorSpeed", v));
            RegSwitch(c, Lang.T("Tap to click"), pad, "TapsEnabled", 1, 0, 1, null);
            RegSwitch(c, Lang.T("Two-finger scroll"), pad, "PanEnabled", 1, 0, 1, null);
            RegSwitch(c, Lang.T("Natural scrolling"), pad, "ScrollDirection", 0, -1, 0, null);
            RegSwitch(c, Lang.T("Pinch to zoom"), pad, "ZoomEnabled", 1, 0, 1, null);
            Win(c, Lang.T("Touchpad gestures"), "ms-settings:devices-touchpad");
            Link(c, Lang.T("MacDock gestures"), null, () => GoTo("touchpad", true));

            c = Group(Lang.T("Pen and touch"));
            Win(c, Lang.T("Pen and Windows Ink"), "ms-settings:pen");
            Win(c, Lang.T("Touch"), "ms-settings:devices-touch");
        }

        // ----- system -----

        void SystemPanel()
        {
            SetCard c = Group(Lang.T("Storage"));
            var drives = Load("drives", () => DriveInfo.GetDrives().Where(d => d.IsReady).Select(d => new[] { d.Name, string.Format(Lang.T("{0} free of {1}"), Bytes(d.AvailableFreeSpace), Bytes(d.TotalSize)) }).ToList());
            if (drives != null) foreach (string[] d in drives) Info(c, d[0], d[1]);
            RegSwitch(c, Lang.T("Storage Sense"), CdsRoot + @"StorageSense\Parameters\StoragePolicy", "01", 1, 0, 0, null);
            Link(c, Lang.T("Clean temporary files"), "PC Manager", () => PCManagerApp.OpenWindow());
            Link(c, Lang.T("Empty Recycle Bin..."), null, Confirm(Lang.T("Permanently delete everything in the Recycle Bin?"), () => System.Threading.Tasks.Task.Run((Action)SysNative.EmptyBin)));

            c = Group(Lang.T("Clipboard and sharing"));
            RegSwitch(c, Lang.T("Clipboard history"), @"Software\Microsoft\Clipboard", "EnableClipboardHistory", 1, 0, 0, null);
            Win(c, Lang.T("Nearby sharing"), "ms-settings:crossdevice");
            Win(c, Lang.T("Remote Desktop (needs administrator)"), "ms-settings:remotedesktop");

            c = Group(Lang.T("Gaming"));
            const string bar = @"Software\Microsoft\GameBar";
            RegSwitch(c, Lang.T("Game Mode"), bar, "AutoGameModeEnabled", 1, 0, 1, null);
            RegSwitch(c, Lang.T("Open Game Bar with the controller button"), bar, "UseNexusForGameBarEnabled", 1, 0, 1, null);
            Win(c, "Game Bar", "ms-settings:gaming-gamebar");

            c = Group(Lang.T("Windows and multitasking"));
            Toggle(c, Lang.T("Snap windows"), SysNative.SpiGet(0x82) != 0, v => SysNative.SpiParam(0x83, v ? 1 : 0));
            RegSwitch(c, Lang.T("Snap layouts on the maximize button"), Advanced, "EnableSnapAssistFlyout", 1, 0, 1, "TraySettings");
            RegSwitch(c, Lang.T("Suggest what to snap next"), Advanced, "SnapAssist", 1, 0, 1, null);
            Pick(c, Lang.T("Alt + Tab shows"), new[] { Lang.T("Windows and all tabs"), Lang.T("Windows and 5 tabs"), Lang.T("Windows and 3 tabs"), Lang.T("Windows only") }, SysNative.Int(Advanced, "MultiTaskingAltTabFilter", 2),
                i => SysNative.Write(Advanced, "MultiTaskingAltTabFilter", i));
            Link(c, Lang.T("Virtual desktops"), "Win + Tab", () => SysNative.WinChord(false, 0x09));

            c = Group(Lang.T("This PC"));
            Info(c, Lang.T("Name"), Environment.MachineName);
            Info(c, Lang.T("Windows build"), Environment.OSVersion.Version.ToString());
            Info(c, Lang.T("Processor"), Typography.Safe((SysNative.Reg(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString", Registry.LocalMachine) as string ?? "").Trim()));
            Info(c, Lang.T("Running for"), string.Format(Lang.T("{0} hours"), (int)TimeSpan.FromMilliseconds(unchecked((uint)Environment.TickCount)).TotalHours));
            Win(c, Lang.T("Rename this PC (needs administrator)"), "ms-settings:about");
        }

        // ----- apps -----

        void AppsPanel()
        {
            SetCard c = Group(Lang.T("Defaults and background"));
            Win(c, Lang.T("Default apps"), "ms-settings:defaultapps");
            Win(c, Lang.T("Background activity"), "ms-settings:appsfeatures");

            More("sys-apps-startup", "sys-apps-installed");
        }

        void StartupPanel()
        {
            const string run = CdsRoot + "Run", approved = CdsRoot + @"Explorer\StartupApproved\Run";
            SetCard c = Group(Lang.T("Start with Windows"));
            using (var k = Registry.CurrentUser.OpenSubKey(run))
                if (k != null)
                    foreach (string n in k.GetValueNames())
                    {
                        string name = n;
                        if (name == "MacDock") continue; // MacDock's own switch is under General
                        var state = SysNative.Reg(approved, name) as byte[];
                        Toggle(c, Typography.Safe(name), state == null || (state[0] & 1) == 0, v =>
                        {
                            var data = new byte[12]; data[0] = (byte)(v ? 2 : 3);
                            SysNative.Write(approved, name, data);
                        });
                    }
            Win(c, Lang.T("All startup apps"), "ms-settings:startupapps");

        }

        void InstalledPanel()
        {
            SetCard c = Group(Lang.T("Installed apps (click to uninstall)"));
            var apps = Load("apps", InstalledApps);
            if (apps == null) Info(c, Lang.T("Loading..."), null);
            else foreach (string[] a in apps)
            {
                string name = a[0], command = a[1];
                Link(c, Typography.Safe(name), null, Confirm(string.Format(Lang.T("Uninstall {0}? Its own uninstaller will open."), name), () =>
                {
                    try
                    {
                        string exe, args;
                        Uninstaller.ParseCommand(command, out exe, out args);
                        Process.Start(new ProcessStartInfo(exe, args) { UseShellExecute = true });
                    }
                    catch (Exception ex) { Program.Log(ex); SetStatus(Lang.T("Couldn't start the uninstaller.")); }
                }));
            }
        }

        static List<string[]> InstalledApps()
        {
            var found = new SortedDictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);
            const string key = CdsRoot + "Uninstall";
            foreach (var root in new[] { Registry.CurrentUser.OpenSubKey(key), Registry.LocalMachine.OpenSubKey(key), Registry.LocalMachine.OpenSubKey(@"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall") })
            {
                if (root == null) continue;
                using (root)
                    foreach (string sub in root.GetSubKeyNames())
                        using (var k = root.OpenSubKey(sub))
                        {
                            string name = k.GetValue("DisplayName") as string, cmd = k.GetValue("UninstallString") as string;
                            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(cmd) && !1.Equals(k.GetValue("SystemComponent"))) found[name] = cmd;
                        }
            }
            return found.Select(p => new[] { p.Key, p.Value }).ToList();
        }

        // ----- time, update, accounts -----

        void TimePanel()
        {
            SetCard c = Group(Lang.T("Date and time"));
            Info(c, Lang.T("Now"), DateTime.Now.ToString("f"));
            Info(c, Lang.T("Time zone"), Typography.Safe(TimeZoneInfo.Local.DisplayName));
            Toggle(c, Lang.T("24-hour clock"), (SysNative.Reg(@"Control Panel\International", "sShortTime") as string ?? "").Contains("H"), v => { SysNative.SetClock(v); SetUi.BroadcastSettingChange("intl"); });
            Info(c, Lang.T("Region"), System.Globalization.RegionInfo.CurrentRegion.EnglishName);
            Info(c, Lang.T("Language"), System.Globalization.CultureInfo.CurrentUICulture.EnglishName);
            Win(c, Lang.T("Set date, time or zone"), "ms-settings:dateandtime");
            Win(c, Lang.T("Change region or language"), "ms-settings:regionlanguage");
        }

        void UpdatePanel()
        {
            SetCard c = Group(Lang.T("Updates"));
            var last = SysNative.Reg(@"Software\Microsoft\WindowsUpdate\UX\Settings", "PauseUpdatesExpiryTime", Registry.LocalMachine) as string;
            DateTime until;
            Info(c, Lang.T("Status"), last != null && DateTime.TryParse(last, out until) && until > DateTime.Now ? string.Format(Lang.T("Paused until {0}"), until.ToString("d")) : Lang.T("Not paused"));
            Win(c, Lang.T("Check for updates"), "ms-settings:windowsupdate-action");
            Win(c, Lang.T("Pause updates (needs administrator)"), "ms-settings:windowsupdate");
        }

        void AccountsPanel()
        {
            SetCard c = Group(Lang.T("Sign-in"));
            RegSwitch(c, Lang.T("Dynamic lock (needs a paired phone)"), @"Software\Microsoft\Windows NT\CurrentVersion\Winlogon", "EnableGoodbye", 1, 0, 0, null);
            Win(c, Lang.T("Sign-in options"), "ms-settings:signinoptions");
            Win(c, Lang.T("Lock after inactivity"), "ms-settings:signinoptions");
        }

        // ----- privacy and security -----

        void PermissionsPanel()
        {
            foreach (string[] cap in new[] { new[] { "webcam", "Camera" }, new[] { "microphone", "Microphone" }, new[] { "location", "Location" } })
            {
                SetCard c = Group(Lang.T(cap[1]));
                string root = Consent + cap[0];
                AllowSwitch(c, string.Format(Lang.T("{0} access"), Lang.T(cap[1])), root);
                using (var k = Registry.CurrentUser.OpenSubKey(root))
                    if (k != null)
                        foreach (string id in k.GetSubKeyNames())
                            AllowSwitch(c, id == "NonPackaged" ? Lang.T("Desktop apps") : AppName(id), root + "\\" + id);
            }

        }

        void PrivacyPanel()
        {
            More("sys-privacy-permissions");
            SetCard s = Group(Lang.T("Security"));
            const string fw = @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\";
            bool wall = new[] { "StandardProfile", "PublicProfile", "DomainProfile" }.All(p => 1.Equals(SysNative.Reg(fw + p, "EnableFirewall", Registry.LocalMachine)));
            Info(s, Lang.T("Firewall"), wall ? Lang.T("On") : Lang.T("Off for at least one network type"));
            Win(s, Lang.T("Firewall settings"), "windowsdefender://network");
            string mp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Windows Defender\MpCmdRun.exe");
            Link(s, Lang.T("Defender quick scan"), null, () =>
            {
                SetStatus(SysNative.Run(mp, "-Scan -ScanType 1", 0) ? Lang.T("Quick scan started; results appear in Windows Security.") : Lang.T("Couldn't start the scan."));
            });
            Win(s, Lang.T("Virus and threat protection"), "windowsdefender://threat");
            Win(s, "SmartScreen", "windowsdefender://appbrowser");
            Win(s, Lang.T("Clear activity history"), "ms-settings:privacy-activityhistory");
        }

        void AllowSwitch(SetCard c, string label, string path)
        {
            Toggle(c, label, !"Deny".Equals(SysNative.Reg(path, "Value")), v => { if (!SysNative.Write(path, "Value", v ? "Allow" : "Deny")) SetStatus(Lang.T("Windows refused the change.")); });
        }

        // ----- accessibility -----

        void AccessPanel()
        {
            SetCard c = Group(Lang.T("Seeing and hearing"));
            ProgramSwitch(c, Lang.T("Magnifier"), "magnify");
            ProgramSwitch(c, Lang.T("Narrator"), "narrator");
            Link(c, Lang.T("Live captions"), "Win + Ctrl + L", () => SysNative.WinChord(true, 0x4C));
            RegSwitch(c, Lang.T("Mono audio"), @"Software\Microsoft\Multimedia\Audio", "AccessibilityMonoMixState", 1, 0, 0, "Audio");
            Toggle(c, Lang.T("Visual alerts for sounds"), SysNative.AccessOn(0x40, (IntPtr.Size == 8 ? 56 : 48)), v => SysNative.SetAccess(0x40, 0x41, (IntPtr.Size == 8 ? 56 : 48), v));
            Win(c, Lang.T("Color filters"), "ms-settings:easeofaccess-colorfilter");
            Win(c, Lang.T("Contrast themes"), "ms-settings:easeofaccess-highcontrast");
            Win(c, Lang.T("Text size"), "ms-settings:easeofaccess-display");
            Win(c, Lang.T("Pointer size and color"), "ms-settings:easeofaccess-mousepointer");
            Win(c, Lang.T("Caption style"), "ms-settings:easeofaccess-closedcaptioning");

            c = Group(Lang.T("Keyboard"));
            Toggle(c, Lang.T("Sticky keys"), SysNative.AccessOn(0x3A, 8), v => SysNative.SetAccess(0x3A, 0x3B, 8, v));
            Toggle(c, Lang.T("Filter keys"), SysNative.AccessOn(0x32, 24), v => SysNative.SetAccess(0x32, 0x33, 24, v));
        }

        void ProgramSwitch(SetCard c, string label, string process)
        {
            Toggle(c, label, Process.GetProcessesByName(process).Length > 0, v =>
            {
                try
                {
                    if (v) SetUi.OpenTarget(process + ".exe");
                    else foreach (Process p in Process.GetProcessesByName(process)) p.Kill();
                }
                catch (Exception ex) { Program.Log(ex); SetStatus(string.Format(Lang.T("Windows didn't let MacDock close {0}."), label)); }
            });
        }

        // ----- devices -----

        void DevicesPanel()
        {
            SetCard c = Group(Lang.T("Printers and scanners"));
            var printers = Load("printers", () => PrinterSettings.InstalledPrinters.Cast<string>().ToList());
            if (printers != null) foreach (string p in printers) Info(c, Typography.Safe(p), null);
            Win(c, Lang.T("Add or manage printers"), "ms-settings:printers");

            var usb = Load("usb", () => DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Removable && d.IsReady).Select(d => d.Name.Substring(0, 2)).ToList());
            if (usb != null && usb.Count > 0)
            {
                c = Group(Lang.T("USB drives"));
                foreach (string u in usb)
                {
                    string letter = u;
                    Link(c, letter, Lang.T("Eject"), () => Eject(letter));
                }
            }

            c = Group(Lang.T("Connected devices"));
            Win(c, Lang.T("All devices"), "ms-settings:connecteddevices");
            Link(c, "Phone Link", null, () => SetUi.OpenTarget("ms-phone:"));
            Win(c, Lang.T("Cameras"), "ms-settings:camera");
            const string autoplay = CdsRoot + @"Explorer\AutoplayHandlers";
            RegSwitch(c, Lang.T("AutoPlay"), autoplay, "DisableAutoplay", 0, 1, 0, null);
        }

        // The same Eject as File Explorer's right-click menu.
        void Eject(string letter)
        {
            try
            {
                const System.Reflection.BindingFlags call = System.Reflection.BindingFlags.InvokeMethod;
                object shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
                object folder = shell.GetType().InvokeMember("NameSpace", call, null, shell, new object[] { 17 });
                object item = folder.GetType().InvokeMember("ParseName", call, null, folder, new object[] { letter + "\\" });
                item.GetType().InvokeMember("InvokeVerb", call, null, item, new object[] { "Eject" });
            }
            catch (Exception ex) { Program.Log("Eject " + letter + ": " + ex.Message); SetStatus(string.Format(Lang.T("Couldn't eject {0}"), letter)); }
        }
    }
}
