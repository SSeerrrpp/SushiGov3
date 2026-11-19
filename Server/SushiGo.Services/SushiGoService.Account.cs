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

            if (credentials == null || !PasswordHasher.PasswordMatches(password, credentials.PasswordHash))
            {
                return new LogInResult { Status = LogInStatus.InvalidCredentials };
            }

            if (credentials.IsDeactivated)
            {
                return new LogInResult { Status = LogInStatus.AccountDeactivated };
            }

            LoggedInPlayer player = new LoggedInPlayer(
                credentials.ProfileId,
                credentials.Username,
                credentials.FavoriteColor,
                credentials.AvatarId);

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
            if (accountDao.FindCredentials(username) != null)
            {
                return RegistrationStatus.UsernameTaken;
            }

            if (accountDao.FindCredentials(email) != null)
            {
                return RegistrationStatus.EmailTaken;
            }

            if (!RegistrationValidator.IsValidPassword(password))
            {
                return RegistrationStatus.InvalidPassword;
            }

            if (!RegistrationValidator.IsValidUsername(username))
            {
                return RegistrationStatus.InvalidUsername;
            }

            if (!RegistrationValidator.IsValidEmail(email))
            {
                return RegistrationStatus.InvalidEmail;
            }

            string passwordHash = PasswordHasher.HashPassword(password);

            NewAccount newAccount = new NewAccount();

            newAccount.Username = username.Trim();
            newAccount.Email = email.Trim();
            newAccount.PasswordHash = passwordHash;

            accountDao.CreateAccount(newAccount);
            return RegistrationStatus.Success;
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