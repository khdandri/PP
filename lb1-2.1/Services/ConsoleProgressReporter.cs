using lb1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Services
{
    public class ConsoleProgressReporter : IProgressReporter
    {
        public void ReportProgress(int percentage)
        {
            Console.WriteLine($"[Прогрес імпорту]: {percentage}%");
        }
    }
}
