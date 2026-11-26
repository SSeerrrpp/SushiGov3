using System;
using System.Net.Mail;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Entities;
using SushiGo.DataAccess.Models;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Contracts;
using SushiGo.Services.Notifications;

namespace SushiGo.Services
{
    public partial class SushiGoService : IAccountService
    {
        private readonly AccountDao accountDao = new AccountDao();
        private readonly VerificationCodeDao verificationCodeDao = new VerificationCodeDao();
        private readonly IEmailSender emailSender = new SmtpEmailSender();

        public LogInResult LogIn(string identifier, string password)
        {
            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
            {
                return new LogInResult { Status = LogInStatus.InvalidCredentials };
            }

            AccountCredentials credentials = accountDao.FindCredentials(identifier.Trim());

            if (credentials == null || !PasswordHasher.IsPasswordMatch(password, credentials.PasswordHash))
            {
                return new LogInResult { Status = LogInStatus.InvalidCredentials };
            }

            if (credentials.IsDeactivated)
            {
                return new LogInResult { Status = LogInStatus.AccountDeactivated };
            }

            if (!credentials.IsVerified)
            {
                return new LogInResult { Status = LogInStatus.AccountNotVerified };
            }

            Player player = new Player(
                credentials.ProfileId,
                credentials.Username,
                credentials.FavoriteColor,
                credentials.AvatarId);

            logger.Info($"Profile {credentials.ProfileId} logged in");

            return new LogInResult
            {
                Status = LogInStatus.Success,
                SessionToken = SessionRegistry.Register(player),
                Username = credentials.Username,
                FavoriteColor = credentials.FavoriteColor,
                AvatarId = credentials.AvatarId
            };
        }

        public RegistrationStatus Register(string username, string email, string password)
        {
            string trimmedUsername = username?.Trim();
            string trimmedEmail = email?.Trim();
            RegistrationStatus status;

            accountDao.DeleteExpiredUnverifiedAccounts(
                DateTime.UtcNow.AddHours(-VerificationRules.UnverifiedAccountLifetimeHours));

            if (!AccountValidator.IsValidUsername(trimmedUsername))
            {
                status = RegistrationStatus.InvalidUsername;
            }
            else if (!AccountValidator.IsValidEmail(trimmedEmail))
            {
                status = RegistrationStatus.InvalidEmail;
            }
            else if (!AccountValidator.IsValidPassword(password))
            {
                status = RegistrationStatus.InvalidPassword;
            }
            else if (accountDao.FindCredentials(trimmedUsername) != null)
            {
                status = RegistrationStatus.UsernameTaken;
            }
            else if (accountDao.FindCredentials(trimmedEmail) != null)
            {
                status = RegistrationStatus.EmailTaken;
            }
            else
            {
                status = CreateUnverifiedAccount(trimmedUsername, trimmedEmail, password);
            }
            return status;
        }

        private RegistrationStatus CreateUnverifiedAccount(string username, string email, string password)
        {
            NewAccount newAccount = new NewAccount
            {
                Username = username,
                Email = email,
                PasswordHash = PasswordHasher.HashPassword(password)
            };

            int accountId = accountDao.CreateAccount(newAccount);
            bool isCodeSent = SendNewVerificationCode(accountId, email);

            return isCodeSent ? RegistrationStatus.Success : RegistrationStatus.VerificationEmailFailed;
        }

        public PlayerAccount GetAccount(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);
            AccountSummary summary = accountDao.FindAccountSummary(player.ProfileId);

            return new PlayerAccount
            {
                Email = summary.Email,
                Username = summary.Username,
                FavoriteColor = summary.FavoriteColor,
                AvatarId = summary.AvatarId,
                Statistics = FindStatistics(player.ProfileId)
            };
        }

        public void LogOut(Guid sessionToken)
        {
            SessionRegistry.Remove(sessionToken);
        }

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
            VerificationCode storedCode = verificationCodeDao.FindCode(accountId);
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