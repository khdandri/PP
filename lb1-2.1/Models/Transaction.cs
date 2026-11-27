using System;
using lb1.Models;
using System.Collections.Generic;
using System.Text;

namespace lb1.Models
{
    public class Transaction
    {
        public string Id { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Currency { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"[{Id}] {Amount:F2} {Currency} ({Date:yyyy-MM-dd})";
        }
    }
}
