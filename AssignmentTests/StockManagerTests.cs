using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assignment;

namespace AssignmentTests
{
    [TestClass]
    public class StockManagerTests
    {
        [TestMethod]
        public void AddItem_WhenIdAlreadyExists_ThrowsException()
        {
            // Arrange
            var stock = new StockManager();
            stock.AddItem(1, "Pen", 5);

            // Act + Assert
            var ex = Assert.ThrowsException<Exception>(() => stock.AddItem(1, "Pen", 10));
            StringAssert.Contains(ex.Message, "already in stock");
        }

        [TestMethod]
        public void FindItem_WhenMissing_ReturnsNull()
        {
            // Arrange
            var stock = new StockManager();

            // Act
            var item = stock.FindItem(99);

            // Assert
            Assert.IsNull(item);
        }
    }
}
