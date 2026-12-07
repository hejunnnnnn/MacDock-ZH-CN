// Simplified Chinese entries (see LocalizationZh.cs). Filled in by area.
using System.Collections.Generic;

namespace MacDock
{
    static class ZhOverview
    {
        public static void Add(Dictionary<string, string> d)
        {
            d["Applications"] = "应用";
            d["No open windows"] = "没有打开的窗口";
            d["Click a window to bring it forward. Type to search your apps."] = "点按窗口将其置于前台，输入文字即可搜索应用。";
            d["Loading apps..."] = "正在载入应用…";
            d["No apps match \"{0}\""] = "没有与“{0}”匹配的应用";
            d["\u2039  Applications"] = "\u2039  应用";
            d["\u2039  All Apps"] = "\u2039  所有应用";
            d["Name A\u2013Z"] = "名称 A\u2013Z";
            d["Name Z\u2013A"] = "名称 Z\u2013A";
            d["Newest installed first"] = "最新安装的在前";
            d["Oldest installed first"] = "最早安装的在前";
            d["Custom order"] = "自定义顺序";
            d["New Folder"] = "新建文件夹";
            d["New Folder {0}"] = "新建文件夹 {0}";
        }
    }
}
