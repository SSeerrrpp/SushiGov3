using SushiGo.DataAccess.Entities;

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
    }
}
