using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1
{
    public class ImportProcessor
    {
        private readonly IDataReader _reader;
        private readonly ITransactionParser _parser;
        private readonly ITransactionValidator _validator;
        private readonly ITransactionRepository _repository;
        private readonly IProgressReporter _progressReporter;

        public ImportProcessor(
            IDataReader reader,
            ITransactionParser parser,
            ITransactionValidator validator,
            ITransactionRepository repository,
            IProgressReporter progressReporter)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            _parser = parser ?? throw new ArgumentNullException(nameof(parser));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _progressReporter = progressReporter ?? throw new ArgumentNullException(nameof(progressReporter));
        }

        public ImportResult Process()
        {
            string rawData = _reader.ReadContent();

            List<Transaction> transactions = _parser.Parse(rawData).ToList();

            var result = new ImportResult
            {
                TotalProcessed = transactions.Count
            };

            if (transactions.Count == 0)
            {
                _progressReporter.ReportProgress(100);
                return result;
            }

            for (int i = 0; i < transactions.Count; i++)
            {
                var transaction = transactions[i];

                if (_validator.IsValid(transaction, out string errorMessage))
                {
                    _repository.Save(transaction);
                    result.ValidCount++;
                }
                else
                {
                    result.InvalidCount++;
                    result.Errors.Add(errorMessage);
                }

                int percentage = (int)Math.Round((double)(i + 1) / transactions.Count * 100);
                _progressReporter.ReportProgress(percentage);
            }

            return result;
        }
    }
}
