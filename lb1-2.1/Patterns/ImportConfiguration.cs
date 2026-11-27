using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Patterns
{
    public sealed class ImportConfiguration
    {
        private static readonly Lazy<ImportConfiguration> _instance =
            new(() => new ImportConfiguration());

        private ImportConfiguration()
        {
            MinTransactionAmount = 0m;
            DefaultReportFilePath = "import_summary.txt";
        }

        public static ImportConfiguration Instance => _instance.Value;

        public decimal MinTransactionAmount { get; set; }
        public string DefaultReportFilePath { get; set; }
    }
}
