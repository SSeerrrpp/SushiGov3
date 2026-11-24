using System;
using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IAccountService
    {
        private readonly AccountDao accountDao = new AccountDao();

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

            LoggedInPlayer player = new LoggedInPlayer(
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

            if (!RegistrationValidator.IsValidUsername(trimmedUsername))
            {
                status = RegistrationStatus.InvalidUsername;
            }
            else if (!RegistrationValidator.IsValidEmail(trimmedEmail))
            {
                status = RegistrationStatus.InvalidEmail;
            }
            else if (!RegistrationValidator.IsValidPassword(password))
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
            LoggedInPlayer player = GetSessionPlayer(sessionToken);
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
    }
}