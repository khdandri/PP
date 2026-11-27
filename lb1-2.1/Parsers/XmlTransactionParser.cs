using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Xml.Linq;

namespace lb1.Parsers
{
    public class XmlTransactionParser : ITransactionParser
    {
        public IEnumerable<Transaction> Parse(string rawData)
        {
            var transactions = new List<Transaction>();

            if (string.IsNullOrWhiteSpace(rawData))
                return transactions;

            if (string.IsNullOrWhiteSpace(rawData))
                return transactions;

            rawData = rawData.TrimStart('\uFEFF', '\u200B').Trim();
            var doc = XDocument.Parse(rawData);

            foreach (var element in doc.Descendants("Transaction"))
            {
                decimal.TryParse(element.Element("Amount")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount);
                DateTime.TryParse(element.Element("Date")?.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);

                transactions.Add(new Transaction
                {
                    Id = element.Element("Id")?.Value ?? string.Empty,
                    Amount = amount,
                    Date = date,
                    Currency = element.Element("Currency")?.Value ?? string.Empty
                });
            }

            return transactions;
        }
    }
}
