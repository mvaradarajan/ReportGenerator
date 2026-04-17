using System;

namespace RingInfoTech.ReportProcessor.CrystalReports
{
    public class CrystalReportProcessor : ReportProcessor
    {
        public BaseReportFactory ReportFactory { get; }

        public CrystalReportProcessor() : this(new CrystalReportFactory())
        {
        }

        public CrystalReportProcessor(BaseReportFactory reportFactory)
        {
            ReportFactory = reportFactory ?? throw new ArgumentNullException(nameof(reportFactory));
        }

        public override BaseReport CreateReport(string reportName)
        {
            return ReportFactory.CreateReport(reportName);
        }
    }
}
