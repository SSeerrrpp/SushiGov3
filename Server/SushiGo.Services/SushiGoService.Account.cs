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

            return new LogInResult
            {
                Status = LogInStatus.Success,
                SessionToken = Guid.NewGuid()
            };
        }

        public RegistrationStatus AttemptRegistration(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return RegistrationStatus.InvalidData;
            }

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
    }
}