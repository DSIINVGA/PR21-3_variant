using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollApp;

namespace PayrollApp.Tests
{
    [TestClass]
    public class PayrollCalculatorTests
    {
        [DataTestMethod]
        [DataRow(100000.0, 87000.0)]
        [DataRow(50000.0, 43500.0)]
        [DataRow(0.0, 0.0)]
        public void CalculateNetSalary_ValidGross_ReturnsExpectedNet(double gross, double expected)
        {
            Assert.AreEqual(expected, PayrollCalculator.CalculateNetSalary(gross), 0.01);
        }

        [TestMethod]
        public void CalculateNetSalary_NegativeGross_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => PayrollCalculator.CalculateNetSalary(-1000.0));
        }

        [DataTestMethod]
        [DataRow(50000.0, 10, 5000.0)]
        [DataRow(80000.0, 25, 20000.0)]
        public void CalculateBonus_ValidInputs_ReturnsExpectedBonus(double salary, int percent, double expected)
        {
            Assert.AreEqual(expected, PayrollCalculator.CalculateBonus(salary, percent), 0.01);
        }

        [TestMethod]
        public void CalculateBonus_NegativePercent_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => PayrollCalculator.CalculateBonus(50000.0, -5));
        }

        [DataTestMethod]
        [DataRow(0, 14)]
        [DataRow(1, 21)]   // граничное значение
        [DataRow(3, 21)]   // нормальный случай
        [DataRow(5, 21)]   // граничное значение
        [DataRow(6, 28)]   // граничное значение
        public void GetVacationDays_ValidYears_ReturnsExpectedDays(int years, int expected)
        {
            Assert.AreEqual(expected, PayrollCalculator.GetVacationDays(years));
        }

        [TestMethod]
        public void GetVacationDays_NegativeYears_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => PayrollCalculator.GetVacationDays(-1));
        }

        [DataTestMethod]
        [DataRow(0, true)]
        [DataRow(2, true)]
        [DataRow(3, false)]
        [DataRow(4, false)]
        public void IsProbationPeriod_ValidMonths_ReturnsExpectedResult(int months, bool expected)
        {
            Assert.AreEqual(expected, PayrollCalculator.IsProbationPeriod(months));
        }

        [TestMethod]
        public void IsProbationPeriod_NegativeMonths_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => PayrollCalculator.IsProbationPeriod(-1));
        }
    }
}
