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
            Assert.AreEqual(20.0, report.Lines.Find(l => l.ItemName == "Pencil").TotalCost, 0.0001);
            Assert.AreEqual(20.0, report.GrandTotal, 0.0001);
        }
        [TestMethod]
        public void Generate_IgnoresQuantityRemovedTransactions()
        {
            // Arrange
            var log = new TransactionLogManager();

            log.AddTransactionLog(new TransactionLogEntry("Item Added", 1, "Pen", 1.0, 2, "Graham", DateTime.Now));      
            log.AddTransactionLog(new TransactionLogEntry("Quantity Removed", 1, "Pen", 999.0, 10, "Graham", DateTime.Now)); 

            var generator = new Assignment.Reports.FinancialReportGenerator(log);

            // Act
            var report = generator.Generate();

            // Assert
            Assert.AreEqual(2.0, report.GrandTotal, 0.0001);
            Assert.AreEqual(1, report.Lines.Count);
            Assert.AreEqual("Pen", report.Lines[0].ItemName);
            Assert.AreEqual(2.0, report.Lines[0].TotalCost, 0.0001);
        }

        [TestMethod]
        public void Generate_WhenLogIsEmpty_ReturnsZeroTotalAndNoLines()
        {
            // Arrange
            var log = new TransactionLogManager();
            var generator = new Assignment.Reports.FinancialReportGenerator(log);

            // Act
            var report = generator.Generate();

            // Assert
            Assert.AreEqual(0.0, report.GrandTotal, 0.0001);
            Assert.AreEqual(0, report.Lines.Count);
        }

        [TestMethod]
        public void Generate_MultipleItemsAndPurchases_ProducesCorrectLinesAndGrandTotal()
        {
            // Arrange
            var log = new TransactionLogManager();

            log.AddTransactionLog(new TransactionLogEntry("Item Added", 1, "Pen", 1.00, 2, "Graham", DateTime.Now));
            log.AddTransactionLog(new TransactionLogEntry("Quantity Added", 1, "Pen", 1.50, 1, "Graham", DateTime.Now));
            log.AddTransactionLog(new TransactionLogEntry("Item Added", 2, "Pencil", 0.25, 4, "Phil", DateTime.Now));

            var generator = new Assignment.Reports.FinancialReportGenerator(log);

            // Act
            var report = generator.Generate();

            // Assert
            Assert.AreEqual(4.50, report.GrandTotal, 0.0001);
            Assert.AreEqual(2, report.Lines.Count);

            double penTotal = 0, pencilTotal = 0;
            foreach (var line in report.Lines)
            {
                if (line.ItemName == "Pen") penTotal = line.TotalCost;
                if (line.ItemName == "Pencil") pencilTotal = line.TotalCost;
            }

            Assert.AreEqual(3.50, penTotal, 0.0001);
            Assert.AreEqual(1.00, pencilTotal, 0.0001);
        }

    }
}
