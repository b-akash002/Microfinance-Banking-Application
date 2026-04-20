using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class TransactionService
    {
        private readonly TransactionRepository _transactionRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly AccountRepository _accountRepository;

        public TransactionService(DatabaseHelper db)
        {
            _transactionRepository = new TransactionRepository(db);
            _customerRepository = new CustomerRepository(db);
            _employeeRepository = new EmployeeRepository(db);
            _accountRepository = new AccountRepository(db);
        }

        public List<Transaction> GetAll()
        {
            return _transactionRepository.GetAll();
        }

        public List<Transaction> GetByCustomer(int customerId)
        {
            return _transactionRepository.GetByCustomer(customerId);
        }

        public List<Transaction> GetByEmployee(int employeeId)
        {
            return _transactionRepository.GetByEmployee(employeeId);
        }

        public void Create(Transaction transaction)
        {
            // Business logic validation
            if (transaction.Amount <= 0)
                throw new ArgumentException("Transaction amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(transaction.TransactionType))
                throw new ArgumentException("Transaction type is required");

            if (!new[] { "Credit", "Debit", "Transfer" }.Contains(transaction.TransactionType))
                throw new ArgumentException("Invalid transaction type");

            // Validate customer exists
            var customer = _customerRepository.GetById(transaction.CustomerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            // Validate employee exists
            var employee = _employeeRepository.GetById(transaction.ProcessedByEmpId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            // Generate reference number if not provided
            if (string.IsNullOrWhiteSpace(transaction.ReferenceNumber))
            {
                transaction.ReferenceNumber = GenerateReferenceNumber();
            }

            // Set default values
            transaction.TransactionDate = DateTime.UtcNow;
            transaction.Status = "Completed";
            transaction.CreatedAt = DateTime.UtcNow;
            transaction.UpdatedAt = DateTime.UtcNow;

            // Update account balance for credit/debit transactions
            if (transaction.TransactionType == "Credit" || transaction.TransactionType == "Debit")
            {
                var accounts = _accountRepository.GetByCustomer(transaction.CustomerId);
                if (accounts.Any())
                {
                    var account = accounts.First();
                    if (transaction.TransactionType == "Credit")
                    {
                        account.Balance += transaction.Amount;
                    }
                    else if (transaction.TransactionType == "Debit")
                    {
                        if (account.Balance < transaction.Amount)
                            throw new ArgumentException("Insufficient account balance");

                        account.Balance -= transaction.Amount;
                    }
                    _accountRepository.UpdateBalance(account.AccountId, account.Balance);
                }
            }

            _transactionRepository.Create(transaction);
        }

        public void ProcessTransfer(int fromCustomerId, int toCustomerId, decimal amount, int processedByEmpId, string description = "")
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be greater than zero");

            // Validate customers exist
            var fromCustomer = _customerRepository.GetById(fromCustomerId);
            var toCustomer = _customerRepository.GetById(toCustomerId);
            if (fromCustomer == null || toCustomer == null)
                throw new ArgumentException("Invalid customer IDs");

            // Check if sender has sufficient balance
            var fromAccounts = _accountRepository.GetByCustomer(fromCustomerId);
            if (!fromAccounts.Any() || fromAccounts.First().Balance < amount)
                throw new ArgumentException("Insufficient balance for transfer");

            // Create debit transaction for sender
            var debitTransaction = new Transaction
            {
                CustomerId = fromCustomerId,
                TransactionType = "Debit",
                Amount = amount,
                Description = string.IsNullOrWhiteSpace(description) ? $"Transfer to {toCustomer.Name}" : description,
                ProcessedByEmpId = processedByEmpId,
                ReferenceNumber = GenerateReferenceNumber(),
                TransactionDate = DateTime.UtcNow,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create credit transaction for receiver
            var creditTransaction = new Transaction
            {
                CustomerId = toCustomerId,
                TransactionType = "Credit",
                Amount = amount,
                Description = string.IsNullOrWhiteSpace(description) ? $"Transfer from {fromCustomer.Name}" : description,
                ProcessedByEmpId = processedByEmpId,
                ReferenceNumber = debitTransaction.ReferenceNumber, // Same reference for linked transactions
                TransactionDate = DateTime.UtcNow,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Update account balances
            var fromAccount = fromAccounts.First();
            var toAccounts = _accountRepository.GetByCustomer(toCustomerId);
            if (toAccounts.Any())
            {
                var toAccount = toAccounts.First();

                fromAccount.Balance -= amount;
                toAccount.Balance += amount;

                _accountRepository.UpdateBalance(fromAccount.AccountId, fromAccount.Balance);
                _accountRepository.UpdateBalance(toAccount.AccountId, toAccount.Balance);
            }

            // Save transactions
            _transactionRepository.Create(debitTransaction);
            _transactionRepository.Create(creditTransaction);
        }

        public decimal GetTotalTransactionsByCustomer(int customerId, DateTime startDate, DateTime endDate)
        {
            return _transactionRepository.GetTotalTransactionsByCustomer(customerId, startDate, endDate);
        }

        public void Update(Transaction transaction)
        {
            // Business logic validation
            if (transaction.Amount <= 0)
                throw new ArgumentException("Transaction amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(transaction.TransactionType))
                throw new ArgumentException("Transaction type is required");

            transaction.UpdatedAt = DateTime.UtcNow;

            _transactionRepository.Update(transaction);
        }

        public void Delete(int id)
        {
            // Business logic: prevent deletion of completed transactions
            var transaction = _transactionRepository.GetAll().FirstOrDefault(t => t.TransactionId == id);
            if (transaction != null && transaction.Status == "Completed")
                throw new ArgumentException("Cannot delete completed transactions");

            _transactionRepository.Delete(id);
        }

        public Transaction? GetById(int id)
        {
            return _transactionRepository.GetById(id);
        }

        public List<Transaction> GetByAccount(int accountId)
        {
            return _transactionRepository.GetByAccount(accountId);
        }

        public void Transfer(int fromAccountId, int toAccountId, decimal amount, string description, int processedByEmpId)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be greater than zero");

            // Get account details
            var fromAccount = _accountRepository.GetById(fromAccountId);
            var toAccount = _accountRepository.GetById(toAccountId);

            if (fromAccount == null || toAccount == null)
                throw new ArgumentException("Invalid account IDs");

            if (fromAccount.Balance < amount)
                throw new ArgumentException("Insufficient balance for transfer");

            // Create debit transaction
            var debitTransaction = new Transaction
            {
                CustomerId = fromAccount.CustomerId,
                AccountId = fromAccountId,
                TransactionType = "Debit",
                Amount = amount,
                Description = string.IsNullOrWhiteSpace(description) ? $"Transfer to Account {toAccountId}" : description,
                ProcessedByEmpId = processedByEmpId,
                SMEmpId = processedByEmpId, // Assuming the processor is SM for now
                ReferenceNumber = GenerateReferenceNumber(),
                TransactionDate = DateTime.UtcNow,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create credit transaction
            var creditTransaction = new Transaction
            {
                CustomerId = toAccount.CustomerId,
                AccountId = toAccountId,
                TransactionType = "Credit",
                Amount = amount,
                Description = string.IsNullOrWhiteSpace(description) ? $"Transfer from Account {fromAccountId}" : description,
                ProcessedByEmpId = processedByEmpId,
                SMEmpId = processedByEmpId,
                ReferenceNumber = debitTransaction.ReferenceNumber,
                TransactionDate = DateTime.UtcNow,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Update balances
            fromAccount.Balance -= amount;
            toAccount.Balance += amount;

            _accountRepository.UpdateBalance(fromAccountId, fromAccount.Balance);
            _accountRepository.UpdateBalance(toAccountId, toAccount.Balance);

            // Save transactions
            _transactionRepository.Create(debitTransaction);
            _transactionRepository.Create(creditTransaction);
        }

        public void ProcessTransaction(int transactionId, int processedByEmpId)
        {
            var transaction = _transactionRepository.GetById(transactionId);
            if (transaction == null)
                throw new ArgumentException("Transaction not found");

            if (transaction.Status == "Completed")
                throw new ArgumentException("Transaction is already processed");

            transaction.Status = "Completed";
            transaction.ProcessedByEmpId = processedByEmpId;
            transaction.UpdatedAt = DateTime.UtcNow;

            _transactionRepository.Update(transaction);
        }

        public List<string> GetTransactionTypes()
        {
            return new List<string> { "Credit", "Debit", "Transfer", "Payment", "Fee" };
        }

        public object GetTransactionStats()
        {
            var allTransactions = _transactionRepository.GetAll();
            var currentMonth = DateTime.UtcNow.Month;
            var currentYear = DateTime.UtcNow.Year;

            var monthlyTransactions = allTransactions.Where(t =>
                t.CreatedAt.Month == currentMonth && t.CreatedAt.Year == currentYear).ToList();

            return new
            {
                TotalTransactions = allTransactions.Count,
                MonthlyTransactions = monthlyTransactions.Count,
                TotalAmount = allTransactions.Sum(t => t.Amount),
                MonthlyAmount = monthlyTransactions.Sum(t => t.Amount),
                CreditTransactions = allTransactions.Count(t => t.TransactionType == "Credit"),
                DebitTransactions = allTransactions.Count(t => t.TransactionType == "Debit"),
                TransferTransactions = allTransactions.Count(t => t.TransactionType == "Transfer")
            };
        }

        public object GetMonthlySummary(int year, int month)
        {
            var transactions = _transactionRepository.GetAll().Where(t =>
                t.CreatedAt.Year == year && t.CreatedAt.Month == month).ToList();

            var dailySummary = transactions.GroupBy(t => t.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count(),
                    TotalAmount = g.Sum(t => t.Amount),
                    Credits = g.Count(t => t.TransactionType == "Credit"),
                    Debits = g.Count(t => t.TransactionType == "Debit")
                }).ToList();

            return new
            {
                Year = year,
                Month = month,
                TotalTransactions = transactions.Count,
                TotalAmount = transactions.Sum(t => t.Amount),
                DailySummary = dailySummary
            };
        }

        private string GenerateReferenceNumber()
        {
            return $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        }
    }
}


