using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ILogger<TransactionController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public TransactionController(ILogger<TransactionController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Transaction/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Transaction/GetAll - API endpoint for fetching all transactions
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var transactions = transactionService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    transactions = transactions.Where(t => t.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    transactions = transactions.Where(t => t.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    transactions = transactions.Where(t => t.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = transactions });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching transactions: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Transaction/GetById - API endpoint for fetching a specific transaction
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var transaction = transactionService.GetById(id);

                if (transaction == null)
                {
                    return Json(new { success = false, message = "Transaction not found" });
                }

                return Json(new { success = true, data = transaction });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching transaction: {ex.Message}");
                return Json(new { success = false, message = "Error fetching transaction" });
            }
        }

        // POST: Transaction/Save - Create or Update transaction
        [HttpPost]
        public IActionResult Save([FromBody] Transaction model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.TransactionId == 0)
                {
                    // Creating new transaction
                    model.SMEmpId = currentEmployee.EmployeeId;
                    transactionService.Create(model);
                }
                else
                {
                    // Updating existing transaction
                    var existingTransaction = transactionService.GetById(model.TransactionId);
                    if (existingTransaction == null)
                    {
                        return Json(new { success = false, message = "Transaction not found" });
                    }

                    // Check permissions
                    if (existingTransaction.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this transaction" });
                    }

                    transactionService.Update(model);
                }

                return Json(new { success = true, message = "Transaction saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving transaction: {ex.Message}");
                return Json(new { success = false, message = "Error saving transaction" });
            }
        }

        // POST: Transaction/Process - Process transaction
        [HttpPost]
        public IActionResult Process([FromBody] int transactionId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                transactionService.ProcessTransaction(transactionId, currentEmployee.EmployeeId);

                return Json(new { success = true, message = "Transaction processed successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing transaction: {ex.Message}");
                return Json(new { success = false, message = "Error processing transaction" });
            }
        }

        // POST: Transaction/Delete - Delete transaction
        [HttpPost]
        public IActionResult Delete([FromBody] int transactionId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var transaction = transactionService.GetById(transactionId);
                if (transaction == null)
                {
                    return Json(new { success = false, message = "Transaction not found" });
                }

                // Check permissions
                if (transaction.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this transaction" });
                }

                transactionService.Delete(transactionId);

                return Json(new { success = true, message = "Transaction deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting transaction: {ex.Message}");
                return Json(new { success = false, message = "Error deleting transaction" });
            }
        }

        // GET: Transaction/GetByAccount - Get transactions for a specific account
        [HttpGet]
        public IActionResult GetByAccount(int accountId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var transactions = transactionService.GetByAccount(accountId);

                return Json(new { success = true, data = transactions });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching account transactions: {ex.Message}");
                return Json(new { success = false, message = "Error fetching transactions" });
            }
        }

        // GET: Transaction/GetByCustomer - Get transactions for a specific customer
        [HttpGet]
        public IActionResult GetByCustomer(int customerId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var transactions = transactionService.GetByCustomer(customerId);

                return Json(new { success = true, data = transactions });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customer transactions: {ex.Message}");
                return Json(new { success = false, message = "Error fetching transactions" });
            }
        }

        // GET: Transaction/GetTransactionTypes - Get available transaction types
        [HttpGet]
        public IActionResult GetTransactionTypes()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var transactionTypes = transactionService.GetTransactionTypes();

                return Json(new { success = true, data = transactionTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching transaction types: {ex.Message}");
                return Json(new { success = false, message = "Error fetching transaction types" });
            }
        }

        // GET: Transaction/GetStats - Get transaction statistics
        [HttpGet]
        public IActionResult GetStats()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var stats = transactionService.GetTransactionStats();

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching transaction stats: {ex.Message}");
                return Json(new { success = false, message = "Error fetching statistics" });
            }
        }

        // GET: Transaction/GetMonthlySummary - Get monthly transaction summary
        [HttpGet]
        public IActionResult GetMonthlySummary(int year, int month)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var summary = transactionService.GetMonthlySummary(year, month);

                return Json(new { success = true, data = summary });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching monthly summary: {ex.Message}");
                return Json(new { success = false, message = "Error fetching summary" });
            }
        }

        // POST: Transaction/Transfer - Transfer money between accounts
        [HttpPost]
        public IActionResult Transfer([FromBody] TransferRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var transactionService = new TransactionService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                transactionService.Transfer(request.FromAccountId, request.ToAccountId, request.Amount, request.Description, currentEmployee.EmployeeId);

                return Json(new { success = true, message = "Transfer completed successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing transfer: {ex.Message}");
                return Json(new { success = false, message = "Error processing transfer" });
            }
        }
    }

    public class TransferRequest
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = "";
    }
}

