using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SushiGo.Domain;

namespace SushiGo.DataAccess.Entities
{
    [Table("Room")]
    public class Room
    {
        [Key]
        [Column("id")]
        public int RoomId { get; set; }

        [Column("room_code")]
        public string RoomCode { get; set; }

        [Column("host_profile_id")]
        public int HostProfileId { get; set; }

        [Column("status")]
        public RoomStatus Status { get; set; }

        [Column("max_players")]
        public byte MaxPlayers { get; set; }

        [Column("total_rounds")]
        public byte TotalRounds { get; set; }

        [Column("turn_time_seconds")]
        public short TurnTimeSeconds { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("started_at")]
        public DateTime StartedAt { get; set; }

        [Column("finished_at")]
        public DateTime? FinishedAt { get; set; }

        [ForeignKey(nameof(HostProfileId))]
        public virtual Profile HostProfile { get; set; }
    }
}
