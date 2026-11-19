using System.Linq;
using SushiGo.DataAccess.Entities;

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
                        IsDeactivated = profile.Account.IsDeactivated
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

        public void CreateAccount(NewAccount newAccount)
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
            }
        }
    }
}
