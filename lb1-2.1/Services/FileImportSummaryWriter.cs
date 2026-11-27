using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Services
{
    public class FileImportSummaryWriter : IImportSummaryWriter
    {
        private readonly string _reportFilePath;

        public FileImportSummaryWriter(string reportFilePath)
        {
            _reportFilePath = reportFilePath;
        }

        public void WriteSummary(ImportResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== ПІДСУМКОВИЙ ЗВІТ ІМПОРТУ ===");
            sb.AppendLine($"Дата формування: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Усього оброблено: {result.TotalProcessed}");
            sb.AppendLine($"Успішно збережено (валідних): {result.ValidCount}");
            sb.AppendLine($"Відхилено (невалідних): {result.InvalidCount}");

            if (result.Errors.Count > 0)
            {
                sb.AppendLine("\nДеталі помилок:");
                foreach (var error in result.Errors)
                {
                    sb.AppendLine($" - {error}");
                }
            }

            string reportText = sb.ToString();

            File.WriteAllText(_reportFilePath, reportText);

            Console.WriteLine("\n" + reportText);
            Console.WriteLine($"(Звіт також збережено у файл: {_reportFilePath})\n");
        }
    }
}
