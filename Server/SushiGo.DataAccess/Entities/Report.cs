using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SushiGo.Domain;

namespace SushiGo.DataAccess.Entities
{
    [Table("Report")]
    public class Report
    {
        [Key]
        [Column("id")]
        public int ReportId { get; set; }

        [Column("reporter_id")]
        public int ReporterId { get; set; }

        [Column("reported_id")]
        public int ReportedId { get; set; }

        [Column("reason")]
        public ReportReason Reason { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("reported_at")]
        public DateTime ReportedAt { get; set; }
    }
}
