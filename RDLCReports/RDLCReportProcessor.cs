using System;
namespace RingInfoTech.ReportProcessor.RDLCReports
{
    public class RDLCReportProcessor : ReportProcessor
    {
        public BaseReportFactory ReportFactory { get; }

        public RDLCReportProcessor() : this(new RDLReportFactory())
        {
        }

        public RDLCReportProcessor(BaseReportFactory reportFactory)
        {
            ReportFactory = reportFactory ?? throw new ArgumentNullException(nameof(reportFactory));
        }

        public override BaseReport CreateReport(string reportName)
        {
            return ReportFactory.CreateReport(reportName);
        }
    }
}
