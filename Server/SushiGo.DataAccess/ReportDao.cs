using System.Linq;
using SushiGo.DataAccess.Entities;
using SushiGo.Domain;

namespace SushiGo.DataAccess
{
    public class ReportDao
    {
        public bool HasReported(int reporterId, int reportedId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Reports.Any(report =>
                    report.ReporterId == reporterId && report.ReportedId == reportedId);
            }
        }

        public void CreateReport(int reporterId, int reportedId, ReportReason reason)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                context.Reports.Add(new Report
                {
                    ReporterId = reporterId,
                    ReportedId = reportedId,
                    Reason = reason
                });
                context.SaveChanges();
            }
        }

        public int CountReports(int reportedId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.Reports.Count(report => report.ReportedId == reportedId);
            }
        }
    }
}
