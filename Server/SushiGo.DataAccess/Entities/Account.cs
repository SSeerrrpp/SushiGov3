using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SushiGo.DataAccess.Entities
{
    [Table("Account")]
    public class Account
    {
        [Key]
        [Column("id")]
        public int AccountId { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("password_hash")]
        public string PasswordHash { get; set; }

        [Column("is_deactivated")]
        public bool IsDeactivated { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("last_login_at")]
        public DateTime? LastLoginAt { get; set; }

        [Column("is_verified")]
        public bool IsVerified { get; set; }
    }
}