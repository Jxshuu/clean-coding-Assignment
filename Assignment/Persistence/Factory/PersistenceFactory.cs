using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Persistence.Factory
{
    public abstract class PersistenceFactory
    {
        public abstract IEmployeeStore CreateEmployeeStore();
        public abstract IStockStore CreateStockStore();
        public abstract ITransactionLogStore CreateTransactionLogStore();
    }
}
