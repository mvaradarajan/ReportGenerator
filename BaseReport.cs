namespace RingInfoTech.ReportProcessor
{
    public abstract class BaseReport
    {
        public abstract void LoadReport();
        public abstract void SetReportParameters();
        public abstract void SetReportDataSource();
        public abstract void ViewReport();


    }
}
