using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SushiGo.DataAccess.Entities
{
    [Table("VerificationCode")]
    public class VerificationCode
    {
        [Key]
        [Column("id")]
        public int VerificationCodeId { get; set; }

        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("purpose")]
        public VerificationPurpose Purpose { get; set; }

        [Column("code")]
        public string Code { get; set; }

        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }

        [Column("failed_attempts")]
        public int FailedAttempts { get; set; }
    }
}
