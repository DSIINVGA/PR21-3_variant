using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollApp;

namespace PayrollApp.Tests
{
    [TestClass]
    public class EmployeeValidatorTests
    {
        [TestMethod]
        public void IsValidFullName_ValidName_ReturnsTrue()
        {
            Assert.IsTrue(EmployeeValidator.IsValidFullName("Соколов Дмитрий"));
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void IsValidFullName_EmptyOrWhitespace_ReturnsFalse(string name)
        {
            Assert.IsFalse(EmployeeValidator.IsValidFullName(name));
        }

        [TestMethod]
        public void IsValidPosition_Empty_ReturnsFalse()
        {
            Assert.IsFalse(EmployeeValidator.IsValidPosition(""));
        }
    }
}
