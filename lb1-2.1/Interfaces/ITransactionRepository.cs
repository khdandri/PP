using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Interfaces
{
    public interface ITransactionRepository
    {
        void Save(Transaction transaction);
        IReadOnlyList<Transaction> GetAll();
    }
}
