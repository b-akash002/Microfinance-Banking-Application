using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class ArrearController : Controller
    {
        private readonly ILogger<ArrearController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public ArrearController(ILogger<ArrearController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Arrear/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Arrear/GetAll - API endpoint for fetching all arrears
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var arrears = arrearService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    arrears = arrears.Where(a => a.ReportedByEmpId == currentEmployee.EmployeeId).ToList();
                }
                // BM and BCM can see all arrears

                return Json(new { success = true, data = arrears });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching arrears: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Arrear/GetById - API endpoint for fetching a specific arrear
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var arrear = arrearService.GetById(id);

                if (arrear == null)
                {
                    return Json(new { success = false, message = "Arrear not found" });
                }

                return Json(new { success = true, data = arrear });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching arrear: {ex.Message}");
                return Json(new { success = false, message = "Error fetching arrear" });
            }
        }

        // POST: Arrear/Save - Create or Update arrear
        [HttpPost]
        public IActionResult Save([FromBody] Arrear model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.ArrearId == 0)
                {
                    // Creating new arrear
                    model.ReportedByEmpId = currentEmployee.EmployeeId;
                    arrearService.CreateArrear(model);
                }
                else
                {
                    // Updating existing arrear
                    var existingArrear = arrearService.GetById(model.ArrearId);
                    if (existingArrear == null)
                    {
                        return Json(new { success = false, message = "Arrear not found" });
                    }

                    // Check permissions
                    if (existingArrear.ReportedByEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this arrear" });
                    }

                    arrearService.Update(model);
                }

                return Json(new { success = true, message = "Arrear saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving arrear: {ex.Message}");
                return Json(new { success = false, message = "Error saving arrear" });
            }
        }

        // POST: Arrear/Resolve - Resolve arrear (mark as resolved)
        [HttpPost]
        public IActionResult Resolve([FromBody] ResolveArrearRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                arrearService.ResolveArrear(request.ArrearId, currentEmployee.EmployeeId, request.ResolutionNotes);

                return Json(new { success = true, message = "Arrear resolved successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error resolving arrear: {ex.Message}");
                return Json(new { success = false, message = "Error resolving arrear" });
            }
        }

        // POST: Arrear/Escalate - Escalate arrear to higher authority
        [HttpPost]
        public IActionResult Escalate([FromBody] EscalateArrearRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                arrearService.EscalateArrear(request.ArrearId, currentEmployee.EmployeeId, request.EscalationReason);

                return Json(new { success = true, message = "Arrear escalated successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error escalating arrear: {ex.Message}");
                return Json(new { success = false, message = "Error escalating arrear" });
            }
        }

        // POST: Arrear/Delete - Delete arrear
        [HttpPost]
        public IActionResult Delete([FromBody] int arrearId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var arrear = arrearService.GetById(arrearId);
                if (arrear == null)
                {
                    return Json(new { success = false, message = "Arrear not found" });
                }

                // Check permissions
                if (arrear.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this arrear" });
                }

                arrearService.Delete(arrearId);

                return Json(new { success = true, message = "Arrear deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting arrear: {ex.Message}");
                return Json(new { success = false, message = "Error deleting arrear" });
            }
        }

        // GET: Arrear/GetByCustomer - Get arrears for a specific customer
        [HttpGet]
        public IActionResult GetByCustomer(int customerId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var arrears = arrearService.GetByCustomer(customerId);

                return Json(new { success = true, data = arrears });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customer arrears: {ex.Message}");
                return Json(new { success = false, message = "Error fetching arrears" });
            }
        }

        // GET: Arrear/GetByLoan - Get arrears for a specific loan
        [HttpGet]
        public IActionResult GetByLoan(int loanId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var arrears = arrearService.GetByLoan(loanId);

                return Json(new { success = true, data = arrears });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching loan arrears: {ex.Message}");
                return Json(new { success = false, message = "Error fetching arrears" });
            }
        }

        // GET: Arrear/GetArrearTypes - Get available arrear types
        [HttpGet]
        public IActionResult GetArrearTypes()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var arrearTypes = arrearService.GetArrearTypes();

                return Json(new { success = true, data = arrearTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching arrear types: {ex.Message}");
                return Json(new { success = false, message = "Error fetching arrear types" });
            }
        }

        // GET: Arrear/GetStats - Get arrear statistics
        [HttpGet]
        public IActionResult GetStats()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var stats = arrearService.GetArrearStats();

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching arrear stats: {ex.Message}");
                return Json(new { success = false, message = "Error fetching statistics" });
            }
        }

        // GET: Arrear/GetOverduePayments - Get overdue payments that need to be converted to arrears
        [HttpGet]
        public IActionResult GetOverduePayments()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var overduePayments = arrearService.GetOverduePayments();

                return Json(new { success = true, data = overduePayments });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching overdue payments: {ex.Message}");
                return Json(new { success = false, message = "Error fetching overdue payments" });
            }
        }

        // POST: Arrear/CreateFromOverdue - Create arrear from overdue payment
        [HttpPost]
        public IActionResult CreateFromOverdue([FromBody] CreateArrearFromOverdueRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var arrearService = new ArrearService(_db);
                var paymentService = new PaymentService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var payment = paymentService.GetById(request.PaymentId);
                if (payment == null)
                    throw new ArgumentException("Payment not found");

                arrearService.CreateArrearFromOverduePayment(payment, currentEmployee.EmployeeId, request.ArrearType);

                return Json(new { success = true, message = "Arrear created from overdue payment successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating arrear from overdue payment: {ex.Message}");
                return Json(new { success = false, message = "Error creating arrear" });
            }
        }
    }

    public class ResolveArrearRequest
    {
        public int ArrearId { get; set; }
        public string ResolutionNotes { get; set; } = "";
    }

    public class EscalateArrearRequest
    {
        public int ArrearId { get; set; }
        public string EscalationReason { get; set; } = "";
    }

    public class CreateArrearFromOverdueRequest
    {
        public int PaymentId { get; set; }
        public string ArrearType { get; set; } = "";
    }
}

