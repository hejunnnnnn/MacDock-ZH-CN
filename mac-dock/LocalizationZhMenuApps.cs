// Simplified Chinese entries (see LocalizationZh.cs). Right-click / popup menus of built-in
// apps and tools (batch 3, area D): the screen recorder's Options menu in RecUi.cs.
using System.Collections.Generic;

namespace MacDock
{
    static class ZhMenuApps
    {
        public static void Add(Dictionary<string, string> d)
        {
            // RecUi.cs: the recorder toolbar's Options menu (Save to / Timer / Microphone /
            // Display / Quality submenus and the toggles below them). "Desktop", "None",
            // "Save to", "Timer", "Microphone" and Low/Medium/High reuse existing entries.
            d["Screen Recordings"] = "屏幕录制";
            d["Other Location…"] = "其他位置…";
            d["{0} Seconds"] = "{0} 秒";
            d["Default Microphone"] = "默认麦克风";
            d["Display {0}  ({1} × {2})"] = "显示器 {0}  ({1} × {2})";
            d["menu:Display"] = "显示器"; // the Display submenu picks a monitor; plain "Display" is 显示
            d["Quality"] = "质量";
            d["Record System Audio"] = "录制系统音频";
            d["Show Mouse Clicks"] = "显示鼠标点按";
            d["Show Mouse Pointer"] = "显示鼠标指针";
            d["Show Floating Thumbnail"] = "显示浮动缩略图";
            d["Copy to Clipboard"] = "拷贝到剪贴板";
            d["Remember Last Selection"] = "记住上次的选择";
        }
    }
}
