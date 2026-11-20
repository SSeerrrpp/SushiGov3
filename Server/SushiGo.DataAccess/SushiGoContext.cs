using System.Data.Entity;
using SushiGo.DataAccess.Entities;

namespace SushiGo.DataAccess
{
    public class SushiGoContext : DbContext
    {
        static SushiGoContext()
        {
            Database.SetInitializer<SushiGoContext>(null);
        }

        public SushiGoContext()
            : base("name=SushiGoContext")
        {
        }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<Profile> Profiles { get; set; }

        public DbSet<ProfileStats> ProfileStats { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<ProfilePicture> ProfilePictures { get; set; }

        public DbSet<Friendship> Friendships { get; set; }
        
        public DbSet<VerificationCode> VerificationCodes { get; set; }
    }
}