// Simplified Chinese entries (see LocalizationZh.cs). Filled in by area.
using System.Collections.Generic;

namespace MacDock
{
    static class ZhShell
    {
        public static void Add(Dictionary<string, string> d)
        {
            // Menu bar: front-app name and the left-hand menus.
            d["Desktop"] = "桌面";
            d["App"] = "应用";
            d["File"] = "文件";
            d["Edit"] = "编辑";
            d["View"] = "显示";
            d["Window"] = "窗口";
            d["Help"] = "帮助";
            d["Disk "] = "磁盘 ";

            // Apple-style menu.
            d["About This PC"] = "关于此电脑";
            d["All Apps"] = "所有应用";
            d["MacDock Settings..."] = "MacDock 设置...";
            d["Edit Widgets..."] = "编辑小组件...";
            d["Check for Updates..."] = "检查更新...";
            d["Auto-hide Dock"] = "自动隐藏程序坞";
            d["Restore All Status Bar Icons"] = "恢复所有状态栏图标";
            d["System Settings..."] = "系统设置...";
            d["Task Manager..."] = "任务管理器...";
            d["Add Folder to Dock..."] = "将文件夹添加到程序坞...";
            d["Add App or File to Dock..."] = "将应用或文件添加到程序坞...";
            d["Add Website to Dock..."] = "将网站添加到程序坞...";
            d["Find macOS Icons for Dock Apps..."] = "为程序坞应用查找 macOS 图标...";
            d["Sleep"] = "睡眠";
            d["Restart..."] = "重新启动...";
            d["Restart this PC now?"] = "现在重新启动这台电脑吗？";
            d["Shut Down..."] = "关机...";
            d["Shut down this PC now?"] = "现在关闭这台电脑吗？";
            d["Lock Screen"] = "锁定屏幕";
            d["Log Out..."] = "退出登录...";
            d["Sign out of Windows now?"] = "现在退出 Windows 登录吗？";

            // App / File / Edit / View / Window / Help menus.
            d["Show {0} in Folder"] = "在文件夹中显示 {0}";
            d["Hide {0}"] = "隐藏 {0}";
            d["Hide Others"] = "隐藏其他应用";
            d["Show All"] = "全部显示";
            d["Quit {0}"] = "退出 {0}";
            d["New Window"] = "新建窗口";
            d["New Tab"] = "新建标签页";
            d["Open..."] = "打开...";
            d["Close Window"] = "关闭窗口";
            d["Save"] = "保存";
            d["Print..."] = "打印...";
            d["Undo"] = "撤销";
            d["Redo"] = "重做";
            d["Cut"] = "剪切";
            d["Copy"] = "复制";
            d["Paste"] = "粘贴";
            d["Select All"] = "全选";
            d["Find..."] = "查找...";
            d["Enter Full Screen"] = "进入全屏幕";
            d["Zoom In"] = "放大";
            d["Zoom Out"] = "缩小";
            d["Actual Size"] = "实际大小";
            d["Reload"] = "重新加载";
            d["Minimize"] = "最小化";
            d["Restore"] = "恢复";
            d["Zoom"] = "缩放";
            d["No open windows"] = "没有打开的窗口";
            d["Search"] = "搜索";
            d["Windows Help"] = "Windows 帮助";
            d["Edit Dock Items..."] = "编辑程序坞项目...";

            // Panels: shared words.
            d["Status"] = "状态";
            d["On"] = "开";
            d["Off"] = "关";
            d["Scanning..."] = "正在扫描...";
            d["Connecting..."] = "正在连接...";
            d["Disconnecting..."] = "正在断开...";
            d["Connected"] = "已连接";
            d["Connect"] = "连接";
            d["Disconnect"] = "断开连接";
            d["None found"] = "未找到";
            d["Not available"] = "不可用";
            d["Not available on this PC"] = "这台电脑上不可用";
            d["Devices"] = "设备";
            d["Rescan"] = "重新扫描";
            d["Error"] = "错误";
            d["Not Playing"] = "未在播放";

            // Wi-Fi panel.
            d["Wi-Fi"] = "Wi-Fi";
            d["Checking..."] = "正在检查...";
            d["Ethernet"] = "以太网";
            d["Not connected"] = "未连接";
            d["Networks"] = "网络";
            d["Saved"] = "已保存";
            d["Location access is off"] = "位置访问已关闭";
            d["Open Settings"] = "打开设置";
            d["Wi-Fi Settings..."] = "Wi-Fi 设置...";

            // Bluetooth panel.
            d["Bluetooth"] = "蓝牙";
            d["My devices"] = "我的设备";
            d["None paired"] = "没有已配对的设备";
            d["Bluetooth Settings..."] = "蓝牙设置...";
            d["Nearby devices"] = "附近的设备";
            d["Pairing..."] = "正在配对...";
            d["Scan for devices"] = "扫描设备";

            // Screen Mirroring panel.
            d["Screen Mirroring"] = "屏幕镜像";
            d["Mirroring"] = "镜像";
            d["Looking for displays..."] = "正在查找显示器...";
            d["Displays"] = "显示器";
            d["No displays found"] = "未找到显示器";
            d["Turn on the display and its wireless mode"] = "请打开显示器及其无线模式";
            d["Display mode"] = "显示模式";
            d["Duplicate"] = "复制";
            d["Extend"] = "扩展";
            d["Second screen only"] = "仅第二屏幕";
            d["PC screen only"] = "仅电脑屏幕";
            d["Connect to a wireless display..."] = "连接到无线显示器...";
            d["Display Settings..."] = "显示设置...";

            // LocalSend panel.
            d["Looking for devices..."] = "正在查找设备...";
            d["↓ RECEIVE"] = "↓ 接收";
            d["This device"] = "此设备";
            d["Save to  (change...)"] = "保存到（更改...）";
            d["Autosave incoming files"] = "自动保存接收的文件";
            d["no prompt"] = "不提示";
            d["Receiving"] = "接收";
            d["Off (switch above)"] = "已关闭（见上方开关）";
            d["↑ SEND {0} FILES TO"] = "↑ 发送 {0} 个文件到";
            d["↑ SEND TO"] = "↑ 发送到";
            d["Clear selected files"] = "清除所选文件";
            d["Open LocalSend on iPhone, iPad or Mac"] = "在 iPhone、iPad 或 Mac 上打开 LocalSend";
            d["Last"] = "最近";

            // Sound panel and tiles.
            d["Sound"] = "声音";
            d["Output"] = "输出";
            d["No audio device"] = "没有音频设备";
            d["Mute"] = "静音";
            d["Muted"] = "已静音";
            d["Apps"] = "应用";
            d["Loading..."] = "正在载入…";
            d["Sound Settings..."] = "声音设置...";

            // Battery panel and tiles.
            d["Battery"] = "电池";
            d["Calculating..."] = "正在计算...";
            d["{0} h {1} min"] = "{0} 小时 {1} 分钟";
            d["None detected"] = "未检测到";
            d["Power source"] = "电源";
            d["Power Source"] = "电源";
            d["AC power"] = "交流电源";
            d["Power Adapter"] = "电源适配器";
            d["Charging"] = "正在充电";
            d["On battery"] = "使用电池";
            d["Fully charged"] = "已充满";
            d["Not charging"] = "未在充电";
            d["Time remaining"] = "剩余时间";
            d["Time to full"] = "充满所需时间";
            d["Low Power Mode"] = "低电量模式";
            d["Starts"] = "启动时机";
            d["when unplugged"] = "拔掉电源时";
            d["Battery Settings..."] = "电池设置...";
            d["Saver on"] = "省电模式已打开";
            d["Saver armed"] = "省电模式已预备";
            d["Saver off"] = "省电模式已关闭";

            // Control Center tiles and Night Light panel.
            d["Focus"] = "专注模式";
            d["Night Light"] = "夜间模式";
            d["Opens Settings"] = "打开设置";
            d["Strength"] = "强度";
            d["Night Light Settings..."] = "夜间模式设置...";
            d["Airplane"] = "飞行模式";
            d["Screenshot"] = "截屏";
            d["Capture screen"] = "捕获屏幕";
            d["Record"] = "录屏";
            d["Stop {0}"] = "停止 {0}";
            d["Screen"] = "屏幕";
            d["Dark Mode"] = "深色模式";

            // Profile panel.
            d["Standard user"] = "标准用户";
            d["Administrator"] = "管理员";
            d["Computer"] = "电脑";
            d["Account type"] = "账户类型";
            d["Account Settings..."] = "账户设置...";
            d["Sign Out..."] = "退出登录...";
        }
    }
}
