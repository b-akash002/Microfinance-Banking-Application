using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class ArrearRepository
    {
        private readonly DatabaseHelper _db;

        public ArrearRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Arrear> GetAll()
        {
            var arrears = new List<Arrear>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, l.LoanType, c.Name as CustomerName, e.Name as ReportedByName
                FROM Arrears a
                LEFT JOIN Loans l ON a.LoanId = l.LoanId
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON a.ReportedByEmpId = e.EmployeeId
                ORDER BY a.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var arrear = MapToArrear(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("LoanType")))
                {
                    arrear.Loan = new Loan { LoanType = reader.GetString(reader.GetOrdinal("LoanType")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    arrear.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ReportedByName")))
                {
                    arrear.ReportedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ReportedByName")) };
                }
                arrears.Add(arrear);
            }
            return arrears;
        }

        public List<Arrear> GetByLoan(int loanId)
        {
            var arrears = new List<Arrear>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, c.Name as CustomerName, e.Name as ReportedByName
                FROM Arrears a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON a.ReportedByEmpId = e.EmployeeId
                WHERE a.LoanId = @LoanId
                ORDER BY a.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@LoanId", loanId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var arrear = MapToArrear(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    arrear.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ReportedByName")))
                {
                    arrear.ReportedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ReportedByName")) };
                }
                arrears.Add(arrear);
            }
            return arrears;
        }

        public List<Arrear> GetByCustomer(int customerId)
        {
            var arrears = new List<Arrear>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, l.LoanType, e.Name as ReportedByName
                FROM Arrears a
                LEFT JOIN Loans l ON a.LoanId = l.LoanId
                LEFT JOIN Employees e ON a.ReportedByEmpId = e.EmployeeId
                WHERE a.CustomerId = @CustomerId
                ORDER BY a.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var arrear = MapToArrear(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("LoanType")))
                {
                    arrear.Loan = new Loan { LoanType = reader.GetString(reader.GetOrdinal("LoanType")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ReportedByName")))
                {
                    arrear.ReportedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ReportedByName")) };
                }
                arrears.Add(arrear);
            }
            return arrears;
        }

        public List<Arrear> GetActiveArrears()
        {
            var arrears = new List<Arrear>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, l.LoanType, c.Name as CustomerName, e.Name as ReportedByName
                FROM Arrears a
                LEFT JOIN Loans l ON a.LoanId = l.LoanId
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON a.ReportedByEmpId = e.EmployeeId
                WHERE a.Status = 'Active'
                ORDER BY a.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var arrear = MapToArrear(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("LoanType")))
                {
                    arrear.Loan = new Loan { LoanType = reader.GetString(reader.GetOrdinal("LoanType")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    arrear.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ReportedByName")))
                {
                    arrear.ReportedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ReportedByName")) };
                }
                arrears.Add(arrear);
            }
            return arrears;
        }

        public void Create(Arrear arrear)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Arrears (LoanId, CustomerId, PaymentId, ArrearAmount, ArrearType, Status, ReportedByEmpId, ResolutionDate, Remarks, CreatedAt, UpdatedAt)
                VALUES (@LoanId, @CustomerId, @PaymentId, @ArrearAmount, @ArrearType, @Status, @ReportedByEmpId, @ResolutionDate, @Remarks, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@LoanId", arrear.LoanId);
            command.Parameters.AddWithValue("@CustomerId", arrear.CustomerId);
            command.Parameters.AddWithValue("@PaymentId", (object?)arrear.PaymentId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ArrearAmount", arrear.ArrearAmount);
            command.Parameters.AddWithValue("@ArrearType", arrear.ArrearType);
            command.Parameters.AddWithValue("@Status", arrear.Status);
            command.Parameters.AddWithValue("@ReportedByEmpId", arrear.ReportedByEmpId);
            command.Parameters.AddWithValue("@ResolutionDate", (object?)arrear.ResolutionDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Remarks", arrear.Remarks);
            command.Parameters.AddWithValue("@CreatedAt", arrear.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", arrear.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Arrear arrear)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Arrears SET
                    LoanId = @LoanId,
                    CustomerId = @CustomerId,
                    PaymentId = @PaymentId,
                    ArrearAmount = @ArrearAmount,
                    ArrearType = @ArrearType,
                    Status = @Status,
                    ReportedByEmpId = @ReportedByEmpId,
                    ResolutionDate = @ResolutionDate,
                    Remarks = @Remarks,
                    UpdatedAt = @UpdatedAt
                WHERE ArrearId = @ArrearId",
                connection);

            command.Parameters.AddWithValue("@ArrearId", arrear.ArrearId);
            command.Parameters.AddWithValue("@LoanId", arrear.LoanId);
            command.Parameters.AddWithValue("@CustomerId", arrear.CustomerId);
            command.Parameters.AddWithValue("@PaymentId", (object?)arrear.PaymentId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ArrearAmount", arrear.ArrearAmount);
            command.Parameters.AddWithValue("@ArrearType", arrear.ArrearType);
            command.Parameters.AddWithValue("@Status", arrear.Status);
            command.Parameters.AddWithValue("@ReportedByEmpId", arrear.ReportedByEmpId);
            command.Parameters.AddWithValue("@ResolutionDate", (object?)arrear.ResolutionDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Remarks", arrear.Remarks);
            command.Parameters.AddWithValue("@UpdatedAt", arrear.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void ResolveArrear(int arrearId, DateTime resolutionDate, string remarks)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Arrears SET
                    Status = 'Resolved',
                    ResolutionDate = @ResolutionDate,
                    Remarks = @Remarks,
                    UpdatedAt = @UpdatedAt
                WHERE ArrearId = @ArrearId",
                connection);

            command.Parameters.AddWithValue("@ArrearId", arrearId);
            command.Parameters.AddWithValue("@ResolutionDate", resolutionDate);
            command.Parameters.AddWithValue("@Remarks", remarks);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Arrears WHERE ArrearId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public decimal GetTotalArrearsByLoan(int loanId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT ISNULL(SUM(ArrearAmount), 0) FROM Arrears
                WHERE LoanId = @LoanId AND Status = 'Active'", connection);
            command.Parameters.AddWithValue("@LoanId", loanId);
            connection.Open();
            return (decimal)command.ExecuteScalar();
        }

        private Arrear MapToArrear(SqlDataReader reader)
        {
            return new Arrear
            {
                ArrearId = reader.GetInt32(reader.GetOrdinal("ArrearId")),
                LoanId = reader.GetInt32(reader.GetOrdinal("LoanId")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                PaymentId = reader.IsDBNull(reader.GetOrdinal("PaymentId")) ? null : reader.GetInt32(reader.GetOrdinal("PaymentId")),
                ArrearAmount = reader.GetDecimal(reader.GetOrdinal("ArrearAmount")),
                ArrearType = reader.GetString(reader.GetOrdinal("ArrearType")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ReportedByEmpId = reader.GetInt32(reader.GetOrdinal("ReportedByEmpId")),
                ResolutionDate = reader.IsDBNull(reader.GetOrdinal("ResolutionDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ResolutionDate")),
                Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? "" : reader.GetString(reader.GetOrdinal("Remarks")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}

