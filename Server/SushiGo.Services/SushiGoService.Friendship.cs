using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SushiGo.Services
{
    public partial class SushiGoService : IFriendshipService
    {
        private readonly FriendshipDao friendshipDao = new FriendshipDao();
        public List<Friend> GetFriends(Guid sessionToken)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);
            List<FriendSummary> summaries = friendshipDao.FindFriends(player.ProfileId);

                return summaries
                .Select(summary => new Friend
                {
                    Username = summary.Username,
                    FavoriteColor = summary.FavoriteColor,
                    Avatar = summary.Avatar
                }).ToList();
        }
    }
}
