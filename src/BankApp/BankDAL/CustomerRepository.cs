using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class CustomerRepository
    {
        private readonly DatabaseHelper _db;

        public CustomerRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Customer> GetAll()
        {
            var customers = new List<Customer>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT c.*, g.GroupName, sm.Name as SMName, bm.Name as BMName, bcm.Name as BCMName
                FROM Customers c
                LEFT JOIN Groups g ON c.GroupId = g.GroupId
                LEFT JOIN Employees sm ON c.SMEmpId = sm.EmployeeId
                LEFT JOIN Employees bm ON c.BMEmpId = bm.EmployeeId
                LEFT JOIN Employees bcm ON c.BCMEmpId = bcm.EmployeeId
                ORDER BY c.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var customer = MapToCustomer(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("GroupName")))
                {
                    customer.Group = new Group { GroupName = reader.GetString(reader.GetOrdinal("GroupName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    customer.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("BMName")))
                {
                    customer.BMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("BMName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("BCMName")))
                {
                    customer.BCMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("BCMName")) };
                }
                customers.Add(customer);
            }
            return customers;
        }

        public Customer? GetById(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT c.*, g.GroupName, sm.Name as SMName, bm.Name as BMName, bcm.Name as BCMName
                FROM Customers c
                LEFT JOIN Groups g ON c.GroupId = g.GroupId
                LEFT JOIN Employees sm ON c.SMEmpId = sm.EmployeeId
                LEFT JOIN Employees bm ON c.BMEmpId = bm.EmployeeId
                LEFT JOIN Employees bcm ON c.BCMEmpId = bcm.EmployeeId
                WHERE c.CustomerId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var customer = MapToCustomer(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("GroupName")))
                {
                    customer.Group = new Group { GroupName = reader.GetString(reader.GetOrdinal("GroupName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    customer.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("BMName")))
                {
                    customer.BMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("BMName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("BCMName")))
                {
                    customer.BCMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("BCMName")) };
                }
                return customer;
            }
            return null;
        }

        public List<Customer> GetByGroup(int groupId)
        {
            var customers = new List<Customer>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT * FROM Customers WHERE GroupId = @GroupId ORDER BY CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@GroupId", groupId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                customers.Add(MapToCustomer(reader));
            }
            return customers;
        }

        public void Create(Customer customer)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Customers (Name, Email, Phone, Address, GroupId, SMEmpId, BMEmpId, BCMEmpId, Status, CreatedAt, UpdatedAt)
                VALUES (@Name, @Email, @Phone, @Address, @GroupId, @SMEmpId, @BMEmpId, @BCMEmpId, @Status, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@Name", customer.Name);
            command.Parameters.AddWithValue("@Email", (object?)customer.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@Phone", customer.Phone);
            command.Parameters.AddWithValue("@Address", customer.Address);
            command.Parameters.AddWithValue("@GroupId", (object?)customer.GroupId ?? DBNull.Value);
            command.Parameters.AddWithValue("@SMEmpId", customer.SMEmpId);
            command.Parameters.AddWithValue("@BMEmpId", (object?)customer.BMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@BCMEmpId", (object?)customer.BCMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", customer.Status);
            command.Parameters.AddWithValue("@CreatedAt", customer.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", customer.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Customer customer)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Customers SET
                    Name = @Name,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    GroupId = @GroupId,
                    SMEmpId = @SMEmpId,
                    BMEmpId = @BMEmpId,
                    BCMEmpId = @BCMEmpId,
                    Status = @Status,
                    UpdatedAt = @UpdatedAt
                WHERE CustomerId = @CustomerId",
                connection);

            command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
            command.Parameters.AddWithValue("@Name", customer.Name);
            command.Parameters.AddWithValue("@Email", (object?)customer.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@Phone", customer.Phone);
            command.Parameters.AddWithValue("@Address", customer.Address);
            command.Parameters.AddWithValue("@GroupId", (object?)customer.GroupId ?? DBNull.Value);
            command.Parameters.AddWithValue("@SMEmpId", customer.SMEmpId);
            command.Parameters.AddWithValue("@BMEmpId", (object?)customer.BMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@BCMEmpId", (object?)customer.BCMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", customer.Status);
            command.Parameters.AddWithValue("@UpdatedAt", customer.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Customers WHERE CustomerId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        private Customer MapToCustomer(SqlDataReader reader)
        {
            return new Customer
            {
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Address = reader.GetString(reader.GetOrdinal("Address")),
                GroupId = reader.IsDBNull(reader.GetOrdinal("GroupId")) ? null : reader.GetInt32(reader.GetOrdinal("GroupId")),
                SMEmpId = reader.GetInt32(reader.GetOrdinal("SMEmpId")),
                BMEmpId = reader.IsDBNull(reader.GetOrdinal("BMEmpId")) ? null : reader.GetInt32(reader.GetOrdinal("BMEmpId")),
                BCMEmpId = reader.IsDBNull(reader.GetOrdinal("BCMEmpId")) ? null : reader.GetInt32(reader.GetOrdinal("BCMEmpId")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}

