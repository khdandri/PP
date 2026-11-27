using lb1.Interfaces;
using lb1.Models;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Parsers
{
    public class JsonTransactionParser : ITransactionParser
    {
        private readonly JsonSerializerOptions _options = new()
        {
            // Дозволяє читати поля незалежно від регістру ("amount" або "Amount")
            PropertyNameCaseInsensitive = true
        };

        public IEnumerable<Transaction> Parse(string rawData)
        {
            if (string.IsNullOrWhiteSpace(rawData))
                return new List<Transaction>();

            var transactions = JsonSerializer.Deserialize<List<Transaction>>(rawData, _options);
            return transactions ?? new List<Transaction>();
        }
    }
}
