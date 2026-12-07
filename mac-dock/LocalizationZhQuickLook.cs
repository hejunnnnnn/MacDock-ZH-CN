// Simplified Chinese entries (see LocalizationZh.cs). Quick Look and capture tools (batch 2).
using System.Collections.Generic;

namespace MacDock
{
    static class ZhQuickLook
    {
        public static void Add(Dictionary<string, string> d)
        {
            // QuickLook.cs / QuickLookFormats.cs: status lines and the strip's Open button
            d["Windows can't decode this image."] = "Windows 无法解码此图像。";
            d["This PDF can't be previewed."] = "无法预览此 PDF。";
            d["This SVG can't be previewed."] = "无法预览此 SVG。";
            d["This video can't be played."] = "无法播放此视频。";
            d["This file can't be played."] = "无法播放此文件。";
            d["Windows can't play this {0}.\nIts format or codec isn't supported."] = "Windows 无法播放此{0}。\n其格式或编解码器不受支持。";
            d["video"] = "视频";
            d["audio"] = "音频";
            d["Folder\n{0}"] = "文件夹\n{0}";
            d["Open with {0}"] = "通过 {0} 打开";

            // QuickLookMedia.cs: trim, PDF find, signature pad
            d["Save Copy"] = "保存副本";
            d["The waveform is still loading"] = "波形仍在载入中";
            d["Saving…"] = "正在保存…";
            d["Saved {0}"] = "已保存 {0}";
            d["Couldn't save the trimmed copy"] = "无法保存修剪后的副本";
            d["Find"] = "查找";
            d["Find Next"] = "查找下一个";
            d["Not found"] = "未找到";
            d["Couldn't search this PDF"] = "无法搜索此 PDF";
            d["Markup can save PDFs of up to 29 pages"] = "标记最多可保存 29 页的 PDF";
            d["Signature"] = "签名";
            d["Sign inside the box"] = "在框内签名";
            d["Use"] = "使用";

            // QuickLookMore.cs: archive and folder listings (size units KB/MB/… stay as-is)
            d["{0} items, {1} unpacked"] = "{0} 个项目，解包后 {1}";
            d["Calculating size…"] = "正在计算大小…";
            d["{0}{1} in {2} files"] = "{0}{1}，共 {2} 个文件";
            d["More than "] = "超过 ";

            // QuickLookTools.cs: the More menu, Get Info, print and markup
            d["Show in Folder"] = "在文件夹中显示";
            d["Print…"] = "打印…";
            d["Get Info"] = "显示简介";
            d["Rotate Left"] = "向左旋转";
            d["Rotate Right"] = "向右旋转";
            d["Find…"] = "查找…";
            d["Markup"] = "标记";
            d["Page Thumbnails"] = "页面缩略图";
            d["Go to Page…"] = "前往页面…";
            d["Trim…"] = "修剪…";
            d["Playback Speed"] = "播放速度";
            d["Subtitles"] = "字幕";
            d["Index Sheet"] = "索引表";
            d["Slideshow"] = "幻灯片放映";
            d["Float on Top"] = "置于顶层";
            d["Move to Recycle Bin"] = "移到回收站";
            d["Move to the Recycle Bin?"] = "移到回收站？";
            d["“{0}” will be moved to the Recycle Bin."] = "“{0}”将被移到回收站。";
            d["Move to Bin"] = "移到回收站";
            d["Couldn't copy that"] = "无法拷贝该内容";
            d["Kind"] = "种类";
            d["{0} file"] = "{0} 文件";
            d["Created"] = "创建时间";
            d["Modified"] = "修改时间";
            d["Dimensions"] = "尺寸";
            d["Pages"] = "页数";
            d["Duration"] = "时长";
            d["Codec"] = "编解码器";
            d["Go to Page"] = "前往页面";
            d["1 to {0}"] = "1 至 {0}";
            d["Go"] = "前往";
            d["Page {0} of {1}"] = "第 {0} 页，共 {1} 页";
            d["Print “{0}”?"] = "打印“{0}”？";
            d["Printer: {0}"] = "打印机：{0}";
            d["Print"] = "打印";
            d["Sent to the printer"] = "已发送到打印机";
            d["Couldn't print that"] = "无法打印该内容";
            d["Discard your markup?"] = "放弃你的标记？";
            d["It has not been saved to a copy."] = "它尚未保存为副本。";
            d["Discard"] = "放弃";
            d["Draw"] = "绘制";
            d["Arrow"] = "箭头";
            d["Box"] = "方框";
            d["Oval"] = "椭圆";
            d["Crop"] = "裁剪";
            d["Sign"] = "签名";
            d["Add Text"] = "添加文本";
            d["Couldn't save a copy"] = "无法保存副本";
            d["Couldn't delete that file"] = "无法删除该文件";

            // ScreenCapture.cs
            d["Screenshot failed: {0}"] = "截屏失败：{0}";
        }
    }
}
