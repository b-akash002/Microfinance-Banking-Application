using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILogger<LoanController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public LoanController(ILogger<LoanController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Loan/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Loan/GetAll - API endpoint for fetching all loans
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var loans = loanService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    loans = loans.Where(l => l.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    loans = loans.Where(l => l.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    loans = loans.Where(l => l.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching loans: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Loan/GetById - API endpoint for fetching a specific loan
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var loan = loanService.GetById(id);

                if (loan == null)
                {
                    return Json(new { success = false, message = "Loan not found" });
                }

                return Json(new { success = true, data = loan });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching loan: {ex.Message}");
                return Json(new { success = false, message = "Error fetching loan" });
            }
        }

        // POST: Loan/Save - Create or Update loan
        [HttpPost]
        public IActionResult Save([FromBody] Loan model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.LoanId == 0)
                {
                    // Creating new loan
                    model.SMEmpId = currentEmployee.EmployeeId;
                    loanService.Create(model);
                }
                else
                {
                    // Updating existing loan
                    var existingLoan = loanService.GetById(model.LoanId);
                    if (existingLoan == null)
                    {
                        return Json(new { success = false, message = "Loan not found" });
                    }

                    // Check permissions
                    if (existingLoan.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this loan" });
                    }

                    loanService.Update(model);
                }

                return Json(new { success = true, message = "Loan saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving loan: {ex.Message}");
                return Json(new { success = false, message = "Error saving loan" });
            }
        }

        // POST: Loan/Approve - Approve loan (BM/BCM operation)
        [HttpPost]
        public IActionResult Approve([FromBody] ApproveLoanRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can approve loans
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to approve loans" });
                }

                loanService.ApproveLoan(request.LoanId, currentEmployee.EmployeeId, request.BCMEmpId);

                return Json(new { success = true, message = "Loan approved successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error approving loan: {ex.Message}");
                return Json(new { success = false, message = "Error approving loan" });
            }
        }

        // POST: Loan/Disburse - Disburse loan (BCM operation)
        [HttpPost]
        public IActionResult Disburse([FromBody] DisburseLoanRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BCM can disburse loans
                if (!currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Only BCM can disburse loans" });
                }

                loanService.DisburseLoan(request.LoanId, currentEmployee.EmployeeId, request.DisbursementAmount);

                return Json(new { success = true, message = "Loan disbursed successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error disbursing loan: {ex.Message}");
                return Json(new { success = false, message = "Error disbursing loan" });
            }
        }

        // POST: Loan/Reject - Reject loan
        [HttpPost]
        public IActionResult Reject([FromBody] RejectLoanRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can reject loans
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to reject loans" });
                }

                loanService.RejectLoan(request.LoanId, request.Reason);

                return Json(new { success = true, message = "Loan rejected successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error rejecting loan: {ex.Message}");
                return Json(new { success = false, message = "Error rejecting loan" });
            }
        }

        // POST: Loan/Delete - Delete loan
        [HttpPost]
        public IActionResult Delete([FromBody] int loanId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var loan = loanService.GetById(loanId);
                if (loan == null)
                {
                    return Json(new { success = false, message = "Loan not found" });
                }

                // Check permissions
                if (loan.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this loan" });
                }

                loanService.Delete(loanId);

                return Json(new { success = true, message = "Loan deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting loan: {ex.Message}");
                return Json(new { success = false, message = "Error deleting loan" });
            }
        }

        // GET: Loan/GetByCustomer - Get loans for a specific customer
        [HttpGet]
        public IActionResult GetByCustomer(int customerId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var loans = loanService.GetByCustomer(customerId);

                return Json(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customer loans: {ex.Message}");
                return Json(new { success = false, message = "Error fetching loans" });
            }
        }

        // GET: Loan/GetByGroup - Get loans for a specific group
        [HttpGet]
        public IActionResult GetByGroup(int groupId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var loans = loanService.GetByGroup(groupId);

                return Json(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching group loans: {ex.Message}");
                return Json(new { success = false, message = "Error fetching loans" });
            }
        }

        // GET: Loan/CalculateEMI - Calculate EMI for loan parameters
        [HttpGet]
        public IActionResult CalculateEMI(decimal principal, int tenureMonths, decimal interestRate)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var emi = loanService.CalculateEMI(principal, interestRate, tenureMonths);

                return Json(new { success = true, data = new { emi = emi, totalAmount = emi * tenureMonths } });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calculating EMI: {ex.Message}");
                return Json(new { success = false, message = "Error calculating EMI" });
            }
        }

        // GET: Loan/GetLoanTypes - Get available loan types
        [HttpGet]
        public IActionResult GetLoanTypes()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var loanTypes = loanService.GetLoanTypes();

                return Json(new { success = true, data = loanTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching loan types: {ex.Message}");
                return Json(new { success = false, message = "Error fetching loan types" });
            }
        }

        // GET: Loan/GetStats - Get loan statistics
        [HttpGet]
        public IActionResult GetStats()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var loanService = new LoanService(_db);
                var stats = loanService.GetLoanStats();

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching loan stats: {ex.Message}");
                return Json(new { success = false, message = "Error fetching statistics" });
            }
        }
    }

    public class ApproveLoanRequest
    {
        public int LoanId { get; set; }
        public int? BCMEmpId { get; set; }
    }

    public class DisburseLoanRequest
    {
        public int LoanId { get; set; }
        public decimal DisbursementAmount { get; set; }
    }

    public class RejectLoanRequest
    {
        public int LoanId { get; set; }
        public string Reason { get; set; } = "";
    }
}

