using System;

namespace ReportSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите тип отчета:");
            Console.WriteLine("PDF, Excel, HTML, CSV");
            Console.Write("Ваш выбор: ");

            string type = Console.ReadLine();

            try
            {
                IReport report = ReportFactory.CreateReport(type);

                Console.WriteLine();
                report.GetReportData();
                report.GenerateContent();
                report.Export();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}
