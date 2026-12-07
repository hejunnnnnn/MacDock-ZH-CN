// Interface language. UI code writes its English text through Lang.T("..."): when the chosen
// language is Simplified Chinese the zh-CN dictionary answers, anything missing (and every
// string in English mode) stays exactly the English original, so an untranslated build behaves
// like the stock one.
//
// The choice lives in %APPDATA%\MacDock\language.txt ("system", "en" or "zh-CN") and is read
// once, early in Main. "system" follows the Windows UI culture: a zh-* culture means Chinese,
// anything else English. Changing the setting applies at the next start, like the graphics
// processor choice on the same settings page.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace MacDock
{
    static class Lang
    {
        public const string SystemValue = "system";
        public const string EnglishValue = "en";
        public const string ChineseValue = "zh-CN";

        static bool ready;
        static bool chinese;
        static string setting = SystemValue;
        static Dictionary<string, string> map;

        static string FilePath { get { return AppPaths.Setting("language.txt"); } }

        public static void Init() { Ensure(); }

        public static bool Chinese { get { Ensure(); return chinese; } }

        static void Ensure()
        {
            if (ready) return;
            ready = true;
            try
            {
                if (File.Exists(FilePath))
                {
                    string v = File.ReadAllText(FilePath).Trim();
                    if (v == EnglishValue || v == ChineseValue || v == SystemValue) setting = v;
                }
            }
            catch { }
            string resolved = setting;
            if (resolved == SystemValue)
            {
                string ui = CultureInfo.CurrentUICulture.Name;
                resolved = ui != null && ui.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ? ChineseValue : EnglishValue;
            }
            chinese = resolved == ChineseValue;
            if (chinese) map = ZhMap.Build();
        }

        // The translated text for an English UI string, or the string itself when there is none.
        public static string T(string en)
        {
            if (en == null) return null;
            Ensure();
            if (!chinese || map == null) return en;
            string zh;
            return map.TryGetValue(en, out zh) && zh != null ? zh : en;
        }

        // Context-keyed variant for homographs: the dictionary is keyed by contextKey (e.g.
        // "glass:Clear"), while English mode (and a missing entry) still shows en itself.
        // Use where one English word needs a different translation than its plain T() entry
        // (the glass style "Clear" = 透明, not the Clear button's 清除; weather "Clear" = 晴).
        public static string TC(string contextKey, string en)
        {
            if (en == null) return null;
            Ensure();
            if (!chinese || map == null) return en;
            string zh;
            return map.TryGetValue(contextKey, out zh) && zh != null ? zh : en;
        }

        // Settings > General picker: 0 = System default, 1 = English, 2 = Simplified Chinese.
        public static int Index
        {
            get { Ensure(); return setting == EnglishValue ? 1 : setting == ChineseValue ? 2 : 0; }
        }

        public static bool Set(int index)
        {
            string v = index == 1 ? EnglishValue : index == 2 ? ChineseValue : SystemValue;
            try
            {
                Directory.CreateDirectory(AppPaths.DataDir);
                File.WriteAllText(FilePath, v);
                setting = v; // the picker reads this back at once; the UI language itself changes at restart
                return true;
            }
            catch { return false; }
        }
    }
}
