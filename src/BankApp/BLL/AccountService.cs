using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class AccountService
    {
        private readonly AccountRepository _accountRepo;
        private readonly TransactionRepository _transactionRepo;

        public AccountService(DatabaseHelper db)
        {
            _accountRepo = new AccountRepository(db);
            _transactionRepo = new TransactionRepository(db);
        }

        public List<Account> GetAll()
        {
            return _accountRepo.GetAll();
        }

        public Account? GetById(int id)
        {
            return _accountRepo.GetById(id);
        }

        public void Create(Account account)
        {
            // implement account creation rules
            _accountRepo.Create(account);
        }

        public void Update(Account account)
        {
            _accountRepo.Update(account);
        }

        public void Deposit(int accountId, decimal amount)
        {
            var account = _accountRepo.GetById(accountId);
            if (account != null)
            {
                account.Balance += amount;
                _accountRepo.Update(account);
                var transaction = new Transaction
                {
                    AccountId = accountId,
                    Amount = amount,
                    TransactionType = "Deposit",
                    Description = "Deposit"
                };
                _transactionRepo.Create(transaction);
            }
        }

        public void Withdraw(int accountId, decimal amount)
        {
            var account = _accountRepo.GetById(accountId);
            if (account != null && account.Balance >= amount)
            {
                account.Balance -= amount;
                _accountRepo.Update(account);
                var transaction = new Transaction
                {
                    AccountId = accountId,
                    Amount = amount,
                    TransactionType = "Withdraw",
                    Description = "Withdraw"
                };
                _transactionRepo.Create(transaction);
            }
        }

        public void ActivateAccount(int accountId)
        {
            var account = _accountRepo.GetById(accountId);
            if (account != null)
            {
                // Assuming there's a status field, but model doesn't have it.
                // For now, do nothing or add status to model.
            }
        }

        public void DeactivateAccount(int accountId)
        {
            var account = _accountRepo.GetById(accountId);
            if (account != null)
            {
                // Similar
            }
        }

        public void Delete(int accountId)
        {
            _accountRepo.Delete(accountId);
        }

        public List<Account> GetByCustomer(int customerId)
        {
            return _accountRepo.GetByCustomer(customerId);
        }

        public List<string> GetAccountTypes()
        {
            return new List<string> { "Savings", "Current", "Fixed Deposit" };
        }

        public object GetAccountStats()
        {
            var accounts = _accountRepo.GetAll();
            return new
            {
                TotalAccounts = accounts.Count,
                TotalBalance = accounts.Sum(a => a.Balance)
            };
        }

        public List<Transaction> GetTransactionHistory(int accountId)
        {
            return _transactionRepo.GetByAccount(accountId);
        }

        public List<Transaction> GetTransactionHistory(int accountId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var transactions = _transactionRepo.GetByAccount(accountId);
            if (startDate.HasValue)
                transactions = transactions.Where(t => t.TransactionDate >= startDate.Value).ToList();
            if (endDate.HasValue)
                transactions = transactions.Where(t => t.TransactionDate <= endDate.Value).ToList();
            return transactions;
        }

        public decimal GetBalance(int accountId)
        {
            var account = _accountRepo.GetById(accountId);
            return account?.Balance ?? 0;
        }
    }
}
