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
            // Arrange
            Console.SetIn(new StringReader("abc\n12\n"));

            // Act
            int value = ConsoleReader.ReadInteger("Quantity");

            // Assert
            Assert.AreEqual(12, value);
        }
        [TestMethod]
        public void ReadDouble_InvalidThenValidInput_ReturnsValidNumber()
        {
            // Arrange
            var input = new System.IO.StringReader("abc\n1.25\n");
            Console.SetIn(input);

            // Act
            double result = Assignment.ConsoleReader.ReadDouble("Price");

            // Assert
            Assert.AreEqual(1.25, result, 0.0001);
        }

    }

}
