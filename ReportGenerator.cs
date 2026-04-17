using RingInfoTech.ReportProcessor.CrystalReports;
using RingInfoTech.ReportProcessor.RDLCReports;
using System;
using System.Collections.Generic;

namespace RingInfoTech.ReportProcessor
{
    public class ReportGenerator
    {
        public Dictionary<string, string> reportCollection { get; }
        public ReportGenerator()
        {
            reportCollection = new Dictionary<string, string>();
            reportCollection.Add("UsageReport", "CrystalReportProcessor");
            reportCollection.Add("Inventory", "RDLCReportProcessor");


        }
        public void ProcessReport(string ReportName)
        {
            if (reportCollection.ContainsKey(ReportName))
            {
                string processorType = reportCollection[ReportName];
                ReportProcessor processor = CreateProcessor(processorType);
                processor.ProcessReport(ReportName);
            }
            else
            {
                Console.WriteLine("Report not found.");
            }
        }

        private ReportProcessor CreateProcessor(string processorType)
        {
            switch (processorType)
            {
                case "CrystalReportProcessor":
                    return new CrystalReportProcessor();
                case "RDLCReportProcessor":
                    return new RDLCReportProcessor();
                default:
                    throw new ArgumentException("Invalid processor type.");
            }

        }
    }
}
