namespace RingInfoTech.ReportProcessor
{
    public abstract class BaseReportFactory
    {
        public abstract BaseReport CreateReport(string reportType);
    }
}