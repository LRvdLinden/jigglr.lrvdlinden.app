using System.Reflection;

namespace Jigglr.Core
{
    public static class AppInfo
    {
        public const string Name = "Jigglr";
        public const string Id = "app.lrvdlinden.jigglr";
        public const string Website = "https://jigglr.lrvdlinden.app";
        public const string Privacy = "https://jigglr.lrvdlinden.app/privacy/";
        public const string Support = "https://jigglr.lrvdlinden.app/support/";
        public const string SupportEmail = "hallo@pixelforges.nl";
        public const string Donate = "https://lrvdlinden.app/donate";
        public const string MoreApps = "https://lrvdlinden.app";
        public const string DownloadFile = "https://jigglr.lrvdlinden.app/download/Jigglr.exe";

        public static string WebsiteLocalized => L.Dutch ? Website + "/" : Website + "/en/";
        public static string PrivacyLocalized => L.Dutch ? Privacy : Website + "/en/privacy/";
        public static string DownloadLocalized => L.Dutch ? Website + "/#download" : Website + "/en/#download";
        public static string SupportLocalized => L.Dutch ? Support : Website + "/en/support/";

        public static string Version
        {
            get
            {
                var v = Assembly.GetExecutingAssembly().GetName().Version;
                return v == null ? "1.0.0" : $"{v.Major}.{v.Minor}.{v.Build}";
            }
        }
    }
}
