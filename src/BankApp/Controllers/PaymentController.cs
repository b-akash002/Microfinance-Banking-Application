using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ILogger<PaymentController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public PaymentController(ILogger<PaymentController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Payment/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Payment/GetAll - API endpoint for fetching all payments
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var payments = paymentService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    payments = payments.Where(p => p.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    payments = payments.Where(p => p.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    payments = payments.Where(p => p.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = payments });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching payments: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Payment/GetById - API endpoint for fetching a specific payment
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var payment = paymentService.GetById(id);

                if (payment == null)
                {
                    return Json(new { success = false, message = "Payment not found" });
                }

                return Json(new { success = true, data = payment });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching payment: {ex.Message}");
                return Json(new { success = false, message = "Error fetching payment" });
            }
        }

        // POST: Payment/Save - Create or Update payment
        [HttpPost]
        public IActionResult Save([FromBody] Payment model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.PaymentId == 0)
                {
                    // Creating new payment
                    model.SMEmpId = currentEmployee.EmployeeId;
                    paymentService.Create(model);
                }
                else
                {
                    // Updating existing payment
                    var existingPayment = paymentService.GetById(model.PaymentId);
                    if (existingPayment == null)
                    {
                        return Json(new { success = false, message = "Payment not found" });
                    }

                    // Check permissions
                    if (existingPayment.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this payment" });
                    }

                    paymentService.Update(model);
                }

                return Json(new { success = true, message = "Payment saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving payment: {ex.Message}");
                return Json(new { success = false, message = "Error saving payment" });
            }
        }

        // POST: Payment/Process - Process payment (SM/BM/BCM operation)
        [HttpPost]
        public IActionResult Process([FromBody] ProcessPaymentRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                paymentService.ProcessPayment(request.PaymentId, currentEmployee.EmployeeId);

                return Json(new { success = true, message = "Payment processed successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing payment: {ex.Message}");
                return Json(new { success = false, message = "Error processing payment" });
            }
        }

        // POST: Payment/Delete - Delete payment
        [HttpPost]
        public IActionResult Delete([FromBody] int paymentId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var payment = paymentService.GetById(paymentId);
                if (payment == null)
                {
                    return Json(new { success = false, message = "Payment not found" });
                }

                // Check permissions
                if (payment.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this payment" });
                }

                paymentService.Delete(paymentId);

                return Json(new { success = true, message = "Payment deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting payment: {ex.Message}");
                return Json(new { success = false, message = "Error deleting payment" });
            }
        }

        // GET: Payment/GetByCustomer - Get payments for a specific customer
        [HttpGet]
        public IActionResult GetByCustomer(int customerId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var payments = paymentService.GetByCustomer(customerId);

                return Json(new { success = true, data = payments });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customer payments: {ex.Message}");
                return Json(new { success = false, message = "Error fetching payments" });
            }
        }

        // GET: Payment/GetByLoan - Get payments for a specific loan
        [HttpGet]
        public IActionResult GetByLoan(int loanId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var payments = paymentService.GetByLoan(loanId);

                return Json(new { success = true, data = payments });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching loan payments: {ex.Message}");
                return Json(new { success = false, message = "Error fetching payments" });
            }
        }

        // GET: Payment/GetPaymentTypes - Get available payment types
        [HttpGet]
        public IActionResult GetPaymentTypes()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var paymentTypes = paymentService.GetPaymentTypes();

                return Json(new { success = true, data = paymentTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching payment types: {ex.Message}");
                return Json(new { success = false, message = "Error fetching payment types" });
            }
        }

        // GET: Payment/GetStats - Get payment statistics
        [HttpGet]
        public IActionResult GetStats()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var stats = paymentService.GetPaymentStats();

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching payment stats: {ex.Message}");
                return Json(new { success = false, message = "Error fetching statistics" });
            }
        }

        // GET: Payment/GetMonthlyCollections - Get monthly payment collections
        [HttpGet]
        public IActionResult GetMonthlyCollections(int year, int month)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var paymentService = new PaymentService(_db);
                var collections = paymentService.GetMonthlyCollections(year, month);

                return Json(new { success = true, data = collections });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching monthly collections: {ex.Message}");
                return Json(new { success = false, message = "Error fetching collections" });
            }
        }
    }

    public class ProcessPaymentRequest
    {
        public int PaymentId { get; set; }
    }
}
