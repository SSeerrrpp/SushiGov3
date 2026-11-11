using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SushiGo.DataAccess
{
    public class AccountMaintenanceDao
    {
        private const string ProfilesOfAccountSql = "(SELECT id FROM Profile WHERE account_id = @accountId)";

        private const string DeleteAccountSql =
            "DELETE FROM ProfileStats WHERE profile_id IN " + ProfilesOfAccountSql + "; " +
            "DELETE FROM ProfilePicture WHERE profile_id IN " + ProfilesOfAccountSql + "; " +
            "DELETE FROM Friendship WHERE requester_id IN " + ProfilesOfAccountSql +
            " OR receiver_id IN " + ProfilesOfAccountSql + "; " +
            "DELETE FROM Profile WHERE account_id = @accountId; " +
            "DELETE FROM Account WHERE id = @accountId;";

        public List<RegisteredAccountSummary> GetAccounts()
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .OrderBy(profile => profile.AccountId)
                    .Select(profile => new RegisteredAccountSummary
                    {
                        AccountId = profile.AccountId,
                        Username = profile.Username,
                        Email = profile.Account.Email,
                        CreatedAt = profile.Account.CreatedAt
                    })
                    .ToList();
            }
        }

        public void DeleteAccount(int accountId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                context.Database.ExecuteSqlCommand(DeleteAccountSql, new SqlParameter("@accountId", accountId));
            }
        }
    }
}
