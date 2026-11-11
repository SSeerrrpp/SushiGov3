using System.Linq;
using SushiGo.DataAccess.Entities;

namespace SushiGo.DataAccess
{
    public class AccountDao
    {
        private const string DefaultFavoriteColor = "#2A9D8F";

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
                        PasswordHash = profile.Account.PasswordHash,
                        IsDeactivated = profile.Account.IsDeactivated
                    })
                    .FirstOrDefault();
            }
        }

        public AccountSummary FindAccountSummary(int accountId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => profile.AccountId == accountId)
                    .Select(profile => new AccountSummary
                    {
                        Email = profile.Account.Email,
                        Username = profile.Username,
                        FavoriteColor = profile.FavoriteColor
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
                    FavoriteColor = DefaultFavoriteColor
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
