using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public AccountController(ILogger<AccountController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Account/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Account/GetAll - API endpoint for fetching all accounts
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var accounts = accountService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    accounts = accounts.Where(a => a.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    accounts = accounts.Where(a => a.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    accounts = accounts.Where(a => a.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = accounts });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching accounts: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Account/GetById - API endpoint for fetching a specific account
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var account = accountService.GetById(id);

                if (account == null)
                {
                    return Json(new { success = false, message = "Account not found" });
                }

                return Json(new { success = true, data = account });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching account: {ex.Message}");
                return Json(new { success = false, message = "Error fetching account" });
            }
        }

        // POST: Account/Save - Create or Update account
        [HttpPost]
        public IActionResult Save([FromBody] Account model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.AccountId == 0)
                {
                    // Creating new account
                    model.SMEmpId = currentEmployee.EmployeeId;
                    accountService.Create(model);
                }
                else
                {
                    // Updating existing account
                    var existingAccount = accountService.GetById(model.AccountId);
                    if (existingAccount == null)
                    {
                        return Json(new { success = false, message = "Account not found" });
                    }

                    // Check permissions
                    if (existingAccount.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this account" });
                    }

                    accountService.Update(model);
                }

                return Json(new { success = true, message = "Account saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving account: {ex.Message}");
                return Json(new { success = false, message = "Error saving account" });
            }
        }

        // POST: Account/Activate - Activate account
        [HttpPost]
        public IActionResult Activate([FromBody] int accountId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                accountService.ActivateAccount(accountId);

                return Json(new { success = true, message = "Account activated successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error activating account: {ex.Message}");
                return Json(new { success = false, message = "Error activating account" });
            }
        }

        // POST: Account/Deactivate - Deactivate account
        [HttpPost]
        public IActionResult Deactivate([FromBody] DeactivateAccountRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                accountService.DeactivateAccount(request.AccountId);

                return Json(new { success = true, message = "Account deactivated successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deactivating account: {ex.Message}");
                return Json(new { success = false, message = "Error deactivating account" });
            }
        }

        // POST: Account/Delete - Delete account
        [HttpPost]
        public IActionResult Delete([FromBody] int accountId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var account = accountService.GetById(accountId);
                if (account == null)
                {
                    return Json(new { success = false, message = "Account not found" });
                }

                // Check permissions
                if (account.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this account" });
                }

                accountService.Delete(accountId);

                return Json(new { success = true, message = "Account deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting account: {ex.Message}");
                return Json(new { success = false, message = "Error deleting account" });
            }
        }

        // GET: Account/GetByCustomer - Get accounts for a specific customer
        [HttpGet]
        public IActionResult GetByCustomer(int customerId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var accounts = accountService.GetByCustomer(customerId);

                return Json(new { success = true, data = accounts });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customer accounts: {ex.Message}");
                return Json(new { success = false, message = "Error fetching accounts" });
            }
        }

        // GET: Account/GetAccountTypes - Get available account types
        [HttpGet]
        public IActionResult GetAccountTypes()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var accountTypes = accountService.GetAccountTypes();

                return Json(new { success = true, data = accountTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching account types: {ex.Message}");
                return Json(new { success = false, message = "Error fetching account types" });
            }
        }

        // GET: Account/GetStats - Get account statistics
        [HttpGet]
        public IActionResult GetStats()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var stats = accountService.GetAccountStats();

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching account stats: {ex.Message}");
                return Json(new { success = false, message = "Error fetching statistics" });
            }
        }

        // GET: Account/GetTransactionHistory - Get transaction history for an account
        [HttpGet]
        public IActionResult GetTransactionHistory(int accountId, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var transactions = accountService.GetTransactionHistory(accountId, startDate, endDate);

                return Json(new { success = true, data = transactions });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching transaction history: {ex.Message}");
                return Json(new { success = false, message = "Error fetching transaction history" });
            }
        }

        // GET: Account/GetBalance - Get current balance for an account
        [HttpGet]
        public IActionResult GetBalance(int accountId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var accountService = new AccountService(_db);
                var balance = accountService.GetBalance(accountId);

                return Json(new { success = true, data = new { balance = balance } });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching account balance: {ex.Message}");
                return Json(new { success = false, message = "Error fetching balance" });
            }
        }
    }

    public class DeactivateAccountRequest
    {
        public int AccountId { get; set; }
        public string Reason { get; set; } = "";
    }
}

