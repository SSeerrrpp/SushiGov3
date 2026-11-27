using System;
using System.Net.Mail;
using log4net;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Entities;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Contracts;
using SushiGo.Services.Notifications;

namespace SushiGo.Services.Accounts
{
    public class AccountVerifier
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(AccountVerifier));

        private readonly VerificationCodeDao verificationCodeDao = new VerificationCodeDao();
        private readonly IEmailSender emailSender = new SmtpEmailSender();

        public VerificationStatus CheckCode(int accountId, string code)
        {
            VerificationCode storedCode = verificationCodeDao.FindCode(accountId);

            if (storedCode == null || storedCode.ExpiresAt < DateTime.UtcNow)
            {
                return VerificationStatus.CodeExpired;
            }

            if (!verificationCodeDao.TryAddAttempt(storedCode.VerificationCodeId, VerificationRules.MaxFailedAttempts))
            {
                return VerificationStatus.TooManyAttempts;
            }

            if (storedCode.Code != code)
            {
                return VerificationStatus.InvalidCode;
            }

            verificationCodeDao.MarkAccountAsVerified(accountId, storedCode.VerificationCodeId);
            return VerificationStatus.Success;
        }

        public ResendVerificationCodeStatus ResendCode(int accountId, string email)
        {
            VerificationCode storedCode = verificationCodeDao.FindCode(accountId);

            if (storedCode != null && IsInCooldown(storedCode))
            {
                return ResendVerificationCodeStatus.TooSoon;
            }

            return SendNewCode(accountId, email)
                ? ResendVerificationCodeStatus.Sent
                : ResendVerificationCodeStatus.EmailFailed;
        }

        public bool SendNewCode(int accountId, string email)
        {
            bool isCodeSent = false;
            VerificationCode newCode = new VerificationCode
            {
                AccountId = accountId,
                Code = VerificationCodeGenerator.GenerateCode(),
                ExpiresAt = DateTime.UtcNow.AddMinutes(VerificationRules.CodeLifetimeMinutes)
            };

            verificationCodeDao.SaveCode(newCode);

            try
            {
                emailSender.SendVerificationCode(email, newCode.Code);
                isCodeSent = true;
            }
            catch (SmtpException ex)
            {
                logger.Error($"Could not send a verification code to account {accountId}", ex);
            }
            catch (InvalidOperationException ex)
            {
                logger.Error("Email settings are incomplete", ex);
            }
            catch (FormatException ex)
            {
                logger.Error($"Account {accountId} has an invalid email address", ex);
            }

            return isCodeSent;
        }

        private static bool IsInCooldown(VerificationCode storedCode)
        {
            DateTime sentAt = storedCode.ExpiresAt.AddMinutes(-VerificationRules.CodeLifetimeMinutes);

            return DateTime.UtcNow < sentAt.AddSeconds(VerificationRules.ResendCooldownSeconds);
        }
    }
}
