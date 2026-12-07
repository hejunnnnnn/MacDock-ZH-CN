// Simplified Chinese entries (see LocalizationZh.cs). Menu sweep, batch 3, area A:
// Dock and desktop right-click menus (AppFolders, DownloadsFan, IconChoice, DeskStack,
// DesktopWidgets, DeskHideAll, Wallpapers, MacDock folder colours).
using System.Collections.Generic;

namespace MacDock
{
    static class ZhMenuDock
    {
        public static void Add(Dictionary<string, string> d)
        {
            // App folder menus (AppFolders.cs)
            d["Delete Folder (keep apps in Dock)"] = "删除文件夹（应用保留在程序坞中）";
            // Downloads fan file menu (DownloadsFan.cs)
            d["Send with LocalSend"] = "通过 LocalSend 发送";
            // Icon choice submenu (IconChoice.cs)
            d["MacDock Icon"] = "MacDock 图标";
            d["Original Icon"] = "原始图标";
            d["Choose Custom Icon..."] = "选择自定义图标...";
            d["Reset Icon"] = "重置图标";
            // Desktop widget stack menu (DeskStack.cs)
            d["Edit Stack..."] = "编辑叠放...";
            d["Next Widget"] = "下一个小组件";
            d["Take This Widget Out"] = "将此小组件移出";
            d["Unstack All"] = "取消全部叠放";
            // Desktop widget menu (DesktopWidgets.cs / DeskHideAll.cs)
            d["Show on Show Desktop"] = "显示桌面时仍显示";
            d["Remove Widget"] = "移除小组件";
            d["Remove Stack"] = "移除叠放";
            d["Show Widgets"] = "显示小组件";
            // Wallpaper menu (Wallpapers.cs)
            d["Next Wallpaper"] = "下一张壁纸";
        }
    }
}
