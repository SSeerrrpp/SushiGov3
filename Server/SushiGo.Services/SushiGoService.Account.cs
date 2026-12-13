using System;
using System.Data;
using System.ServiceModel;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Models;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Accounts;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IAccountService
    {
        private static readonly RegistrationLimiter registrationLimiter = new RegistrationLimiter(
            AccountRules.MaxRegistrationsPerIpAddress,
            TimeSpan.FromHours(AccountRules.RegistrationWindowHours));

        private static readonly RegistrationLimiter guestLogInLimiter = new RegistrationLimiter(
            AccountRules.MaxGuestLogInsPerIpAddress,
            TimeSpan.FromMinutes(AccountRules.GuestLogInWindowMinutes));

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
            catch (DataException ex)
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

            string ipAddress = CallerAddress.GetIpAddress();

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

        private static LogInResult StartSession(AccountCredentials credentials)
        {
            Player player = new Player(
                credentials.ProfileId,
                credentials.Username,
                credentials.FavoriteColor,
                credentials.AvatarId);

            return RegisterSession(player);
        }

        public LogInResult LogInAsGuest()
        {
            try
            {
                string ipAddress = CallerAddress.GetIpAddress();
                LogInResult result;

                if (guestLogInLimiter.TryRecordRegistration(ipAddress, DateTime.UtcNow))
                {
                    result = RegisterSession(GuestFactory.CreateGuest());
                }
                else
                {
                    logger.Warn($"Rejected a guest log in from {ipAddress}");
                    result = new LogInResult { Status = LogInStatus.TooManyAttempts };
                }

                return result;
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while logging in as guest", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private static LogInResult RegisterSession(Player player)
        {
            logger.Info($"Profile {player.ProfileId} logged in");

            return new LogInResult
            {
                Status = LogInStatus.Success,
                SessionToken = SessionRegistry.Register(player),
                Username = player.Username,
                FavoriteColor = player.FavoriteColor,
                AvatarId = player.AvatarId
            };
        }

        public RegistrationStatus Register(string username, string email, string password)
        {
            try
            {
                return TryRegister(username, email, password);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (DataException ex)
            {
                logger.Error("Database unavailable while registering an account", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while registering an account", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private RegistrationStatus TryRegister(string username, string email, string password)
        {
            string trimmedUsername = username?.Trim();
            string trimmedEmail = email?.Trim();

            accountDao.DeleteExpiredUnverifiedAccounts(
                DateTime.UtcNow.AddHours(-VerificationRules.UnverifiedAccountLifetimeHours));
            RegistrationStatus status = CheckNewAccount(trimmedUsername, trimmedEmail, password);

            if (status != RegistrationStatus.Success)
            {
                return status;
            }

            if (!registrationLimiter.TryRecordRegistration(CallerAddress.GetIpAddress(), DateTime.UtcNow))
            {
                return RegistrationStatus.TooManyRegistrations;
            }

            return CreateUnverifiedAccount(trimmedUsername, trimmedEmail, password);
        }

        private RegistrationStatus CheckNewAccount(string username, string email, string password)
        {
            if (!AccountValidator.IsValidUsername(username))
            {
                return RegistrationStatus.InvalidUsername;
            }

            if (!AccountValidator.IsValidEmail(email))
            {
                return RegistrationStatus.InvalidEmail;
            }

            if (!AccountValidator.IsValidPassword(password))
            {
                return RegistrationStatus.InvalidPassword;
            }

            if (AccountValidator.IsGuestUsername(username) ||
                accountDao.FindCredentials(username) != null)
            {
                return RegistrationStatus.UsernameTaken;
            }

            return accountDao.FindCredentials(email) != null
                ? RegistrationStatus.EmailTaken
                : RegistrationStatus.Success;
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
            Player player = GetRegisteredPlayer(sessionToken);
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
            catch (DataException ex)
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
            catch (DataException ex)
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