using System;

namespace RingInfoTech.ReportProcessor.RDLCReports
{
    public class RDLReportFactory : BaseReportFactory
    {
        public override BaseReport CreateReport(string reportType)
        {
            switch (reportType)
            {
                case "Usage":
                    return new UsageRDLCReport();
                // Add more cases here for different report types
                default:
                    throw new ArgumentException("Invalid report type", nameof(reportType));
            }
        }
    }
}