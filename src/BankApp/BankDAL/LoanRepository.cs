using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class LoanRepository
    {
        private readonly DatabaseHelper _db;

        public LoanRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Loan> GetAll()
        {
            var loans = new List<Loan>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT l.*, ac.Balance, c.Name as CustomerName
                FROM Loans l
                LEFT JOIN Accounts ac ON l.AccountId = ac.AccountId
                LEFT JOIN Customers c ON l.CustomerId = c.CustomerId
                ORDER BY l.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                loans.Add(MapToLoan(reader));
            }
            return loans;
        }

        public Loan? GetById(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT l.*, ac.Balance, c.Name as CustomerName
                FROM Loans l
                LEFT JOIN Accounts ac ON l.AccountId = ac.AccountId
                LEFT JOIN Customers c ON l.CustomerId = c.CustomerId
                WHERE l.LoanId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapToLoan(reader);
            }
            return null;
        }

        public List<Loan> GetByCustomer(int customerId)
        {
            var loans = new List<Loan>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT l.*, ac.Balance, c.Name as CustomerName
                FROM Loans l
                LEFT JOIN Accounts ac ON l.AccountId = ac.AccountId
                LEFT JOIN Customers c ON l.CustomerId = c.CustomerId
                WHERE l.CustomerId = @CustomerId
                ORDER BY l.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                loans.Add(MapToLoan(reader));
            }
            return loans;
        }

        public List<Loan> GetByStatus(string status)
        {
            var loans = new List<Loan>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT l.*, ac.Balance, c.Name as CustomerName
                FROM Loans l
                LEFT JOIN Accounts ac ON l.AccountId = ac.AccountId
                LEFT JOIN Customers c ON l.CustomerId = c.CustomerId
                WHERE l.Status = @Status
                ORDER BY l.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@Status", status);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                loans.Add(MapToLoan(reader));
            }
            return loans;
        }

        public void Create(Loan loan)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Loans (CustomerId, AccountId, LoanType, Principal, InterestRate, TermMonths, Status, Purpose, ApprovedByBMEmpId, ApprovedByBCMEmpId, DisbursementDate, IsLoanClosed, EMIsPaid, CurrentEMINumber, EMIPaymentStatus, CreatedAt, UpdatedAt)
                VALUES (@CustomerId, @AccountId, @LoanType, @Principal, @InterestRate, @TermMonths, @Status, @Purpose, @ApprovedByBMEmpId, @ApprovedByBCMEmpId, @DisbursementDate, @IsLoanClosed, @EMIsPaid, @CurrentEMINumber, @EMIPaymentStatus, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@CustomerId", loan.CustomerId);
            command.Parameters.AddWithValue("@AccountId", loan.AccountId);
            command.Parameters.AddWithValue("@LoanType", loan.LoanType);
            command.Parameters.AddWithValue("@Principal", loan.Principal);
            command.Parameters.AddWithValue("@InterestRate", loan.InterestRate);
            command.Parameters.AddWithValue("@TermMonths", loan.TermMonths);
            command.Parameters.AddWithValue("@Status", loan.Status);
            command.Parameters.AddWithValue("@Purpose", (object?)loan.Purpose ?? DBNull.Value);
            command.Parameters.AddWithValue("@ApprovedByBMEmpId", (object?)loan.ApprovedByBMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ApprovedByBCMEmpId", (object?)loan.ApprovedByBCMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@DisbursementDate", (object?)loan.DisbursementDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsLoanClosed", loan.IsLoanClosed);
            command.Parameters.AddWithValue("@EMIsPaid", loan.EMIsPaid);
            command.Parameters.AddWithValue("@CurrentEMINumber", loan.CurrentEMINumber);
            command.Parameters.AddWithValue("@EMIPaymentStatus", loan.EMIPaymentStatus);
            command.Parameters.AddWithValue("@CreatedAt", loan.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", loan.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Loan loan)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Loans SET
                    CustomerId = @CustomerId,
                    AccountId = @AccountId,
                    LoanType = @LoanType,
                    Principal = @Principal,
                    InterestRate = @InterestRate,
                    TermMonths = @TermMonths,
                    Status = @Status,
                    Purpose = @Purpose,
                    ApprovedByBMEmpId = @ApprovedByBMEmpId,
                    ApprovedByBCMEmpId = @ApprovedByBCMEmpId,
                    DisbursementDate = @DisbursementDate,
                    IsLoanClosed = @IsLoanClosed,
                    EMIsPaid = @EMIsPaid,
                    CurrentEMINumber = @CurrentEMINumber,
                    EMIPaymentStatus = @EMIPaymentStatus,
                    UpdatedAt = @UpdatedAt
                WHERE LoanId = @LoanId", connection);

            command.Parameters.AddWithValue("@LoanId", loan.LoanId);
            command.Parameters.AddWithValue("@CustomerId", loan.CustomerId);
            command.Parameters.AddWithValue("@AccountId", loan.AccountId);
            command.Parameters.AddWithValue("@LoanType", loan.LoanType);
            command.Parameters.AddWithValue("@Principal", loan.Principal);
            command.Parameters.AddWithValue("@InterestRate", loan.InterestRate);
            command.Parameters.AddWithValue("@TermMonths", loan.TermMonths);
            command.Parameters.AddWithValue("@Status", loan.Status);
            command.Parameters.AddWithValue("@Purpose", (object?)loan.Purpose ?? DBNull.Value);
            command.Parameters.AddWithValue("@ApprovedByBMEmpId", (object?)loan.ApprovedByBMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ApprovedByBCMEmpId", (object?)loan.ApprovedByBCMEmpId ?? DBNull.Value);
            command.Parameters.AddWithValue("@DisbursementDate", (object?)loan.DisbursementDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsLoanClosed", loan.IsLoanClosed);
            command.Parameters.AddWithValue("@EMIsPaid", loan.EMIsPaid);
            command.Parameters.AddWithValue("@CurrentEMINumber", loan.CurrentEMINumber);
            command.Parameters.AddWithValue("@EMIPaymentStatus", loan.EMIPaymentStatus);
            command.Parameters.AddWithValue("@UpdatedAt", loan.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Loans WHERE LoanId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public decimal GetTotalOutstandingByCustomer(int customerId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT ISNULL(SUM((l.Principal + (l.Principal * l.InterestRate * l.TermMonths / 100 / 12)) - ISNULL((SELECT SUM(Amount) FROM Payments WHERE LoanId = l.LoanId AND Status = 'Paid'), 0)), 0)
                FROM Loans l
                WHERE l.CustomerId = @CustomerId AND l.Status IN ('Active', 'Disbursed')", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();
            return (decimal)command.ExecuteScalar();
        }

        public void UpdateEMIStatus(int loanId, int emiNumber, int status)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Loans SET
                    CurrentEMINumber = @CurrentEMINumber,
                    EMIPaymentStatus = @EMIPaymentStatus,
                    UpdatedAt = @UpdatedAt
                WHERE LoanId = @LoanId", connection);

            command.Parameters.AddWithValue("@LoanId", loanId);
            command.Parameters.AddWithValue("@CurrentEMINumber", emiNumber + 1);
            command.Parameters.AddWithValue("@EMIPaymentStatus", status);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void CloseLoan(int loanId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Loans SET
                    IsLoanClosed = 1,
                    Status = 'Closed',
                    UpdatedAt = @UpdatedAt
                WHERE LoanId = @LoanId", connection);

            command.Parameters.AddWithValue("@LoanId", loanId);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            connection.Open();
            command.ExecuteNonQuery();
        }

        private Loan MapToLoan(SqlDataReader reader)
        {
            return new Loan
            {
                LoanId = reader.GetInt32(reader.GetOrdinal("LoanId")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                AccountId = reader.GetInt32(reader.GetOrdinal("AccountId")),
                LoanType = reader.GetString(reader.GetOrdinal("LoanType")),
                Principal = reader.GetDecimal(reader.GetOrdinal("Principal")),
                InterestRate = reader.GetDecimal(reader.GetOrdinal("InterestRate")),
                TermMonths = reader.GetInt32(reader.GetOrdinal("TermMonths")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Purpose = reader.IsDBNull(reader.GetOrdinal("Purpose")) ? "" : reader.GetString(reader.GetOrdinal("Purpose")),
                ApprovedByBMEmpId = reader.IsDBNull(reader.GetOrdinal("ApprovedByBMEmpId")) ? null : reader.GetInt32(reader.GetOrdinal("ApprovedByBMEmpId")),
                ApprovedByBCMEmpId = reader.IsDBNull(reader.GetOrdinal("ApprovedByBCMEmpId")) ? null : reader.GetInt32(reader.GetOrdinal("ApprovedByBCMEmpId")),
                DisbursementDate = reader.IsDBNull(reader.GetOrdinal("DisbursementDate")) ? null : reader.GetDateTime(reader.GetOrdinal("DisbursementDate")),
                IsLoanClosed = reader.GetBoolean(reader.GetOrdinal("IsLoanClosed")),
                EMIsPaid = reader.GetInt32(reader.GetOrdinal("EMIsPaid")),
                CurrentEMINumber = reader.GetInt32(reader.GetOrdinal("CurrentEMINumber")),
                EMIPaymentStatus = reader.GetInt32(reader.GetOrdinal("EMIPaymentStatus")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
