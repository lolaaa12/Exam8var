using System;

namespace ReportSystem
{
    public class HTMLReport : IReport
    {
        public void GetReportData()
        {
            Console.WriteLine("Получение данных для HTML отчета");
        }

        public void GenerateContent()
        {
            Console.WriteLine("Формирование HTML структуры отчета");
        }

        public void Export()
        {
            Console.WriteLine("Экспорт отчета в формате HTML");
        }
    }
}
