using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class EmployeeRepository
    {
        private readonly DatabaseHelper _db;

        public EmployeeRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Employee> GetAll()
        {
            var employees = new List<Employee>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT * FROM Employees ORDER BY CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(MapToEmployee(reader));
            }
            return employees;
        }

        public Employee? GetById(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT * FROM Employees WHERE EmployeeId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapToEmployee(reader);
            }
            return null;
        }

        public Employee? GetByUsername(string username)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT * FROM Employees WHERE Username = @Username", connection);
            command.Parameters.AddWithValue("@Username", username);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapToEmployee(reader);
            }
            return null;
        }

        public void Create(Employee employee)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Employees (EmployeeCode, Name, Phone, Email, Department, Designation, Status, Username, PasswordHash, CreatedAt, UpdatedAt)
                VALUES (@EmployeeCode, @Name, @Phone, @Email, @Department, @Designation, @Status, @Username, @PasswordHash, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@EmployeeCode", employee.EmployeeCode);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Phone", employee.Phone);
            command.Parameters.AddWithValue("@Email", employee.Email);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Designation", employee.Designation);
            command.Parameters.AddWithValue("@Status", employee.Status);
            command.Parameters.AddWithValue("@Username", employee.Username);
            command.Parameters.AddWithValue("@PasswordHash", employee.PasswordHash);
            command.Parameters.AddWithValue("@CreatedAt", employee.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", employee.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Employee employee)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Employees SET
                    EmployeeCode = @EmployeeCode,
                    Name = @Name,
                    Phone = @Phone,
                    Email = @Email,
                    Department = @Department,
                    Designation = @Designation,
                    Status = @Status,
                    Username = @Username,
                    PasswordHash = @PasswordHash,
                    UpdatedAt = @UpdatedAt
                WHERE EmployeeId = @EmployeeId",
                connection);

            command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            command.Parameters.AddWithValue("@EmployeeCode", employee.EmployeeCode);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Phone", employee.Phone);
            command.Parameters.AddWithValue("@Email", employee.Email);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Designation", employee.Designation);
            command.Parameters.AddWithValue("@Status", employee.Status);
            command.Parameters.AddWithValue("@Username", employee.Username);
            command.Parameters.AddWithValue("@PasswordHash", employee.PasswordHash);
            command.Parameters.AddWithValue("@UpdatedAt", employee.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Employees WHERE EmployeeId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        private Employee MapToEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Department = reader.GetString(reader.GetOrdinal("Department")),
                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
