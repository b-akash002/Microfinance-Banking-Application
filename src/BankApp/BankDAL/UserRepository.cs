using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class UserRepository
    {
        private readonly DatabaseHelper _db;

        public UserRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public Employee? GetByUsername(string username)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT EmployeeId, Name, Username, PasswordHash, Designation, Status, CreatedAt, UpdatedAt
                FROM Employees
                WHERE Username = @Username AND Status = 'Active'", connection);
            command.Parameters.AddWithValue("@Username", username);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            return new Employee
            {
                EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }

        public List<Employee> GetAllUsers()
        {
            var employees = new List<Employee>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT EmployeeId, Name, Username, Designation, Status, CreatedAt, UpdatedAt
                FROM Employees
                WHERE Status = 'Active'
                ORDER BY CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    Designation = reader.GetString(reader.GetOrdinal("Designation")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                });
            }
            return employees;
        }

        public void CreateEmployee(Employee employee)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Employees (Name, Username, PasswordHash, Role, Designation, IsActive, CreatedAt, UpdatedAt)
                VALUES (@Name, @Username, @PasswordHash, @Role, @Designation, @IsActive, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Username", employee.Username);
            command.Parameters.AddWithValue("@PasswordHash", employee.PasswordHash);
            command.Parameters.AddWithValue("@Role", employee.Role);
            command.Parameters.AddWithValue("@Designation", employee.Designation);
            command.Parameters.AddWithValue("@IsActive", employee.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", employee.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", employee.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void UpdateEmployee(Employee employee)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Employees SET
                    Name = @Name,
                    Username = @Username,
                    PasswordHash = @PasswordHash,
                    Role = @Role,
                    Designation = @Designation,
                    IsActive = @IsActive,
                    UpdatedAt = @UpdatedAt
                WHERE EmployeeId = @EmployeeId",
                connection);

            command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Username", employee.Username);
            command.Parameters.AddWithValue("@PasswordHash", employee.PasswordHash);
            command.Parameters.AddWithValue("@Role", employee.Role);
            command.Parameters.AddWithValue("@Designation", employee.Designation);
            command.Parameters.AddWithValue("@IsActive", employee.IsActive);
            command.Parameters.AddWithValue("@UpdatedAt", employee.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void ChangePassword(int employeeId, string newPasswordHash)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Employees SET
                    PasswordHash = @PasswordHash,
                    UpdatedAt = @UpdatedAt
                WHERE EmployeeId = @EmployeeId",
                connection);

            command.Parameters.AddWithValue("@EmployeeId", employeeId);
            command.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public bool UsernameExists(string username, int? excludeEmployeeId = null)
        {
            using var connection = _db.CreateConnection();
            var query = "SELECT COUNT(*) FROM Employees WHERE Username = @Username";
            if (excludeEmployeeId.HasValue)
            {
                query += " AND EmployeeId != @ExcludeId";
            }

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            if (excludeEmployeeId.HasValue)
            {
                command.Parameters.AddWithValue("@ExcludeId", excludeEmployeeId.Value);
            }

            connection.Open();
            return (int)command.ExecuteScalar() > 0;
        }
    }
}

