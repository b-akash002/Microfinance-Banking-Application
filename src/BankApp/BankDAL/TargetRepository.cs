using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class TargetRepository
    {
        private readonly DatabaseHelper _db;

        public TargetRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Target> GetAll()
        {
            var targets = new List<Target>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, e.Name as SMName
                FROM Targets t
                LEFT JOIN Employees e ON t.SMEmpId = e.EmployeeId
                ORDER BY t.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var target = MapToTarget(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    target.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                targets.Add(target);
            }
            return targets;
        }

        public Target? GetById(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, e.Name as SMName
                FROM Targets t
                LEFT JOIN Employees e ON t.SMEmpId = e.EmployeeId
                WHERE t.TargetId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var target = MapToTarget(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    target.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                return target;
            }
            return null;
        }

        public List<Target> GetBySM(int smEmpId)
        {
            var targets = new List<Target>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT * FROM Targets WHERE SMEmpId = @SMEmpId ORDER BY CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@SMEmpId", smEmpId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                targets.Add(MapToTarget(reader));
            }
            return targets;
        }

        public void Create(Target target)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("sp_InsertTarget", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Name", target.Name);
            command.Parameters.AddWithValue("@SpouseName", (object?)target.SpouseName ?? DBNull.Value);
            command.Parameters.AddWithValue("@Phone", target.Phone);
            command.Parameters.AddWithValue("@Address", target.Address);
            command.Parameters.AddWithValue("@Email", (object?)target.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@OccupationType", target.OccupationType);
            command.Parameters.AddWithValue("@MonthlyIncome", target.MonthlyIncome);
            command.Parameters.AddWithValue("@Status", target.Status);
            command.Parameters.AddWithValue("@ConvertedCustomerId", (object?)target.ConvertedCustomerId ?? DBNull.Value);
            command.Parameters.AddWithValue("@SMEmpId", target.SMEmpId);
            command.Parameters.AddWithValue("@Village", target.Village);
            command.Parameters.AddWithValue("@CreatedAt", target.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", target.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Target target)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Targets SET
                    Name = @Name,
                    SpouseName = @SpouseName,
                    Phone = @Phone,
                    Address = @Address,
                    Email = @Email,
                    OccupationType = @OccupationType,
                    MonthlyIncome = @MonthlyIncome,
                    Status = @Status,
                    ConvertedCustomerId = @ConvertedCustomerId,
                    SMEmpId = @SMEmpId,
                    Village = @Village,
                    UpdatedAt = @UpdatedAt
                WHERE TargetId = @TargetId",
                connection);

            command.Parameters.AddWithValue("@TargetId", target.TargetId);
            command.Parameters.AddWithValue("@Name", target.Name);
            command.Parameters.AddWithValue("@SpouseName", (object?)target.SpouseName ?? DBNull.Value);
            command.Parameters.AddWithValue("@Phone", target.Phone);
            command.Parameters.AddWithValue("@Address", target.Address);
            command.Parameters.AddWithValue("@Email", (object?)target.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@OccupationType", target.OccupationType);
            command.Parameters.AddWithValue("@MonthlyIncome", target.MonthlyIncome);
            command.Parameters.AddWithValue("@Status", target.Status);
            command.Parameters.AddWithValue("@ConvertedCustomerId", (object?)target.ConvertedCustomerId ?? DBNull.Value);
            command.Parameters.AddWithValue("@SMEmpId", target.SMEmpId);
            command.Parameters.AddWithValue("@Village", target.Village);
            command.Parameters.AddWithValue("@UpdatedAt", target.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Targets WHERE TargetId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<string> GetVillages()
        {
            var villages = new List<string>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("SELECT DISTINCT Village FROM Targets ORDER BY Village", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                villages.Add(reader.GetString(reader.GetOrdinal("Village")));
            }
            return villages;
        }

        public List<Target> GetByVillage(string village)
        {
            var targets = new List<Target>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, e.Name as SMName
                FROM Targets t
                LEFT JOIN Employees e ON t.SMEmpId = e.EmployeeId
                WHERE t.Village = @Village", connection);
            command.Parameters.AddWithValue("@Village", village);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var target = MapToTarget(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("SMName")))
                {
                    target.SMEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("SMName")) };
                }
                targets.Add(target);
            }
            return targets;
        }

        public void ConvertToCustomer(int targetId, int customerId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Targets SET
                    Status = 'ConvertedToClient',
                    ConvertedCustomerId = @CustomerId,
                    UpdatedAt = @UpdatedAt
                WHERE TargetId = @TargetId",
                connection);

            command.Parameters.AddWithValue("@TargetId", targetId);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            connection.Open();
            command.ExecuteNonQuery();
        }

        private Target MapToTarget(SqlDataReader reader)
        {
            return new Target
            {
                TargetId = reader.GetInt32(reader.GetOrdinal("TargetId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                SpouseName = reader.IsDBNull(reader.GetOrdinal("SpouseName")) ? "" : reader.GetString(reader.GetOrdinal("SpouseName")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Address = reader.GetString(reader.GetOrdinal("Address")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString(reader.GetOrdinal("Email")),
                OccupationType = reader.GetString(reader.GetOrdinal("OccupationType")),
                MonthlyIncome = reader.GetDecimal(reader.GetOrdinal("MonthlyIncome")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ConvertedCustomerId = reader.IsDBNull(reader.GetOrdinal("ConvertedCustomerId")) ? null : reader.GetInt32(reader.GetOrdinal("ConvertedCustomerId")),
                SMEmpId = reader.GetInt32(reader.GetOrdinal("SMEmpId")),
                Village = reader.GetString(reader.GetOrdinal("Village")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
