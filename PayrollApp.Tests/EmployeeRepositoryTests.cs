using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollApp;

namespace PayrollApp.Tests
{
    [TestClass]
    public class EmployeeRepositoryTests
    {
        [TestMethod]
        public void AddEmployee_ValidEmployee_InsertsRecordAndRollsBack()
        {
            using (new TransactionScope())
            {
                var repo = new EmployeeRepository();
                int id = repo.AddEmployee(new Employee
                {
                    FullName = "Иванов Сергей",
                    Position = "Инженер",
                    Salary = 85000,
                    ExperienceYears = 3
                });

                Assert.IsTrue(id > 0);
            }
        }

        [TestMethod]
        public void GetEmployeeById_ExistingEmployee_ReturnsEmployee()
        {
            using (new TransactionScope())
            {
                var repo = new EmployeeRepository();
                int id = repo.AddEmployee(new Employee
                {
                    FullName = "Волкова Елена",
                    Position = "Аналитик",
                    Salary = 95000,
                    ExperienceYears = 4
                });

                Employee loaded = repo.GetEmployeeById(id);

                Assert.IsNotNull(loaded);
                Assert.AreEqual("Волкова Елена", loaded.FullName);
            }
        }

        [TestMethod]
        public void UpdateEmployeeSalary_ExistingEmployee_UpdatesRecord()
        {
            using (new TransactionScope())
            {
                var repo = new EmployeeRepository();
                int id = repo.AddEmployee(new Employee
                {
                    FullName = "Морозов Алексей",
                    Position = "Разработчик",
                    Salary = 100000,
                    ExperienceYears = 2
                });

                bool updated = repo.UpdateEmployeeSalary(id, 120000);

                Assert.IsTrue(updated);
                Assert.AreEqual(120000, repo.GetEmployeeById(id).Salary, 0.01);
            }
        }

        [TestMethod]
        public void DeleteEmployee_ExistingEmployee_RemovesRecord()
        {
            using (new TransactionScope())
            {
                var repo = new EmployeeRepository();
                int id = repo.AddEmployee(new Employee
                {
                    FullName = "Новикова Ольга",
                    Position = "Тестировщик",
                    Salary = 78000,
                    ExperienceYears = 1
                });

                bool deleted = repo.DeleteEmployee(id);

                Assert.IsTrue(deleted);
                Assert.IsNull(repo.GetEmployeeById(id));
            }
        }
    }
}
