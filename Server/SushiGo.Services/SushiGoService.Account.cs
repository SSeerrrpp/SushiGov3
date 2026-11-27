using System;
using System.Data.Entity.Core;
using System.ServiceModel;
using System.ServiceModel.Channels;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Models;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Accounts;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IAccountService
    {
        private const string UnknownIpAddress = "unknown";

        private readonly AccountDao accountDao = new AccountDao();
        private readonly AccountVerifier accountVerifier = new AccountVerifier();

        public LogInResult LogIn(string identifier, string password)
        {
            try
            {
                return TryLogIn(identifier, password);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while logging in", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while logging in", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private LogInResult TryLogIn(string identifier, string password)
        {
            AccountCredentials credentials = FindAccountCredentials(identifier);
            LogInStatus status = CheckLogIn(credentials, password);

            return status == LogInStatus.Success
                ? StartSession(credentials)
                : new LogInResult { Status = status };
        }

        private static LogInStatus CheckLogIn(AccountCredentials credentials, string password)
        {
            if (credentials == null || string.IsNullOrEmpty(password))
            {
                return LogInStatus.InvalidCredentials;
            }

            string ipAddress = GetCallerIpAddress();

            if (LogInAttemptRegistry.IsLocked(credentials.AccountId, ipAddress, DateTime.UtcNow))
            {
                return LogInStatus.TooManyAttempts;
            }

            if (!PasswordHasher.IsPasswordMatch(password, credentials.PasswordHash))
            {
                LogInAttemptRegistry.RecordFailure(credentials.AccountId, ipAddress, DateTime.UtcNow);
                return LogInStatus.InvalidCredentials;
            }

            LogInAttemptRegistry.RecordSuccess(credentials.AccountId, ipAddress);

            if (credentials.IsDeactivated)
            {
                return LogInStatus.AccountDeactivated;
            }

            return credentials.IsVerified ? LogInStatus.Success : LogInStatus.AccountNotVerified;
        }

        private static string GetCallerIpAddress()
        {
            MessageProperties properties = OperationContext.Current.IncomingMessageProperties;

            return properties.TryGetValue(RemoteEndpointMessageProperty.Name, out object property)
                ? ((RemoteEndpointMessageProperty)property).Address
                : UnknownIpAddress;
        }

        private static LogInResult StartSession(AccountCredentials credentials)
        {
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
            bool isCodeSent = accountVerifier.SendNewCode(accountId, email);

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
            try
            {
                return TryVerifyAccount(identifier, code);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while verifying an account", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while verifying an account", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private VerificationStatus TryVerifyAccount(string identifier, string code)
        {
            VerificationStatus status = VerificationStatus.InvalidCode;
            AccountCredentials credentials = FindAccountCredentials(identifier);

            if (credentials != null && credentials.IsVerified)
            {
                status = VerificationStatus.Success;
            }
            else if (credentials != null && code != null)
            {
                status = accountVerifier.CheckCode(credentials.AccountId, code.Trim());
            }

            return status;
        }

        public ResendVerificationCodeStatus ResendVerificationCode(string identifier)
        {
            try
            {
                return TryResendVerificationCode(identifier);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while resending a verification code", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while resending a verification code", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private ResendVerificationCodeStatus TryResendVerificationCode(string identifier)
        {
            AccountCredentials credentials = FindAccountCredentials(identifier);

            return credentials == null || credentials.IsVerified
                ? ResendVerificationCodeStatus.Sent
                : accountVerifier.ResendCode(credentials.AccountId, credentials.Email);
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
    }
}