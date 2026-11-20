namespace SushiGo.Services.Notifications
{
    public interface IEmailSender
    {
        void SendVerificationCode(string email, string code);
    }
}
