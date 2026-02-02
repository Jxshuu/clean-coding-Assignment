using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment.UI;
using Assignment.UI.Commands;
using Assignment.UseCases;
using Assignment.Persistence;

namespace AssignmentTests
{
    [TestClass]
    public class AddItemCommandTests
    {
        [TestMethod]
        public void Execute_WhenServiceReturnsFailure_WritesError()
        {
            // Arrange
            var io = new FakeUserIO();
            io.EnqueueString("MissingEmployee"); 
            io.EnqueueInt(1);                   
            io.EnqueueString("Pen");            
            io.EnqueueInt(5);                    
            io.EnqueueDouble(1.0);               

            var service = new FakeStationeryServiceThatFails("ERROR: Employee not found");
            var cmd = new AddItemCommand(io, service);

            // Act
            cmd.Execute();

            // Assert
            Assert.IsTrue(io.Output.Exists(x => x.Contains("ERROR: Employee not found")));
        }

        [TestMethod]
        public void Execute_WhenValidInput_AddsItemAndLogsTransaction()
        {
            // Arrange
            var io = new FakeUserIO();
            io.EnqueueString("Graham");  
            io.EnqueueInt(1);            
            io.EnqueueString("Pen");     
            io.EnqueueInt(5);            
            io.EnqueueDouble(1.0);       

            var employees = new FakeEmployeeStore("Graham");
            var stock = new FakeStockStore();
            var log = new FakeTransactionLogStore();

            var service = new StationeryService(employees, stock, log);
            var cmd = new AddItemCommand(io, service);

            // Act
            cmd.Execute();

            // Assert 
            Assert.IsNotNull(stock.FindItem(1), "Item should be added to stock");
            Assert.AreEqual(1, log.GetTransactionLog().Count, "Transaction should be logged");
        }

        private class FakeStationeryServiceThatFails : StationeryService
        {
            private readonly string _error;

            public FakeStationeryServiceThatFails(string error)
                : base(new DummyEmployeeStore(), new DummyStockStore(), new DummyLogStore())
            {
                _error = error;
            }

            public new OperationResult AddItemToStock(string employeeName, int itemId, string itemName, int quantity, double price)
                => OperationResult.Fail(_error);
        }

        private class FakeStationeryServiceThatSucceeds : StationeryService
        {
            public FakeStationeryServiceThatSucceeds()
                : base(new DummyEmployeeStore(), new DummyStockStore(), new DummyLogStore())
            { }

            public new OperationResult AddItemToStock(string employeeName, int itemId, string itemName, int quantity, double price)
                => OperationResult.Ok();
        }

        private class DummyEmployeeStore : IEmployeeStore
        {
            public void AddEmployee(Assignment.Employee e) { }
            public Assignment.Employee FindEmployee(string name) => null;
        }

        private class DummyStockStore : IStockStore
        {
            public Assignment.Item AddItem(int id, string name, int quantity) => null;
            public Assignment.Item FindItem(int id) => null;
            public IEnumerable<Assignment.Item> GetItems() => new List<Assignment.Item>();
            public void UpdateQuantity(int id, int newQuantity) { }
        }

        private class DummyLogStore : ITransactionLogStore
        {
            public void AddTransactionLog(Assignment.TransactionLogEntry entry) { }
            public List<Assignment.TransactionLogEntry> GetTransactionLog() => new List<Assignment.TransactionLogEntry>();
        }

        private class FakeUserIO : IUserIO
        {
            private readonly Queue<string> _strings = new Queue<string>();
            private readonly Queue<int> _ints = new Queue<int>();
            private readonly Queue<double> _doubles = new Queue<double>();

            public List<string> Output { get; } = new List<string>();

            public void EnqueueString(string value) => _strings.Enqueue(value);
            public void EnqueueInt(int value) => _ints.Enqueue(value);
            public void EnqueueDouble(double value) => _doubles.Enqueue(value);

            public string ReadString(string prompt) => _strings.Dequeue();
            public int ReadInt(string prompt) => _ints.Dequeue();
            public double ReadDouble(string prompt) => _doubles.Dequeue();

            public void WriteLine(string message) => Output.Add(message);
        }
        private class FakeEmployeeStore : IEmployeeStore
        {
            private readonly HashSet<string> _names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            public FakeEmployeeStore(params string[] names)
            {
                foreach (var n in names) _names.Add(n);
            }

            public void AddEmployee(Assignment.Employee e) => _names.Add(e.EmpName);

            public Assignment.Employee FindEmployee(string name)
                => _names.Contains(name) ? new Assignment.Employee(name) : null;
        }

        private class FakeStockStore : IStockStore
        {
            private readonly Dictionary<int, Assignment.Item> _items = new Dictionary<int, Assignment.Item>();

            public Assignment.Item AddItem(int id, string name, int quantity)
            {
                if (_items.ContainsKey(id))
                    throw new Exception("Item is already in stock. Quantity NOT updated");

                var item = new Assignment.Item(id, name, quantity, DateTime.Now);
                _items[id] = item;
                return item;
            }

            public Assignment.Item FindItem(int id) => _items.TryGetValue(id, out var item) ? item : null;

            public IEnumerable<Assignment.Item> GetItems() => _items.Values;

            public void UpdateQuantity(int id, int newQuantity)
            {
                var item = _items[id];
                int delta = newQuantity - item.Quantity;
                if (delta > 0) item.AddQuantity(delta);
                else if (delta < 0) item.RemoveQuantity(-delta);
            }
        }

        private class FakeTransactionLogStore : ITransactionLogStore
        {
            private readonly List<Assignment.TransactionLogEntry> _entries = new List<Assignment.TransactionLogEntry>();

            public void AddTransactionLog(Assignment.TransactionLogEntry entry) => _entries.Add(entry);

            public List<Assignment.TransactionLogEntry> GetTransactionLog()
                => new List<Assignment.TransactionLogEntry>(_entries);
        }

    }
}
