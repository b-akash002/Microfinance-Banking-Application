using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class AccountRepository
    {
        private readonly DatabaseHelper _db;

        public AccountRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Account> GetAll()
        {
            var accounts = new List<Account>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, c.Name as CustomerName, e.Name as OpenedByName
                FROM Accounts a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON a.OpenedByEmpId = e.EmployeeId
                ORDER BY a.CreatedAt DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var account = MapToAccount(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    account.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("OpenedByName")))
                {
                    account.OpenedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("OpenedByName")) };
                }
                accounts.Add(account);
            }
            return accounts;
        }

        public Account? GetById(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, c.Name as CustomerName, e.Name as OpenedByName
                FROM Accounts a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON a.OpenedByEmpId = e.EmployeeId
                WHERE a.AccountId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var account = MapToAccount(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    account.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("OpenedByName")))
                {
                    account.OpenedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("OpenedByName")) };
                }
                return account;
            }
            return null;
        }

        public List<Account> GetByCustomer(int customerId)
        {
            var accounts = new List<Account>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, e.Name as OpenedByName
                FROM Accounts a
                LEFT JOIN Employees e ON a.OpenedByEmpId = e.EmployeeId
                WHERE a.CustomerId = @CustomerId
                ORDER BY a.CreatedAt DESC", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var account = MapToAccount(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("OpenedByName")))
                {
                    account.OpenedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("OpenedByName")) };
                }
                accounts.Add(account);
            }
            return accounts;
        }

        public Account? GetByAccountNumber(string accountNumber)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT a.*, c.Name as CustomerName, e.Name as OpenedByName
                FROM Accounts a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON a.OpenedByEmpId = e.EmployeeId
                WHERE a.AccountNumber = @AccountNumber", connection);
            command.Parameters.AddWithValue("@AccountNumber", accountNumber);
            connection.Open();

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var account = MapToAccount(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    account.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("OpenedByName")))
                {
                    account.OpenedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("OpenedByName")) };
                }
                return account;
            }
            return null;
        }

        public void Create(Account account)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Accounts (AccountNumber, AccountType, Balance, CustomerId, OpenedByEmpId, Status, OpeningDate, CreatedAt, UpdatedAt)
                VALUES (@AccountNumber, @AccountType, @Balance, @CustomerId, @OpenedByEmpId, @Status, @OpeningDate, @CreatedAt, @UpdatedAt)",
                connection);

            command.Parameters.AddWithValue("@AccountNumber", account.AccountNumber);
            command.Parameters.AddWithValue("@AccountType", account.AccountType);
            command.Parameters.AddWithValue("@Balance", account.Balance);
            command.Parameters.AddWithValue("@CustomerId", account.CustomerId);
            command.Parameters.AddWithValue("@OpenedByEmpId", account.OpenedByEmpId);
            command.Parameters.AddWithValue("@Status", account.Status);
            command.Parameters.AddWithValue("@OpeningDate", account.OpeningDate);
            command.Parameters.AddWithValue("@CreatedAt", account.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", account.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Account account)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Accounts SET
                    AccountNumber = @AccountNumber,
                    AccountType = @AccountType,
                    Balance = @Balance,
                    CustomerId = @CustomerId,
                    OpenedByEmpId = @OpenedByEmpId,
                    Status = @Status,
                    OpeningDate = @OpeningDate,
                    UpdatedAt = @UpdatedAt
                WHERE AccountId = @AccountId",
                connection);

            command.Parameters.AddWithValue("@AccountId", account.AccountId);
            command.Parameters.AddWithValue("@AccountNumber", account.AccountNumber);
            command.Parameters.AddWithValue("@AccountType", account.AccountType);
            command.Parameters.AddWithValue("@Balance", account.Balance);
            command.Parameters.AddWithValue("@CustomerId", account.CustomerId);
            command.Parameters.AddWithValue("@OpenedByEmpId", account.OpenedByEmpId);
            command.Parameters.AddWithValue("@Status", account.Status);
            command.Parameters.AddWithValue("@OpeningDate", account.OpeningDate);
            command.Parameters.AddWithValue("@UpdatedAt", account.UpdatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void UpdateBalance(int accountId, decimal newBalance)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Accounts SET
                    Balance = @Balance,
                    UpdatedAt = @UpdatedAt
                WHERE AccountId = @AccountId",
                connection);

            command.Parameters.AddWithValue("@AccountId", accountId);
            command.Parameters.AddWithValue("@Balance", newBalance);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Accounts WHERE AccountId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public decimal GetTotalBalanceByCustomer(int customerId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT ISNULL(SUM(Balance), 0) FROM Accounts
                WHERE CustomerId = @CustomerId AND Status = 'Active'", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();
            return (decimal)command.ExecuteScalar();
        }

        private Account MapToAccount(SqlDataReader reader)
        {
            return new Account
            {
                AccountId = reader.GetInt32(reader.GetOrdinal("AccountId")),
                AccountNumber = reader.GetString(reader.GetOrdinal("AccountNumber")),
                AccountType = reader.GetString(reader.GetOrdinal("AccountType")),
                Balance = reader.GetDecimal(reader.GetOrdinal("Balance")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                OpenedByEmpId = reader.GetInt32(reader.GetOrdinal("OpenedByEmpId")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                OpeningDate = reader.GetDateTime(reader.GetOrdinal("OpeningDate")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}

