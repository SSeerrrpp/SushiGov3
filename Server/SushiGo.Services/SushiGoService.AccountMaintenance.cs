using System.Collections.Generic;
using System.Linq;
using SushiGo.DataAccess;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IAccountMaintenanceService
    {
        private readonly AccountMaintenanceDao accountMaintenanceDao = new AccountMaintenanceDao();

        public List<RegisteredAccount> GetRegisteredAccounts()
        {
            return accountMaintenanceDao.GetAccounts()
                .Select(account => new RegisteredAccount
                {
                    AccountId = account.AccountId,
                    Username = account.Username,
                    Email = account.Email,
                    CreatedAt = account.CreatedAt
                })
                .ToList();
        }

        public void DeleteAccount(int accountId)
        {
            accountMaintenanceDao.DeleteAccount(accountId);
        }
    }
}
