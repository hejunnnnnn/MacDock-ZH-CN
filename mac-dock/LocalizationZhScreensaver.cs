// Simplified Chinese entries (see LocalizationZh.cs). StandBy and screensaver (batch 2).
using System.Collections.Generic;

namespace MacDock
{
    static class ZhScreensaver
    {
        public static void Add(Dictionary<string, string> d)
        {
            // Screensaver style names (Saver.StyleNames).
            d["Drift"] = "漂移";
            d["Arabesque"] = "阿拉伯花纹";
            // StandBy clock face names (StandByState.FaceNames).
            d["Digital"] = "数字";
            d["Rolling digits"] = "滚动数字";
            d["Analog round"] = "圆形指针";
            d["Analog square"] = "方形指针";
            d["Analog wide"] = "宽屏指针";
            d["Solar"] = "太阳";
            d["Large numeral"] = "大号数字";
            d["World map"] = "世界地图";
            d["World cities"] = "世界城市";
            d["Float"] = "漂浮";
            d["Bold"] = "粗体";
            d["Stacked"] = "堆叠";
            d["Minimal"] = "极简";
            // StandBy colour names (StandByState.ColourNames); Orange/Green/Blue/Pink already exist.
            d["White"] = "白色";
            d["Rainbow"] = "彩虹";
            // StandBy screen names (StandByScreens pairs); "Clock and calendar" and "Widget stacks" already exist.
            d["Round clock and calendar"] = "圆形时钟和日历";
            d["Clock and Screen Time"] = "时钟和屏幕使用时间";
            d["Clock and weather"] = "时钟和天气";
            d["Clock and events"] = "时钟和日程";
            d["Date and calendar"] = "日期和日历";
            d["Date and weather"] = "日期和天气";
            d["Date and events"] = "日期和日程";
            d["Photos with time"] = "照片与时间";
            // World clock cities and relative days.
            d["Cupertino"] = "库比蒂诺";
            d["New York"] = "纽约";
            d["London"] = "伦敦";
            d["Tokyo"] = "东京";
            d["Today"] = "今天";
            d["Tomorrow"] = "明天";
            d["Yesterday"] = "昨天";
            // Music, battery and charging.
            d["Nothing is playing"] = "没有在播放";
            d["Mains power"] = "电源供电";
            d["{0}% Charged"] = "已充电 {0}%";
            // Agenda.
            d["No Events Today"] = "今天没有日程";
            d["Your day is clear"] = "今天没有安排";
            d["All day"] = "全天";
            // Screen Time card axis labels.
            d["{0}m"] = "{0} 分钟";
            d["12 AM"] = "凌晨 12 点";
            d["6 AM"] = "上午 6 点";
            d["12 PM"] = "中午 12 点";
            d["6 PM"] = "下午 6 点";
            // Weather card: condition names not already in the dictionary ("Fog", "Drizzle",
            // "Partly Cloudy", "Rain", "Snow", "Showers", "Snow Showers" already exist).
            // Plain "Clear" is the Clear button (清除), so the weather sense is context-keyed.
            d["weather:Clear"] = "晴";
            d["Mostly Clear"] = "大致晴朗";
            d["Mostly Cloudy"] = "多云时阴";
            d["Thunderstorms"] = "雷暴";
            d["H:{0}° L:{1}°"] = "最高 {0}° 最低 {1}°";
            // Notices in the screensaver process.
            d["Choose a photo folder in MacDock Settings > Screensaver"] = "在 MacDock 设置 > 屏幕保护程序中选择照片文件夹";
            d["Choose a video in MacDock Settings > Screensaver"] = "在 MacDock 设置 > 屏幕保护程序中选择视频";
            d["Windows can't play this video (HEVC needs the HEVC Video Extensions)"] = "Windows 无法播放此视频（HEVC 需要 HEVC 视频扩展）";
        }
    }
}
