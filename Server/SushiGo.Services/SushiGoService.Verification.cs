using System;
using System.Net.Mail;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Entities;
using SushiGo.Logic;
using SushiGo.Services.Contracts;
using SushiGo.Services.Notifications;


namespace SushiGo.Services
{
    public partial class SushiGoService
    {
        private readonly VerificationCodeDao verificationCodeDao = new VerificationCodeDao();
        private readonly IEmailSender emailSender = new SmtpEmailSender();

        public VerificationStatus VerifyAccount(string identifier, string code)
        {
            VerificationStatus status = VerificationStatus.InvalidCode;
            AccountCredentials credentials = FindAccountCredentials(identifier);

            if (credentials != null && credentials.IsVerified)
            {
                status = VerificationStatus.Success;
            }
            else if (credentials != null && code != null)
            {
                status = CheckVerificationCode(credentials.AccountId, code.Trim());
            }

            return status;
        }

        public bool ResendVerificationCode(string identifier)
        {
            bool isCodeSent = true;
            AccountCredentials credentials = FindAccountCredentials(identifier);

            if (credentials != null && !credentials.IsVerified)
            {
                isCodeSent = SendNewVerificationCode(credentials.AccountId, credentials.Email);
            }

            return isCodeSent;
        }

        private AccountCredentials FindAccountCredentials(string identifier)
        {
            AccountCredentials credentials = null;

            if (!string.IsNullOrWhiteSpace(identifier))
            {
                credentials = accountDao.FindCredentials(identifier.Trim());
            }

            return credentials;
        }

        private VerificationStatus CheckVerificationCode(int accountId, string code)
        {
            VerificationCode storedCode = verificationCodeDao.FindCode(
                accountId,
                VerificationPurpose.AccountVerification);
            VerificationStatus status;

            if (storedCode == null || storedCode.ExpiresAt < DateTime.UtcNow)
            {
                status = VerificationStatus.CodeExpired;
            }
            else if (storedCode.FailedAttempts >= VerificationRules.MaxFailedAttempts)
            {
                status = VerificationStatus.TooManyAttempts;
            }
            else if (storedCode.Code == code)
            {
                verificationCodeDao.MarkAccountAsVerified(accountId, storedCode.VerificationCodeId);
                status = VerificationStatus.Success;
            }
            else
            {
                verificationCodeDao.AddFailedAttempt(storedCode.VerificationCodeId);
                status = VerificationStatus.InvalidCode;
            }

            return status;
        }

        private bool SendNewVerificationCode(int accountId, string email)
        {
            bool isCodeSent = false;
            VerificationCode newCode = new VerificationCode
            {
                AccountId = accountId,
                Purpose = VerificationPurpose.AccountVerification,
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
    }
}
