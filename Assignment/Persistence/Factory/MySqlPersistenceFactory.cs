using Assignment.Persistence.MySql;

namespace Assignment.Persistence.Factory
{
    public class MySqlPersistenceFactory : PersistenceFactory
    {
        public override IEmployeeStore CreateEmployeeStore() => new MySqlEmployeeStore();
        public override IStockStore CreateStockStore() => new MySqlStockStore();
        public override ITransactionLogStore CreateTransactionLogStore() => new MySqlTransactionLogStore();
    }
}
