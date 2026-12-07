// One master switch for the island's internet features (dock.txt: allowInternet, off by default), with a switch for
// each feature under it. A feature goes online only when both are on. Other internet features should check
// NetCfg.Allowed too.

namespace MacDock
{
    static class NetCfg
    {
        public const string Key = "allowInternet";
        public const string Blocked = "Turn on internet features in Settings";
        public static bool Allowed { get { return SetCfg.GetBool(Key, false); } }
        static bool With(string key) { return Allowed && SetCfg.GetBool(key, false); }
        public static bool Weather { get { return With("island-weather-online"); } }
        public static bool Calc { get { return With("island-calc-online"); } }         // calculator currency and translate
        public static bool Translate { get { return With("island-online-translate"); } } // translate and currency card
        public static bool Calendar { get { return With("island-calendar-online"); } }  // calendar web links
    }

    sealed partial class SettingsForm
    {
        void InternetSettings()
        {
            Head(Lang.T("Internet features"));
            SetCard c = NewCard();
            NetToggle(c, Lang.T("Allow internet features"), NetCfg.Key);
            NetToggle(c, Lang.T("Fetch weather (uses internet)"), "island-weather-online");
            NetToggle(c, Lang.T("Calendar web links"), "island-calendar-online");
            NetToggle(c, Lang.T("Calculator currency and translation"), "island-calc-online");
            NetToggle(c, Lang.T("Translate and currency card"), "island-online-translate");
            NetToggle(c, Lang.T("Stocks and crypto watchlist"), "island-stocks");
            Field(c, Lang.T("Watchlist symbols (up to 3)"), SetCfg.Get("island-stock-symbols") ?? string.Join(", ", Watchlist.Symbols), null, false, v => SetCfg.Set("island-stock-symbols", v.Length == 0 ? null : v.Replace("=", ""), false));
            Note(Lang.T("Off by default; each also needs \"Allow internet features\"."));
        }

        void NetToggle(SetCard c, string label, string key)
        {
            Toggle(c, label, SetCfg.GetBool(key, false), v => { SetCfg.SetBool(key, v); WeatherFeed.Poke(); CalendarFeed.Poke(); });
        }
    }
}
