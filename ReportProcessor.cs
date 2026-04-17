namespace RingInfoTech.ReportProcessor
{
    public abstract class ReportProcessor
    {
        public BaseReport Report { get; set; }
        public ReportProcessor()
        { }

        public void ProcessReport(string reportName)
        {
            Report = CreateReport(reportName);
            Report.LoadReport();
            Report.SetReportParameters();
            Report.SetReportDataSource();
            Report.ViewReport();
        }

        public abstract BaseReport CreateReport(string reportName);


    }
}
