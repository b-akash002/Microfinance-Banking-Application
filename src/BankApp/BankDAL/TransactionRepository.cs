using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class TransactionRepository
    {
        private readonly DatabaseHelper _db;

        public TransactionRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Transaction> GetAll()
        {
            var transactions = new List<Transaction>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, c.Name as CustomerName, e.Name as ProcessedByName
                FROM Transactions t
                LEFT JOIN Customers c ON t.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON t.ProcessedByEmpId = e.EmployeeId
                ORDER BY t.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var transaction = MapToTransaction(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    transaction.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ProcessedByName")))
                {
                    transaction.ProcessedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ProcessedByName")) };
                }
                transactions.Add(transaction);
            }
            return transactions;
        }

        public List<Transaction> GetByCustomer(int customerId)
        {
            var transactions = new List<Transaction>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, e.Name as ProcessedByName
                FROM Transactions t
                LEFT JOIN Employees e ON t.ProcessedByEmpId = e.EmployeeId
                WHERE t.CustomerId = @CustomerId
                ORDER BY t.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var transaction = MapToTransaction(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("ProcessedByName")))
                {
                    transaction.ProcessedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ProcessedByName")) };
                }
                transactions.Add(transaction);
            }
            return transactions;
        }

        public List<Transaction> GetByEmployee(int employeeId)
        {
            var transactions = new List<Transaction>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, c.Name as CustomerName
                FROM Transactions t
                LEFT JOIN Customers c ON t.CustomerId = c.CustomerId
                WHERE t.ProcessedByEmpId = @EmployeeId
                ORDER BY t.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@EmployeeId", employeeId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var transaction = MapToTransaction(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    transaction.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                transactions.Add(transaction);
            }
            return transactions;
        }

        public void Create(Transaction transaction)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Transactions (CustomerId, TransactionType, Amount, Description, ProcessedByEmpId, TransactionDate, Status, ReferenceNumber, CreatedAt, UpdatedAt)
                VALUES (@CustomerId, @TransactionType, @Amount, @Description, @ProcessedByEmpId, @TransactionDate, @Status, @ReferenceNumber, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@CustomerId", transaction.CustomerId);
            command.Parameters.AddWithValue("@TransactionType", transaction.TransactionType);
            command.Parameters.AddWithValue("@Amount", transaction.Amount);
            command.Parameters.AddWithValue("@Description", transaction.Description);
            command.Parameters.AddWithValue("@ProcessedByEmpId", transaction.ProcessedByEmpId);
            command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
            command.Parameters.AddWithValue("@Status", transaction.Status);
            command.Parameters.AddWithValue("@ReferenceNumber", transaction.ReferenceNumber);
            command.Parameters.AddWithValue("@CreatedAt", transaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", transaction.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Transaction transaction)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Transactions SET
                    CustomerId = @CustomerId,
                    TransactionType = @TransactionType,
                    Amount = @Amount,
                    Description = @Description,
                    ProcessedByEmpId = @ProcessedByEmpId,
                    TransactionDate = @TransactionDate,
                    Status = @Status,
                    ReferenceNumber = @ReferenceNumber,
                    UpdatedAt = @UpdatedAt
                WHERE TransactionId = @TransactionId",
                connection);

            command.Parameters.AddWithValue("@TransactionId", transaction.TransactionId);
            command.Parameters.AddWithValue("@CustomerId", transaction.CustomerId);
            command.Parameters.AddWithValue("@TransactionType", transaction.TransactionType);
            command.Parameters.AddWithValue("@Amount", transaction.Amount);
            command.Parameters.AddWithValue("@Description", transaction.Description);
            command.Parameters.AddWithValue("@ProcessedByEmpId", transaction.ProcessedByEmpId);
            command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
            command.Parameters.AddWithValue("@Status", transaction.Status);
            command.Parameters.AddWithValue("@ReferenceNumber", transaction.ReferenceNumber);
            command.Parameters.AddWithValue("@UpdatedAt", transaction.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public Transaction? GetById(int transactionId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, c.Name as CustomerName, e.Name as ProcessedByName
                FROM Transactions t
                LEFT JOIN Customers c ON t.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON t.ProcessedByEmpId = e.EmployeeId
                WHERE t.TransactionId = @TransactionId", connection);
            command.Parameters.AddWithValue("@TransactionId", transactionId);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var transaction = MapToTransaction(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    transaction.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ProcessedByName")))
                {
                    transaction.ProcessedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ProcessedByName")) };
                }
                return transaction;
            }
            return null;
        }

        public List<Transaction> GetByAccount(int accountId)
        {
            var transactions = new List<Transaction>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT t.*, c.Name as CustomerName, e.Name as ProcessedByName
                FROM Transactions t
                LEFT JOIN Customers c ON t.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON t.ProcessedByEmpId = e.EmployeeId
                WHERE t.AccountId = @AccountId
                ORDER BY t.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@AccountId", accountId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var transaction = MapToTransaction(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    transaction.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("ProcessedByName")))
                {
                    transaction.ProcessedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("ProcessedByName")) };
                }
                transactions.Add(transaction);
            }
            return transactions;
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Transactions WHERE TransactionId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public decimal GetTotalTransactionsByCustomer(int customerId, DateTime startDate, DateTime endDate)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT ISNULL(SUM(CASE WHEN TransactionType = 'Credit' THEN Amount ELSE -Amount END), 0)
                FROM Transactions
                WHERE CustomerId = @CustomerId AND TransactionDate BETWEEN @StartDate AND @EndDate AND Status = 'Completed'", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            command.Parameters.AddWithValue("@StartDate", startDate);
            command.Parameters.AddWithValue("@EndDate", endDate);
            connection.Open();
            return (decimal)command.ExecuteScalar();
        }

        private Transaction MapToTransaction(SqlDataReader reader)
        {
            return new Transaction
            {
                TransactionId = reader.GetInt32(reader.GetOrdinal("TransactionId")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString(reader.GetOrdinal("Description")),
                ProcessedByEmpId = reader.GetInt32(reader.GetOrdinal("ProcessedByEmpId")),
                TransactionDate = reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ReferenceNumber = reader.IsDBNull(reader.GetOrdinal("ReferenceNumber")) ? "" : reader.GetString(reader.GetOrdinal("ReferenceNumber")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}

