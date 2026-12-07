// Simplified Chinese entries (see LocalizationZh.cs). Menu bar, status icons and panels sweep.
using System.Collections.Generic;

namespace MacDock
{
    static class ZhMenuBar
    {
        public static void Add(Dictionary<string, string> d)
        {
            // Status icon right-click menu (StatusIcons.cs). "Remove from Menu Bar" and
            // "Restore All Status Bar Icons" already live in earlier shards.
            d["Add Status Bar Icon"] = "添加状态栏图标";
            d["Auto-Hide Menu Bar"] = "自动隐藏菜单栏";
            d["Lock Menu Bar Items"] = "锁定菜单栏项目";
            d["Menu Bar Settings..."] = "菜单栏设置...";

            // "Add Status Bar Icon" submenu group names. The rest (System, Connectivity,
            // Battery, Apps, Productivity, Utilities, Accessibility) already exist.
            d["Sound & Display"] = "声音与显示";

            // Privacy indicator menu (TopBarPrivacy.cs): the prefix is MacDock's own text,
            // the app name after it is user data and stays as-is.
            d["Microphone: "] = "麦克风：";
            d["Camera: "] = "摄像头：";

            // Bluetooth nearby-device status supplied as data by BtScan (Panels.cs).
            d["Failed"] = "失败";

            // Settings > Menu Bar icon pages, whose code lives in StatusIcons.cs.
            d["Lock menu bar items"] = "锁定菜单栏项目";
            d["Restore all icons"] = "恢复所有图标";
            d["{0} of {1} on"] = "{0}/{1} 已开启";
            d["Added controls"] = "已添加的控制";
            d["System readouts"] = "系统读数";
            d["Show battery percentage"] = "显示电池百分比";
            d["Lenovo shortcuts in the battery menu"] = "电池菜单中的联想快捷方式";
            d["Added controls are the ones placed from Edit Controls."] = "已添加的控制是在“编辑控制”中放置的控制。";
            d["Switch an item off to remove it from the menu bar."] = "关闭某项即可将其从菜单栏移除。";
        }
    }
}
