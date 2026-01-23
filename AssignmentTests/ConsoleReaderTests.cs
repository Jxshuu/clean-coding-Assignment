using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Assignment;

namespace AssignmentTests
{
    [TestClass]
    public class ConsoleReaderTests
    {
        [TestMethod]
        public void ReadInteger_InvalidThenValidInput_ReturnsValidNumber()
        {
            // Arrange: user types abc, then 12
            Console.SetIn(new StringReader("abc\n12\n"));

            // Act
            int value = ConsoleReader.ReadInteger("Quantity");

            // Assert
            Assert.AreEqual(12, value);
        }
    }
}
