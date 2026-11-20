using System.Globalization;
using System.Threading;

namespace SushiGo.Client.Localization
{
    public static class LanguageManager
    {
        private const string SpanishLanguageCode = "es";
        private const string EnglishLanguageCode = "en";

        public static void ToggleLanguage()
        {
            string currentCode = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            string nextCode = currentCode == SpanishLanguageCode ? EnglishLanguageCode : SpanishLanguageCode;
            CultureInfo nextCulture = new CultureInfo(nextCode);

            Thread.CurrentThread.CurrentUICulture = nextCulture;
            CultureInfo.DefaultThreadCurrentUICulture = nextCulture;
        }
    }
}
