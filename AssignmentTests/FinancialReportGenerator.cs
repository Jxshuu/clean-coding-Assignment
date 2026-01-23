using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment;
using Assignment.Reports;
using System;

namespace AssignmentTests
{
    [TestClass]
    public class FinancialReportGeneratorTests
    {
        [TestMethod]
        public void Generate_MultiplePurchasesOfSameItem_AggregatesTotalsPerItem()
        {
            // Arrange
            var log = new TransactionLogManager();
            log.AddTransactionLog(new TransactionLogEntry("Item Added", 1, "Pencil", 1.00, 10, "Graham", DateTime.Now));
            log.AddTransactionLog(new TransactionLogEntry("Quantity Added", 1, "Pencil", 2.00, 5, "Graham", DateTime.Now));

            var generator = new FinancialReportGenerator(log);

            // Act
            var report = generator.Generate();

            // Assert
            // Pencil total = 10*1 + 5*2 = 20
            Assert.AreEqual(20.0, report.Lines.Find(l => l.ItemName == "Pencil").TotalCost, 0.0001);
            Assert.AreEqual(20.0, report.GrandTotal, 0.0001);
        }
    }
}
