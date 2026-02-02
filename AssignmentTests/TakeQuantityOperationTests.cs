using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment;
using Assignment.Persistence;
using Assignment.UseCases.Operations;

namespace AssignmentTests
{
    [TestClass]
    public class TakeQuantityOperationTests
    {
        [TestMethod]
        public void Execute_WhenEmployeeMissing_ReturnsFailure()
        {
            // Arrange
            var employees = new FakeEmployeeStore(); // no employees
            var stock = new FakeStockStore();
            stock.AddItem(new Item(1, "Pen", 5, DateTime.Now));
            var log = new FakeTransactionLogStore();

            var op = new TakeQuantityOperation(employees, stock, log, "Missing", 1, 2);

            // Act
            var result = op.Execute();

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Employee not found", result.Error);
        }

        [TestMethod]
        public void Execute_WhenItemMissing_ReturnsFailure()
        {
            // Arrange
            var employees = new FakeEmployeeStore("Graham");
            var stock = new FakeStockStore(); // no item
            var log = new FakeTransactionLogStore();

            var op = new TakeQuantityOperation(employees, stock, log, "Graham", 99, 2);

            // Act
            var result = op.Execute();

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Item not found", result.Error);
        }

       
        [TestMethod]
        public void Execute_WhenQuantityNotPositive_ReturnsFailure()
        {
            // Arrange
            var employees = new FakeEmployeeStore("Graham");
            var stock = new FakeStockStore();
            stock.AddItem(new Item(1, "Pen", 5, DateTime.Now));
            var log = new FakeTransactionLogStore();

            var op = new TakeQuantityOperation(employees, stock, log, "Graham", 1, 0);

            // Act
            var result = op.Execute();

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Quantity must be > 0", result.Error);
        }

        [TestMethod]
        public void Execute_WhenRemovingMoreThanStock_ReturnsFailure()
        {
            // Arrange
            var employees = new FakeEmployeeStore("Graham");
            var stock = new FakeStockStore();
            stock.AddItem(new Item(1, "Pen", 5, DateTime.Now));
            var log = new FakeTransactionLogStore();

            var op = new TakeQuantityOperation(employees, stock, log, "Graham", 1, 10);

            // Act
            var result = op.Execute();

            // Assert
            Assert.IsFalse(result.Success, "Should fail when trying to remove more than available stock.");
            Assert.IsTrue(log.GetTransactionLog().Count == 0, "No transaction should be logged on failure.");
        }

        [TestMethod]
        public void Execute_WhenValid_UpdatesQuantityAndLogsTransaction()
        {
            // Arrange
            var employees = new FakeEmployeeStore("Graham");
            var stock = new FakeStockStore();
            stock.AddItem(new Item(1, "Pen", 5, DateTime.Now));
            var log = new FakeTransactionLogStore();

            var op = new TakeQuantityOperation(employees, stock, log, "Graham", 1, 2);

            // Act
            var result = op.Execute();

            // Assert
            Assert.IsTrue(result.Success);

            var updated = stock.FindItem(1);
            Assert.IsNotNull(updated);
            Assert.AreEqual(3, updated.Quantity);

            var entries = log.GetTransactionLog();
            Assert.AreEqual(1, entries.Count);

            var entry = entries[0];
            Assert.AreEqual("Quantity Removed", entry.TypeOfTransaction);
            Assert.AreEqual(1, entry.ItemID);
            Assert.AreEqual("Pen", entry.ItemName);
            Assert.AreEqual(2, entry.Quantity);
            Assert.AreEqual("Graham", entry.EmployeeName);
        }

   

        private class FakeEmployeeStore : IEmployeeStore
        {
            private readonly HashSet<string> _names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            public FakeEmployeeStore(params string[] names)
            {
                foreach (var n in names) _names.Add(n);
            }

            public void AddEmployee(Employee e) => _names.Add(e.EmpName);

            public Employee FindEmployee(string name)
                => _names.Contains(name) ? new Employee(name) : null;
        }

        private class FakeStockStore : IStockStore
        {
            private readonly Dictionary<int, Item> _items = new Dictionary<int, Item>();

            public Item AddItem(int id, string name, int quantity)
            {
                if (_items.ContainsKey(id)) throw new Exception("Item already exists");
                var item = new Item(id, name, quantity, DateTime.Now);
                _items[id] = item;
                return item;
            }

            public void AddItem(Item item) => _items[item.ID] = item;

            public Item FindItem(int id) => _items.TryGetValue(id, out var item) ? item : null;

            public IEnumerable<Item> GetItems() => _items.Values;

            public void UpdateQuantity(int id, int newQuantity)
            {
                if (!_items.ContainsKey(id)) throw new Exception("Item not found");

                var item = _items[id];

                int current = item.Quantity;
                int delta = newQuantity - current;

                if (delta > 0) item.AddQuantity(delta);
                else if (delta < 0) item.RemoveQuantity(-delta);
            }
        }

        private class FakeTransactionLogStore : ITransactionLogStore
        {
            private readonly List<TransactionLogEntry> _entries = new List<TransactionLogEntry>();

            public void AddTransactionLog(TransactionLogEntry entry) => _entries.Add(entry);

            public List<TransactionLogEntry> GetTransactionLog() => new List<TransactionLogEntry>(_entries);
        }
    }
}
