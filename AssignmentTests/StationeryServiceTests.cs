using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment;
using Assignment.UseCases;

namespace AssignmentTests
{
    [TestClass]
    public class StationeryServiceTests
    {
        // Small helper to reduce repeated setup code
        private static StationeryService CreateServiceWithEmployee(
            string employeeName,
            out StockManager stock,
            out TransactionLogManager log)
        {
            var employees = new EmployeeManager();
            employees.AddEmployee(new Employee(employeeName));

            stock = new StockManager();
            log = new TransactionLogManager();

            return new StationeryService(employees, stock, log);
        }

        // ----------------------------
        // AddItemToStock(...)
        // ----------------------------

        [TestMethod]
        public void AddItemToStock_EmployeeNotFound_ReturnsFailure()
        {
            // Arrange
            var employees = new EmployeeManager(); // no employees added
            var stock = new StockManager();
            var log = new TransactionLogManager();
            var service = new StationeryService(employees, stock, log);

            // Act
            var result = service.AddItemToStock("Missing", 1, "Pen", 5, 1.0);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Employee not found", result.Error);
        }

        [TestMethod]
        public void AddItemToStock_PriceBelowZero_ReturnsFailure()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);

            // Act
            var result = service.AddItemToStock("Graham", 1, "Pen", 5, -0.01);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Price below 0", result.Error);
        }

        [TestMethod]
        public void AddItemToStock_DuplicateItemId_ReturnsFailure()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);

            var first = service.AddItemToStock("Graham", 1, "Pen", 5, 1.0);
            Assert.IsTrue(first.Success);

            // Act
            var second = service.AddItemToStock("Graham", 1, "Pen", 5, 1.0);

            // Assert
            Assert.IsFalse(second.Success);
            Assert.IsFalse(string.IsNullOrWhiteSpace(second.Error));
            // Avoid brittle exact-string asserts on exceptions
            Assert.IsTrue(second.Error.ToLower().Contains("already"));
        }

        [TestMethod]
        public void AddItemToStock_ValidInput_AddsItemAndLogsTransaction()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);

            // Act
            var result = service.AddItemToStock("Graham", 1, "Pen", 5, 1.0);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(stock.FindItem(1));
            Assert.AreEqual(1, log.GetTransactionLog().Count);

            var entry = log.GetTransactionLog()[0];
            Assert.AreEqual("Item Added", entry.TypeOfTransaction);
            Assert.AreEqual(1, entry.ItemID);
            Assert.AreEqual("Pen", entry.ItemName);
            Assert.AreEqual(5, entry.Quantity);
            Assert.AreEqual("Graham", entry.EmployeeName);
            Assert.AreEqual(1.0, entry.ItemPrice, 0.0001);
        }

        // ----------------------------
        // AddQuantityToItem(...)
        // ----------------------------

        [TestMethod]
        public void AddQuantityToItem_EmployeeNotFound_ReturnsFailure()
        {
            // Arrange
            var employees = new EmployeeManager(); // no employees
            var stock = new StockManager();
            var log = new TransactionLogManager();
            var service = new StationeryService(employees, stock, log);

            // Act
            var result = service.AddQuantityToItem("Missing", 1, 3, 1.0);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Employee not found", result.Error);
        }

        [TestMethod]
        public void AddQuantityToItem_ItemNotFound_ReturnsFailure()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);

            // Act
            var result = service.AddQuantityToItem("Graham", 99, 3, 1.0);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Item not found", result.Error);
        }

        [TestMethod]
        public void AddQuantityToItem_PriceBelowZero_ReturnsFailure()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);
            Assert.IsTrue(service.AddItemToStock("Graham", 1, "Pen", 5, 1.0).Success);

            // Act
            var result = service.AddQuantityToItem("Graham", 1, 3, -0.01);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Price below 0", result.Error);
        }

        [TestMethod]
        public void AddQuantityToItem_ValidInput_IncreasesQuantityAndLogsTransaction()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);
            Assert.IsTrue(service.AddItemToStock("Graham", 1, "Pen", 5, 1.0).Success);

            // Act
            var result = service.AddQuantityToItem("Graham", 1, 3, 2.0);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(8, stock.FindItem(1).Quantity);

            var last = log.GetTransactionLog()[log.GetTransactionLog().Count - 1];
            Assert.AreEqual("Quantity Added", last.TypeOfTransaction);
            Assert.AreEqual(1, last.ItemID);
            Assert.AreEqual("Pen", last.ItemName);
            Assert.AreEqual(3, last.Quantity);
            Assert.AreEqual("Graham", last.EmployeeName);
            Assert.AreEqual(2.0, last.ItemPrice, 0.0001);
        }

        // ----------------------------
        // TakeQuantityFromItem(...)
        // ----------------------------

        [TestMethod]
        public void TakeQuantityFromItem_EmployeeNotFound_ReturnsFailure()
        {
            // Arrange
            var employees = new EmployeeManager(); // no employees
            var stock = new StockManager();
            var log = new TransactionLogManager();
            var service = new StationeryService(employees, stock, log);

            // Act
            var result = service.TakeQuantityFromItem("Missing", 1, 1);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Employee not found", result.Error);
        }

        [TestMethod]
        public void TakeQuantityFromItem_ItemNotFound_ReturnsFailure()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);

            // Act
            var result = service.TakeQuantityFromItem("Graham", 99, 1);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("ERROR: Item not found", result.Error);
        }

        [TestMethod]
        public void TakeQuantityFromItem_RemoveMoreThanInStock_ReturnsFailure()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);
            Assert.IsTrue(service.AddItemToStock("Graham", 1, "Pen", 2, 1.0).Success);

            // Act
            var result = service.TakeQuantityFromItem("Graham", 1, 5);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.Error));
        }

        [TestMethod]
        public void TakeQuantityFromItem_ValidInput_DecreasesQuantityAndLogsTransaction()
        {
            // Arrange
            var service = CreateServiceWithEmployee("Graham", out var stock, out var log);
            Assert.IsTrue(service.AddItemToStock("Graham", 1, "Pen", 5, 1.0).Success);

            // Act
            var result = service.TakeQuantityFromItem("Graham", 1, 2);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(3, stock.FindItem(1).Quantity);

            var last = log.GetTransactionLog()[log.GetTransactionLog().Count - 1];
            Assert.AreEqual("Quantity Removed", last.TypeOfTransaction);
            Assert.AreEqual(1, last.ItemID);
            Assert.AreEqual("Pen", last.ItemName);
            Assert.AreEqual(2, last.Quantity);
            Assert.AreEqual("Graham", last.EmployeeName);
            Assert.AreEqual(-1, last.ItemPrice, 0.0001);
        }
    }
}
