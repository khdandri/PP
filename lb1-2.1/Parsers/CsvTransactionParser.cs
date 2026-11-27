using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace lb1.Parsers
{
    public class CsvTransactionParser : ITransactionParser
    {
        public IEnumerable<Transaction> Parse(string rawData)
        {
            var transactions = new List<Transaction>();

            if (string.IsNullOrWhiteSpace(rawData))
                return transactions;

           
            var lines = rawData.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');

                
                if (parts.Length < 4)
                    continue;

                decimal.TryParse(parts[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount);
                DateTime.TryParse(parts[2].Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);

                transactions.Add(new Transaction
                {
                    Id = parts[0].Trim(),
                    Amount = amount,
                    Date = date,
                    Currency = parts[3].Trim()
                });
            }

            return transactions;
        }
    }
}
