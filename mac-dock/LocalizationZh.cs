// The Simplified Chinese dictionary, split by area so each part stays reviewable:
// ZhCore (shared words), ZhSettings (Settings.cs), ZhSettingsPages (the Set*.cs page partials),
// ZhShell (menu bar and panels), ZhDock (MacDock.cs), ZhOverview (Mission Control, Spotlight,
// notifications), ZhLaunchCc (Launchpad and Control Center), ZhIsland (Dynamic Island).
// Batch 2 adds ZhApps (built-in apps), ZhPc (Task Manager / PC Manager), ZhQuickLook,
// ZhSiri (assistant, onboarding, What's New), ZhScreensaver (StandBy / screensaver),
// ZhWidgets (desktop widgets), ZhIsland2 (Dynamic Island, remaining files) and ZhCc2.
// Batch 3 (right-click menu sweep) adds ZhMenuDock, ZhMenuWidgets, ZhMenuBar and ZhMenuApps.
// Keys are the exact English UI strings; Lang.T falls back to the key when an entry is absent.

using System.Collections.Generic;

namespace MacDock
{
    static class ZhMap
    {
        public static Dictionary<string, string> Build()
        {
            var d = new Dictionary<string, string>();
            ZhCore.Add(d);
            ZhSettings.Add(d);
            ZhSettingsPages.Add(d);
            ZhShell.Add(d);
            ZhDock.Add(d);
            ZhOverview.Add(d);
            ZhLaunchCc.Add(d);
            ZhIsland.Add(d);
            ZhApps.Add(d);
            ZhPc.Add(d);
            ZhQuickLook.Add(d);
            ZhSiri.Add(d);
            ZhScreensaver.Add(d);
            ZhWidgets.Add(d);
            ZhIsland2.Add(d);
            ZhCc2.Add(d);
            ZhMenuDock.Add(d);
            ZhMenuWidgets.Add(d);
            ZhMenuBar.Add(d);
            ZhMenuApps.Add(d);
            return d;
        }
    }

    // Words and short phrases shared by every area.
    static class ZhCore
    {
        public static void Add(Dictionary<string, string> d)
        {
            d["Settings"] = "设置";
            d["General"] = "通用";
            d["Appearance"] = "外观";
            d["OK"] = "好";
            d["Cancel"] = "取消";
            d["Done"] = "完成";
            d["Close"] = "关闭";
            d["Back"] = "返回";
            d["Remove"] = "移除";
            d["Delete"] = "删除";
            d["Add"] = "添加";
            d["Edit"] = "编辑";
            d["Search"] = "搜索";
            d["Loading…"] = "正在载入…";
            d["Loading..."] = "正在载入…";
            d["On"] = "开";
            d["Off"] = "关";
            d["None"] = "无";
            d["Default"] = "默认";
            d["Language"] = "语言";
            d["System default"] = "跟随系统";
            d["Could not save the language choice."] = "无法保存语言设置。";
            d["Restart MacDock for a language change to take effect."] = "重启 MacDock 后语言更改才会生效。";
            d["glass:Clear"] = "透明"; // the glass style name; plain "Clear" is the button (清除)
        }
    }
}
