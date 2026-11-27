using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Services
{
    public class TransactionValidator : ITransactionValidator
    {
        public bool IsValid(Transaction transaction, out string errorMessage)
        {
            if (transaction == null)
            {
                errorMessage = "Транзакція дорівнює null.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(transaction.Id))
            {
                errorMessage = "Відсутній Id транзакції.";
                return false;
            }

            if (transaction.Amount <= 0)
            {
                errorMessage = $"Транзакція {transaction.Id}: сума ({transaction.Amount}) має бути більшою за 0.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(transaction.Currency))
            {
                errorMessage = $"Транзакція {transaction.Id}: не вказано валюту.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}
