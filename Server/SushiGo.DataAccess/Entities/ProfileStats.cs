using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SushiGo.DataAccess.Entities
{
    [Table("ProfileStats")]
    public class ProfileStats
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("profile_id")]
        public int ProfileId { get; set; }

        [Column("games_played")]
        public int GamesPlayed { get; set; }

        [Column("games_won")]
        public int GamesWon { get; set; }

        [Column("total_points")]
        public int TotalPoints { get; set; }

        [Column("highest_score")]
        public int HighestScore { get; set; }

        [ForeignKey(nameof(ProfileId))]
        public virtual Profile Profile { get; set; }
    }
}
