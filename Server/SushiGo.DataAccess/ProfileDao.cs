using System.Linq;
using SushiGo.DataAccess.Entities;
using SushiGo.DataAccess.Models;

namespace SushiGo.DataAccess
{
    public class ProfileDao
    {
        public void UpdateFavoriteColor(int profileId, string favoriteColor)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Profile profile = context.Profiles.Find(profileId);
                profile.FavoriteColor = favoriteColor;
                context.SaveChanges();
            }
        }

        public void UpdateAvatar(int profileId, byte avatarId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                Profile profile = context.Profiles.Find(profileId);
                profile.AvatarId = avatarId;
                context.SaveChanges();
            }
        }

        public PlayerSummary FindPlayerProfile(string username)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Profiles
                    .Where(profile => profile.Username == username
                        && !profile.Account.IsDeactivated
                        && profile.Account.IsVerified)
                    .Select(profile => new PlayerSummary
                    {
                        ProfileId = profile.ProfileId,
                        Username = profile.Username,
                        FavoriteColor = profile.FavoriteColor,
                        AvatarId = profile.AvatarId
                    })
                    .FirstOrDefault();
            }
        }
    }
}
