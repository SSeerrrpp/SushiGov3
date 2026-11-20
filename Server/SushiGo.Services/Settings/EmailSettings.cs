
using System.Configuration;
using System.Globalization;

namespace SushiGo.Services.Settings
{
    public static class EmailSettings
    {
        public static string Host => ConfigurationManager.AppSettings["MailHost"];

        public static int Port => 
            int.Parse(ConfigurationManager.AppSettings["MailPort"], CultureInfo.InvariantCulture);

        public static string SenderAddress => ConfigurationManager.AppSettings["MailSenderAddress"];

        public static string SenderPassword => ConfigurationManager.AppSettings["MailSenderPassword"];
    }
}
