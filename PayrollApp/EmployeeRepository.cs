using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PayrollApp
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(string connectionString = null)
        {
            _connectionString = connectionString
                ?? ConfigurationManager.ConnectionStrings["TestDb"]?.ConnectionString
                ?? throw new InvalidOperationException("Строка подключения TestDb не найдена в App.config.");
        }

        public int AddEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "INSERT INTO dbo.Employees (FullName, Position, Salary, ExperienceYears) OUTPUT INSERTED.Id VALUES (@FullName, @Position, @Salary, @ExperienceYears)", conn))
            {
                cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                cmd.Parameters.AddWithValue("@Position", employee.Position);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@ExperienceYears", employee.ExperienceYears);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public Employee GetEmployeeById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT Id, FullName, Position, Salary, ExperienceYears FROM dbo.Employees WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new Employee
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Position = reader.GetString(2),
                        Salary = reader.GetDouble(3),
                        ExperienceYears = reader.GetInt32(4)
                    };
                }
            }
        }

        public bool UpdateEmployeeSalary(int id, double newSalary)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Employees SET Salary = @Salary WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Salary", newSalary);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteEmployee(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Employees WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
