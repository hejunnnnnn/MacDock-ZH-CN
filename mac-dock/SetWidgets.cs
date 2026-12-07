// Settings > Widgets: one rounded section per category, name over a wrapped description, and an all on / all off link.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MacDock
{
    sealed partial class SettingsForm
    {
        // The row's one-line description: the first sentence, cut back to a clause when it is still long.
        static string ShortDesc(string d)
        {
            string s = d.Split(new[] { ". " }, StringSplitOptions.None)[0].TrimEnd('.');
            while (s.Length > 68)
            {
                int cut = new[] { ", ", "; ", ": ", " (" }.Max(m => s.LastIndexOf(m, StringComparison.Ordinal));
                if (cut < 20) break;
                s = s.Substring(0, cut);
            }
            return s + ".";
        }

        void DesktopWidgetSettings()
        {
            Head(Lang.T("General"));
            SetCard c = NewCard();
            Toggle(c, Lang.T("Hide all widgets"), DeskWidgets.Hidden, v => DeskWidgets.SetHidden(v));
            Link(c, Lang.T("Edit desktop widgets"), null, () => DeskWidgets.OpenGallery());
            Head(Lang.T("Style and motion"));
            c = NewCard();
            Toggle(c, Lang.T("Dynamic Island look for expanded widgets"), DeskArt.IslandLook, v => SetCfg.SetBool("desktop-widget-island-look", v));
            Toggle(c, Lang.T("Press and hover animations (widgets and Dynamic Island)"), SetCfg.GetBool("widget-press-motion", true), v => SetCfg.SetBool("widget-press-motion", v));
            Head(Lang.T("Expanding and stacks"));
            c = NewCard();
            Toggle(c, Lang.T("Click a widget to expand it"), DeskExpand.Enabled, v => { SetCfg.SetBool("desktop-widget-expand", v); if (!v) DeskExpand.Shut(); });
            Toggle(c, Lang.T("Drag one widget onto another to stack them"), DeskWidgets.StacksOn, v => SetCfg.SetBool("desktop-widget-stacks", v));
            Toggle(c, Lang.T("Smart Stack: change by time of day"), DeskWidgets.SmartOn, v => SetCfg.SetBool("desktop-widget-smartstack", v));
        }

        void WidgetDataSettings()
        {
            Head(Lang.T("Region"));
            RegionRow(NewCard());
            Head(Lang.T("Internet widgets"));
            SetCard net = NewCard();
            foreach (NetFeed item in DeskNet.All)
            {
                NetFeed f = item;
                Toggle(net, string.Format(Lang.T("{0} (from {1})"), f.Name, f.Source), f.On, v => { f.On = v; f.Want(true); });
            }
            Note(Lang.T("Off by default; each also needs \"Allow internet features\"."));
            Head(Lang.T("Data refresh"));
            SetCard every = NewCard();
            foreach (NetFeed item in DeskNet.All)
            {
                NetFeed f = item;
                Func<int, string> span = m => m < 60 ? m + Lang.T(" min") : m / 60 + Lang.T(" h");
                SetRow row = null;
                row = Link(every, string.Format(Lang.T("{0}: refresh every"), f.Name), span(f.Minutes), () => { f.Minutes = f.Choices[(Array.IndexOf(f.Choices, f.Minutes) + 1) % f.Choices.Length]; row.Value = span(f.Minutes); row.Invalidate(); });
            }
        }

        void WidgetsPage()
        {
            DesktopWidgetSettings();
            Head(Lang.T("Widgets and data"));
            SubPageCard("widgets-gallery", "widgets-data");
            CaptureLink();
            Head(Lang.T("AI assistants"));
            SetCard ai = NewCard();
            Link(ai, Lang.T("Choose AI assistants"), Lang.T("Island Widgets"), () => BeginInvoke((Action)(() => GoTo("island-widgets", true))));
        }

        void WidgetGalleryPage()
        {
            var cats = new List<string> { "Productivity", "System", "Media and fun", "Utilities", "Information" };
            cats.AddRange(Widgets.All.Select(x => x.Category).Distinct().Where(x => !cats.Contains(x)).ToList());
            foreach (string cat in cats)
            {
                var group = Widgets.All.Where(x => x.Category == cat).ToList();
                if (group.Count == 0) continue;
                Head(Lang.T(cat));
                Control head = flow[flow.Count - 1];
                var all = new CrispLabel { Size = new Size(54, 24), AutoSize = false, UseMnemonic = false, Cursor = Cursors.Hand,
                    Font = Typography.Secondary(), ForeColor = SetUi.Accent, BackColor = SetUi.Content, Padding = Padding.Empty };
                var switches = new List<SetToggle>();
                Action sync = () => { all.Text = switches.All(t => t.On) ? Lang.T("All off") : Lang.T("All on"); all.Invalidate(); };
                SetCard c = NewCard();
                foreach (DockWidget dw in group)
                {
                    DockWidget wd = dw;
                    var row = new SetRow(wd.Name) { Sub = ShortDesc(wd.Desc) };
                    var t = new SetToggle { On = Widgets.On(wd) };
                    t.Changed += (s, e) => { Widgets.SetOn(wd, t.On); sync(); };
                    row.SetWidget(t);
                    c.Add(row);
                    switches.Add(t);
                }
                all.Click += (s, e) =>
                {
                    bool on = !switches.All(t => t.On);
                    var changed = Enumerable.Range(0, group.Count).Where(i => switches[i].On != on).ToList();
                    foreach (int i in changed) { switches[i].On = on; SetCfg.SetBool("widget-" + group[i].Id, on); }
                    if (changed.Count > 0) Widgets.SetOn(group[changed[changed.Count - 1]], on); // one dock refresh for the whole group
                    sync();
                };
                sync();
                head.Controls.Add(all);
                Action place = () => all.Location = new Point(head.Width - all.Width, 4); // sits on the heading's baseline
                head.SizeChanged += (s, e) => place();
                place();
            }
            Note(Lang.T("Click a widget to open it; right-click for options."));
        }
    }
}
