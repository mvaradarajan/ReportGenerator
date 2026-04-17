```mermaid
classDiagram
    class BaseReport {
        <<abstract>>
        +void LoadReport()
        +void SetReportParameters()
        +void SetReportDataSource()
        +void ViewReport()
    }

    class ReportProcessor {
        <<abstract>>
        +BaseReport Report
        +void ProcessReport(string reportName)
        +abstract BaseReport CreateReport(string reportName)
    }

    class CrystalReportProcessor {
        +override BaseReport CreateReport(string reportName)
    }

    class RDLCReportProcessor {
        +override BaseReport CreateReport(string reportName)
    }

    class BaseReportFactory {
        <<abstract>>
        +BaseReport CreateReport(string reportType)
    }

 

    

    class UsageRDLCReport {
        +void LoadReport()
        +void SetReportParameters()
        +void SetReportDataSource()
        +void ViewReport()
    }

    class ReportGenerator {
        +void ProcessReport(string ReportName)
    }

    ReportProcessor o-- BaseReport : "report"
    ReportProcessor <|-- CrystalReportProcessor
    ReportProcessor <|-- RDLCReportProcessor

    BaseReport <|-- UsageCrystalReport
    BaseReport <|-- UsageRDLCReport

    CrystalReportProcessor ..> BaseReportFactory : "uses"
    RDLCReportProcessor ..> BaseReportFactory : "uses"

    
    BaseReportFactory ..> UsageRDLCReport : "creates"

    ReportGenerator ..> ReportProcessor : "creates/uses"
```