using System;

namespace ReportSystem
{
    public class CSVReport : IReport
    {
        public void GetReportData()
        {
            Console.WriteLine("Получение данных для CSV отчета");
        }

        public void GenerateContent()
        {
            Console.WriteLine("Формирование табличных данных CSV");
        }

        public void Export()
        {
            Console.WriteLine("Экспорт отчета в формате CSV");
        }
    }
}
