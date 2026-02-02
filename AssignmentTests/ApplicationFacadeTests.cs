using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment.Persistence;
using Assignment.Reports;
using Assignment.UseCases;

namespace AssignmentTests
{
    [TestClass]
    public class ApplicationFacadeTests
    {
        [TestMethod]
        public void Constructor_CreatesExpectedServicesAndExposesStores()
        {
            // Arrange
            IEmployeeStore employees = new FakeEmployeeStore();
            IStockStore stock = new FakeStockStore();
            ITransactionLogStore log = new FakeTransactionLogStore();

            // Act
            var facade = new ApplicationFacade(employees, stock, log);

            // Assert
            Assert.IsNotNull(facade.StationeryService);
            Assert.IsNotNull(facade.FinancialReportGenerator);

            Assert.AreSame(stock, facade.StockStore);
            Assert.AreSame(log, facade.TransactionLogStore);
        }

        private class FakeEmployeeStore : IEmployeeStore
        {
            public void AddEmployee(Assignment.Employee e) { }
            public Assignment.Employee FindEmployee(string name) => null;
        }

        private class FakeStockStore : IStockStore
        {
            public Assignment.Item AddItem(int id, string name, int quantity) => null;
            public Assignment.Item FindItem(int id) => null;
            public System.Collections.Generic.IEnumerable<Assignment.Item> GetItems()
                => new System.Collections.Generic.List<Assignment.Item>();
            public void UpdateQuantity(int id, int newQuantity) { }
        }

        private class FakeTransactionLogStore : ITransactionLogStore
        {
            public void AddTransactionLog(Assignment.TransactionLogEntry entry) { }
            public System.Collections.Generic.List<Assignment.TransactionLogEntry> GetTransactionLog()
                => new System.Collections.Generic.List<Assignment.TransactionLogEntry>();
        }
    }
}
