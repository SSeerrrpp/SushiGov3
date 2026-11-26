using System.Globalization;
using System.Net;
using System.Net.Mail;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Settings;

namespace SushiGo.Services.Notifications
{
    public class SmtpEmailSender : IEmailSender
    {
        private const int SendTimeoutMilliseconds = 10000;
        private const string VerificationSubject = "Sushi Go! - Código de verificación / Verification Code";

        private const string VerificationBodyTemplate =
            "Tu código de verificación es: {0}\nVence en {1} minutos. \n\n"
            + "Your verification code is: {0}\nIt expires in {1} minutes.";

        public void SendVerificationCode(string email, string code)
        {
            string body = string.Format(
                CultureInfo.InvariantCulture,
                VerificationBodyTemplate,
                code,
                VerificationRules.CodeLifetimeMinutes);

            using (MailMessage message = new MailMessage(
                EmailSettings.SenderAddress,
                email,
                VerificationSubject,
                body))
            {
                using (SmtpClient client = new SmtpClient(EmailSettings.Host, EmailSettings.Port))
                {
                    client.EnableSsl = true;
                    client.Timeout = SendTimeoutMilliseconds;
                    client.Credentials = new NetworkCredential(
                        EmailSettings.SenderAddress,
                        EmailSettings.SenderPassword);
                    client.Send(message);
                }
            }
        }
    }
}
