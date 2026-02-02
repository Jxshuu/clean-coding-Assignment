using System;
using Assignment.Persistence;

namespace Assignment.Persistence.MySql
{
    public class DatabaseSeeder
    {
        private readonly IEmployeeStore _employees;
        private readonly IStockStore _stock;
        private readonly ITransactionLogStore _log;

        public DatabaseSeeder(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log)
        {
            _employees = employees;
            _stock = stock;
            _log = log;
        }

        public void Seed()
        {

            _employees.AddEmployee(new Employee("Graham"));
            _employees.AddEmployee(new Employee("Phil"));
            _employees.AddEmployee(new Employee("Jan"));

            Item i1 = _stock.AddItem(1, "Pencil", 10);
            _log.AddTransactionLog(new TransactionLogEntry("Item Added", i1.ID, i1.Name, 0.25, i1.Quantity, "Graham", DateTime.Now));

            Item i2 = _stock.AddItem(2, "Eraser", 20);
            _log.AddTransactionLog(new TransactionLogEntry("Item Added", i2.ID, i2.Name, 0.15, i2.Quantity, "Phil", DateTime.Now));

            int qtyAfterRemove = i2.Quantity - 4;
            _stock.UpdateQuantity(i2.ID, qtyAfterRemove);
            _log.AddTransactionLog(new TransactionLogEntry("Quantity Removed", i2.ID, i2.Name, -1, 4, "Graham", DateTime.Now));

            int qtyAfterAdd = qtyAfterRemove + 2;
            _stock.UpdateQuantity(i2.ID, qtyAfterAdd);
            _log.AddTransactionLog(new TransactionLogEntry("Quantity Added", i2.ID, i2.Name, 0.33, 2, "Phil", DateTime.Now));
        }
    }
}
