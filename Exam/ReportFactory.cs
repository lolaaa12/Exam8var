//здесь использован именно Фабричный метод, потому что он решает проблему
//создания объектов разных конкретных классов через единый интерфейс,
//также нет надобности изменять клинетский код при добавлении новых типов
using System;

namespace ReportSystem
{
    public class ReportFactory
    {
        public static IReport CreateReport(string type)
        {
            switch (type.ToUpper())
            {
                case "PDF":
                    return new PDFReport();
                case "EXCEL":
                    return new ExcelReport();
                case "HTML":
                    return new HTMLReport();
                case "CSV":
                    return new CSVReport();
                default:
                    throw new ArgumentException("Неизвестный тип отчета");
            }
        }
    }
}
