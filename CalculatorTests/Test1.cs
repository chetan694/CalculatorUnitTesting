using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorLibrary;
using System;

namespace CalculatorTests
{
    [TestClass]
    public class UnitTest1
    {
        private Calculator? calculator;

        [TestInitialize]
        public void Setup()
        {
            calculator = new Calculator();
        }

        [TestMethod]
        public void Add_Test()
        {
            double result = calculator!.Add(10, 5);
            Assert.AreEqual(15, result);
        }

        [TestMethod]
        public void Subtract_Test()
        {
            double result = calculator!.Subtract(10, 5);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Multiply_Test()
        {
            double result = calculator!.Multiply(10, 5);
            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void Divide_Test()
        {
            double result = calculator!.Divide(10, 5);
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void DivideByZero_Test()
        {
            try
            {
                calculator!.Divide(10, 0);
                Assert.Fail();
            }
            catch (DivideByZeroException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void Add_Zero_Test()
        {
            double result = calculator!.Add(10, 0);
            Assert.AreEqual(10, result);
        }

        [TestMethod]
        public void Subtract_Zero_Test()
        {
            double result = calculator!.Subtract(10, 0);
            Assert.AreEqual(10, result);
        }
    }
}