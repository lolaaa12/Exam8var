using System;

namespace ReportSystem
{
    public class PDFReport : IReport
    {
        public void GetReportData()
        {
            Console.WriteLine("Получение данных для PDF отчета");
        }

        public void GenerateContent()
        {
            Console.WriteLine("Генерация контента PDF (текст, таблицы, графики)");
        }

        public void Export()
        {
            Console.WriteLine("Экспорт отчета в формате PDF");
        }
    }
}
