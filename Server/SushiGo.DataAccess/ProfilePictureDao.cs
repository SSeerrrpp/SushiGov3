using System.Linq;

namespace SushiGo.DataAccess
{
    public class ProfilePictureDao
    {
        public byte[] GetImage(int profileId)
        {
            using(SushiGoContext context = new SushiGoContext())
            {
                return context.ProfilePictures
                    .Where(profilePicture => profilePicture.ProfileId == profileId)
                    .Select(profilePicture => profilePicture.ImageData)
                    .FirstOrDefault();
            }
        }
    }
}
