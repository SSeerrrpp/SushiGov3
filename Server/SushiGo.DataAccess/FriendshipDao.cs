using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SushiGo.DataAccess.Entities;
using SushiGo.DataAccess.Models;
using SushiGo.Domain;

namespace SushiGo.DataAccess
{
    public class FriendshipDao
    {
        private static readonly Expression<Func<Profile, PlayerSummary>> playerSummaryProjection =
            profile => new PlayerSummary
            {
                ProfileId = profile.ProfileId,
                Username = profile.Username,
                FavoriteColor = profile.FavoriteColor,
                AvatarId = profile.AvatarId
            };

        public List<PlayerSummary> FindFriends(int profileId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => context.Friendships.Any(friendship =>
                        friendship.Status == FriendshipStatus.Accepted
                        && ((friendship.RequesterId == profileId && friendship.ReceiverId == profile.ProfileId)
                            || (friendship.ReceiverId == profileId && friendship.RequesterId == profile.ProfileId))))
                    .OrderBy(profile => profile.Username)
                    .Select(playerSummaryProjection)
                    .ToList();
            }
        }

        public List<PlayerSummary> FindFriendRequests(int profileId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => !profile.Account.IsDeactivated
                        && context.Friendships.Any(friendship =>
                            friendship.Status == FriendshipStatus.Pending
                            && friendship.RequesterId == profile.ProfileId
                            && friendship.ReceiverId == profileId))
                    .OrderBy(profile => profile.Username)
                    .Select(playerSummaryProjection)
                    .ToList();
            }
        }

        public List<PlayerSummary> FindPlayers(int profileId, string username, int maxResults)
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
                    .Select(playerSummaryProjection)
                    .ToList();
            }
        }

        public Friendship FindFriendship(int profileId, int otherProfileId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Friendships.FirstOrDefault(friendship =>
                    (friendship.RequesterId == profileId && friendship.ReceiverId == otherProfileId)
                    || (friendship.RequesterId == otherProfileId && friendship.ReceiverId == profileId));
            }
        }

        public void CreateRequest(int requesterId, int receiverId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                context.Friendships.Add(new Friendship
                {
                    RequesterId = requesterId,
                    ReceiverId = receiverId,
                    Status = FriendshipStatus.Pending
                });
                context.SaveChanges();
            }
        }

        public void AcceptRequest(int friendshipId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Friendship friendship = context.Friendships.Find(friendshipId);
                friendship.Status = FriendshipStatus.Accepted;
                friendship.RespondedAt = DateTime.UtcNow;
                context.SaveChanges();
            }
        }

        public void DeleteFriendship(int friendshipId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Friendship friendship = context.Friendships.Find(friendshipId);

                if (friendship != null)
                {
                    context.Friendships.Remove(friendship);
                    context.SaveChanges();
                }
            }
        }
    }
}