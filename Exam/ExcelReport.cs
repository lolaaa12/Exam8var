using System;

namespace ReportSystem
{
    public class ExcelReport : IReport
    {
        public void GetReportData()
        {
            Console.WriteLine("Получение данных для Excel отчета");
        }

        public void GenerateContent()
        {
            Console.WriteLine("Создание таблиц и форматирование в Excel");
        }

        public void Export()
        {
            Console.WriteLine("Экспорт отчета в формате Excel");
        }
    }
}
