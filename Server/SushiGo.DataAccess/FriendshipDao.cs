using System.Collections.Generic;
using System.Linq;
using SushiGo.DataAccess.Entities;

namespace SushiGo.DataAccess
{
    public class FriendshipDao
    {
        public List<FriendSummary> FindFriends(int profileId)
        {
            using(SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => context.Friendships.Any(friendship=>
                    friendship.Status == Entities.FriendshipStatus.Accepted
                    &&((friendship.RequesterId == profileId && friendship.ReceiverId == profile.ProfileId)
                    || (friendship.ReceiverId == profileId && friendship.RequesterId == profile.ProfileId))))
                    .OrderBy(profile => profile.Username)
                    .Select(profile => new FriendSummary
                    {
                        Username = profile.Username,
                        FavoriteColor = profile.FavoriteColor,
                        Avatar = context.ProfilePictures
                            .Where(profilePicture => profilePicture.ProfileId == profile.ProfileId)
                            .Select(profilePicture => profilePicture.ImageData)
                            .FirstOrDefault()
                    })
                    .ToList();
            }
        }

        public List<FoundPlayerSummary> FindPlayers(int profileId, string username, int maxResults)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => profile.ProfileId != profileId
                        && !profile.Account.IsDeactivated
                        && profile.Account.IsVerified
                        && profile.Username.Contains(username))
                    .OrderBy(profile => profile.Username)
                    .Take(maxResults)
                    .Select(profile => new FoundPlayerSummary
                    {
                        Username = profile.Username,
                        FavoriteColor = profile.FavoriteColor,
                        IsFriend = context.Friendships.Any(friendship =>
                            friendship.Status == FriendshipStatus.Accepted
                            && ((friendship.RequesterId == profileId && friendship.ReceiverId == profile.ProfileId)
                                || (friendship.ReceiverId == profileId && friendship.RequesterId == profile.ProfileId)))
                    })
                    .ToList();
            }
        }
    }
}
