using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Interfaces
{
    public interface ITransactionValidator
    {
        bool IsValid(Transaction transaction, out string errorMessage);
    }
}
