using System.Globalization;

namespace Jigglr.Core
{
    /// <summary>Eenvoudige vertaling: elke tekst staat direct in het Engels en Nederlands in de code.</summary>
    public static class L
    {
        public static bool Dutch { get; private set; } = DetectSystemDutch();

        public static bool DetectSystemDutch() => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "nl";

        public static void Apply(AppLanguage lang) =>
            Dutch = lang switch
            {
                AppLanguage.Dutch => true,
                AppLanguage.English => false,
                _ => DetectSystemDutch(),
            };

        /// <summary>Kies de tekst in de taal van de app.</summary>
        public static string T(string en, string nl) => Dutch ? nl : en;
    }
}
