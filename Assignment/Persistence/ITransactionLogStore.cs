using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Persistence
{
    public interface ITransactionLogStore
    {
        void AddTransactionLog(TransactionLogEntry entry);
        List<TransactionLogEntry> GetTransactionLog();
    }
}
