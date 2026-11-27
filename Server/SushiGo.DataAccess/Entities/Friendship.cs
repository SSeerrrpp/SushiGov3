using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SushiGo.Domain;

namespace SushiGo.DataAccess.Entities
{
    [Table("Friendship")]
    public class Friendship
    {
        [Key]
        [Column("id")]
        public int FriendshipId { get; set; }

        [Column("requester_id")]
        public int RequesterId { get; set; }

        [Column("receiver_id")]
        public int ReceiverId { get; set; }

        [Column("status")]
        public FriendshipStatus Status { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("requested_at")]
        public DateTime RequestedAt { get; set; }

        [Column("responded_at")]
        public DateTime? RespondedAt { get; set; }
    }
}
