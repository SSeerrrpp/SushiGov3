using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.DataAccess.Entities;
using SushiGo.DataAccess.Models;

namespace SushiGo.DataAccess
{
    public class AccountDao
    {
        private const string DefaultFavoriteColor = "#2A9D8F";

        private const byte DefaultAvatarId = 1;

        public AccountCredentials FindCredentials(string identifier)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => profile.Username == identifier || profile.Account.Email == identifier)
                    .Select(profile => new AccountCredentials
                    {
                        AccountId = profile.AccountId,
                        ProfileId = profile.ProfileId,
                        Username = profile.Username,
                        FavoriteColor = profile.FavoriteColor,
                        AvatarId = profile.AvatarId,
                        PasswordHash = profile.Account.PasswordHash,
                        IsDeactivated = profile.Account.IsDeactivated,
                        Email = profile.Account.Email,
                        IsVerified = profile.Account.IsVerified
                    })
                    .FirstOrDefault();
            }
        }

        public AccountSummary FindAccountSummary(int profileId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => profile.ProfileId == profileId)
                    .Select(profile => new AccountSummary
                    {
                        Email = profile.Account.Email,
                        Username = profile.Username,
                        FavoriteColor = profile.FavoriteColor,
                        AvatarId = profile.AvatarId
                    })
                    .FirstOrDefault();
            }
        }

        public int CreateAccount(NewAccount newAccount)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Account account = new Account
                {
                    Email = newAccount.Email,
                    PasswordHash = newAccount.PasswordHash
                };

                Profile profile = new Profile
                {
                    Account = account,
                    Username = newAccount.Username,
                    FavoriteColor = DefaultFavoriteColor,
                    AvatarId = DefaultAvatarId
                };

                ProfileStats profileStats = new ProfileStats
                {
                    Profile = profile
                };

                context.ProfileStats.Add(profileStats);
                context.SaveChanges();

                return account.AccountId;
            }
        }

        public void DeleteExpiredUnverifiedAccounts(DateTime createdBefore)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                List<Profile> expiredProfiles = context.Profiles
                    .Where(profile => !profile.Account.IsVerified && profile.Account.CreatedAt < createdBefore)
                    .ToList();
                List<int> accountIds = expiredProfiles.Select(profile => profile.AccountId).ToList();
                List<int> profileIds = expiredProfiles.Select(profile => profile.ProfileId).ToList();

                context.VerificationCodes.RemoveRange(
                    context.VerificationCodes.Where(code => accountIds.Contains(code.AccountId)));
                context.SaveChanges();

                context.ProfileStats.RemoveRange(
                    context.ProfileStats.Where(stats => profileIds.Contains(stats.ProfileId)));
                context.Profiles.RemoveRange(expiredProfiles);
                context.Accounts.RemoveRange(
                    context.Accounts.Where(account => accountIds.Contains(account.AccountId)));
                context.SaveChanges();
            }
        }

        public void DeactivateAccount(int profileId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Account account = context.Profiles
                    .Where(profile => profile.ProfileId == profileId)
                    .Select(profile => profile.Account)
                    .First();
                account.IsDeactivated = true;
                context.SaveChanges();
            }
        }
    }
}
