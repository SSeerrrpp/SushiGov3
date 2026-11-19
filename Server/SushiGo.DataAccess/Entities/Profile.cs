using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SushiGo.DataAccess.Entities
{
    [Table("Profile")]
    public class Profile
    {
        [Key]
        [Column("id")]
        public int ProfileId { get; set; }

        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("fav_color")]
        public string FavoriteColor { get; set; }

        [Column("avatar_id")]
        public byte AvatarId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(AccountId))]
        public virtual Account Account { get; set; }
    }
}