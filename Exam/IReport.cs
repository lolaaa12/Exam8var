namespace ReportSystem
{
    public interface IReport
    {
        void GetReportData();
        void GenerateContent();
        void Export();
    }
}

