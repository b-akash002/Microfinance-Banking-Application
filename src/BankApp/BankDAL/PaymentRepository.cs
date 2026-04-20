using BankApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankApp.BankDAL
{
    public class PaymentRepository
    {
        private readonly DatabaseHelper _db;

        public PaymentRepository(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Payment> GetAll()
        {
            var payments = new List<Payment>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT p.*, l.LoanType, c.Name as CustomerName, e.Name as CollectedByName
                FROM Payments p
                LEFT JOIN Loans l ON p.LoanId = l.LoanId
                LEFT JOIN Customers c ON p.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON p.CollectedByEmpId = e.EmployeeId
                ORDER BY p.PaymentDate DESC", connection);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var payment = MapToPayment(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("LoanType")))
                {
                    payment.Loan = new Loan { LoanType = reader.GetString(reader.GetOrdinal("LoanType")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    payment.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("CollectedByName")))
                {
                    payment.CollectedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("CollectedByName")) };
                }
                payments.Add(payment);
            }
            return payments;
        }

        public List<Payment> GetByLoan(int loanId)
        {
            var payments = new List<Payment>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT p.*, c.Name as CustomerName, e.Name as CollectedByName
                FROM Payments p
                LEFT JOIN Customers c ON p.CustomerId = c.CustomerId
                LEFT JOIN Employees e ON p.CollectedByEmpId = e.EmployeeId
                WHERE p.LoanId = @LoanId
                ORDER BY p.PaymentDate DESC", connection);
            command.Parameters.AddWithValue("@LoanId", loanId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var payment = MapToPayment(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    payment.Customer = new Customer { Name = reader.GetString(reader.GetOrdinal("CustomerName")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("CollectedByName")))
                {
                    payment.CollectedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("CollectedByName")) };
                }
                payments.Add(payment);
            }
            return payments;
        }

        public List<Payment> GetByCustomer(int customerId)
        {
            var payments = new List<Payment>();
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT p.*, l.LoanType, e.Name as CollectedByName
                FROM Payments p
                LEFT JOIN Loans l ON p.LoanId = l.LoanId
                LEFT JOIN Employees e ON p.CollectedByEmpId = e.EmployeeId
                WHERE p.CustomerId = @CustomerId
                ORDER BY p.PaymentDate DESC", connection);
            command.Parameters.AddWithValue("@CustomerId", customerId);
            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var payment = MapToPayment(reader);
                if (!reader.IsDBNull(reader.GetOrdinal("LoanType")))
                {
                    payment.Loan = new Loan { LoanType = reader.GetString(reader.GetOrdinal("LoanType")) };
                }
                if (!reader.IsDBNull(reader.GetOrdinal("CollectedByName")))
                {
                    payment.CollectedByEmployee = new Employee { Name = reader.GetString(reader.GetOrdinal("CollectedByName")) };
                }
                payments.Add(payment);
            }
            return payments;
        }

        public void Create(Payment payment)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                INSERT INTO Payments (LoanId, CustomerId, Amount, PaymentType, PaymentDate, DueDate, CollectedByEmpId, Status, Remarks, CreatedAt)
                VALUES (@LoanId, @CustomerId, @Amount, @PaymentType, @PaymentDate, @DueDate, @CollectedByEmpId, @Status, @Remarks, @CreatedAt)",
                connection);

            command.Parameters.AddWithValue("@LoanId", payment.LoanId);
            command.Parameters.AddWithValue("@CustomerId", payment.CustomerId);
            command.Parameters.AddWithValue("@Amount", payment.Amount);
            command.Parameters.AddWithValue("@PaymentType", payment.PaymentType);
            command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
            command.Parameters.AddWithValue("@DueDate", payment.DueDate);
            command.Parameters.AddWithValue("@CollectedByEmpId", payment.CollectedByEmpId);
            command.Parameters.AddWithValue("@Status", payment.Status);
            command.Parameters.AddWithValue("@Remarks", payment.Remarks);
            command.Parameters.AddWithValue("@CreatedAt", payment.CreatedAt);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Payment payment)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                UPDATE Payments SET
                    LoanId = @LoanId,
                    CustomerId = @CustomerId,
                    Amount = @Amount,
                    PaymentType = @PaymentType,
                    PaymentDate = @PaymentDate,
                    DueDate = @DueDate,
                    CollectedByEmpId = @CollectedByEmpId,
                    Status = @Status,
                    Remarks = @Remarks
                WHERE PaymentId = @PaymentId",
                connection);

            command.Parameters.AddWithValue("@PaymentId", payment.PaymentId);
            command.Parameters.AddWithValue("@LoanId", payment.LoanId);
            command.Parameters.AddWithValue("@CustomerId", payment.CustomerId);
            command.Parameters.AddWithValue("@Amount", payment.Amount);
            command.Parameters.AddWithValue("@PaymentType", payment.PaymentType);
            command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
            command.Parameters.AddWithValue("@DueDate", payment.DueDate);
            command.Parameters.AddWithValue("@CollectedByEmpId", payment.CollectedByEmpId);
            command.Parameters.AddWithValue("@Status", payment.Status);
            command.Parameters.AddWithValue("@Remarks", payment.Remarks);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Payments WHERE PaymentId = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public decimal GetTotalPaidByLoan(int loanId)
        {
            using var connection = _db.CreateConnection();
            using var command = new SqlCommand(@"
                SELECT ISNULL(SUM(Amount), 0) FROM Payments
                WHERE LoanId = @LoanId AND Status = 'Paid'", connection);
            command.Parameters.AddWithValue("@LoanId", loanId);
            connection.Open();
            return (decimal)command.ExecuteScalar();
        }

        private Payment MapToPayment(SqlDataReader reader)
        {
            return new Payment
            {
                PaymentId = reader.GetInt32(reader.GetOrdinal("PaymentId")),
                LoanId = reader.GetInt32(reader.GetOrdinal("LoanId")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                PaymentType = reader.GetString(reader.GetOrdinal("PaymentType")),
                PaymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
                DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
                CollectedByEmpId = reader.GetInt32(reader.GetOrdinal("CollectedByEmpId")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? "" : reader.GetString(reader.GetOrdinal("Remarks")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }
    }
}
