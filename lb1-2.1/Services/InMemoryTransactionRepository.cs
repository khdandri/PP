using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Services
{
    public class InMemoryTransactionRepository : ITransactionRepository
    {
        private readonly List<Transaction> _database = new();

        public void Save(Transaction transaction)
        {
            _database.Add(transaction);
        }

        public IReadOnlyList<Transaction> GetAll()
        {
            return _database.AsReadOnly();
        }
    }
}
