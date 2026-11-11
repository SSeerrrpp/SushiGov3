using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SushiGo.DataAccess.Entities
{
    [Table("ProfilePicture")]
    public class ProfilePicture
    {
        [Key]
        [Column("profile_id")]
        public int ProfileId { get; set; }

        [Column("image_data")]
        public byte[] ImageData { get; set; }
    }
}
