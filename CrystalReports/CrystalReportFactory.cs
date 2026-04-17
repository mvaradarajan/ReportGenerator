using System;

namespace RingInfoTech.ReportProcessor.CrystalReports
{
    public class CrystalReportFactory : BaseReportFactory
    {
        public override BaseReport CreateReport(string reportType)
        {
            switch (reportType)
            {
                case "Usage":
                    return new UsageCrystalReport();
                // Add more cases here for different report types
                default:
                    throw new ArgumentException("Invalid report type", nameof(reportType));
            }
        }
    }
}