using System.Collections.Generic;
using System.Linq;
using SushiGo.DataAccess;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IAccountMaintenanceService
    {
        private readonly DebugAccountDao debugAccountDao = new DebugAccountDao();

        public List<RegisteredAccount> GetRegisteredAccounts()
        {
            return debugAccountDao.GetAccounts()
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
            debugAccountDao.DeleteAccount(accountId);
        }
    }
}
