using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class TargetController : Controller
    {
        private readonly ILogger<TargetController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public TargetController(ILogger<TargetController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Target/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Target/GetAll - API endpoint for fetching all targets
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var targets = targetService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    targets = targets.Where(t => t.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    targets = targets.Where(t => t.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    targets = targets.Where(t => t.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = targets });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching targets: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Target/GetById - API endpoint for fetching a specific target
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var target = targetService.GetById(id);

                if (target == null)
                {
                    return Json(new { success = false, message = "Target not found" });
                }

                return Json(new { success = true, data = target });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching target: {ex.Message}");
                return Json(new { success = false, message = "Error fetching target" });
            }
        }

        // POST: Target/Save - Create or Update target
        [HttpPost]
        public IActionResult Save([FromBody] Target model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only SM can create targets
                if (!currentEmployee.IsSM)
                {
                    return Json(new { success = false, message = "Only Sales Managers can create targets" });
                }

                if (model.TargetId == 0)
                {
                    // Creating new target
                    model.SMEmpId = currentEmployee.EmployeeId;
                    targetService.Create(model);
                }
                else
                {
                    // Updating existing target
                    var existingTarget = targetService.GetById(model.TargetId);
                    if (existingTarget == null)
                    {
                        return Json(new { success = false, message = "Target not found" });
                    }

                    // Check permissions
                    if (existingTarget.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this target" });
                    }

                    targetService.Update(model);
                }

                return Json(new { success = true, message = "Target saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving target: {ex.Message}");
                return Json(new { success = false, message = "Error saving target" });
            }
        }

        // POST: Target/Approve - Approve target (BM/BCM operation)
        [HttpPost]
        public IActionResult Approve([FromBody] ApproveTargetRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can approve targets
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to approve targets" });
                }

                targetService.ApproveTarget(request.TargetId, currentEmployee.EmployeeId, request.BCMEmpId);

                return Json(new { success = true, message = "Target approved successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error approving target: {ex.Message}");
                return Json(new { success = false, message = "Error approving target" });
            }
        }

        // POST: Target/ConvertToCustomer - Convert approved target to customer
        [HttpPost]
        public IActionResult ConvertToCustomer([FromBody] ConvertTargetRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can convert targets
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to convert targets" });
                }

                targetService.ConvertToCustomer(request.TargetId, currentEmployee.EmployeeId, request.BCMEmpId);

                return Json(new { success = true, message = "Target converted to customer successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error converting target: {ex.Message}");
                return Json(new { success = false, message = "Error converting target" });
            }
        }

        // POST: Target/Reject - Reject target
        [HttpPost]
        public IActionResult Reject([FromBody] RejectTargetRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can reject targets
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to reject targets" });
                }

                targetService.RejectTarget(request.TargetId, request.Reason);

                return Json(new { success = true, message = "Target rejected successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error rejecting target: {ex.Message}");
                return Json(new { success = false, message = "Error rejecting target" });
            }
        }

        // POST: Target/Delete - Delete target
        [HttpPost]
        public IActionResult Delete([FromBody] int targetId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var target = targetService.GetById(targetId);
                if (target == null)
                {
                    return Json(new { success = false, message = "Target not found" });
                }

                // Check permissions
                if (target.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this target" });
                }

                targetService.Delete(targetId);

                return Json(new { success = true, message = "Target deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting target: {ex.Message}");
                return Json(new { success = false, message = "Error deleting target" });
            }
        }

        // PUT: Target/Update - Update target (for Kendo Grid)
        [HttpPut]
        public IActionResult Update([FromBody] Target model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var existingTarget = targetService.GetById(model.TargetId);
                if (existingTarget == null)
                {
                    return Json(new { success = false, message = "Target not found" });
                }

                // Check permissions
                if (existingTarget.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to modify this target" });
                }

                targetService.Update(model);

                return Json(new { success = true, message = "Target updated successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating target: {ex.Message}");
                return Json(new { success = false, message = "Error updating target" });
            }
        }

        // POST: Target/Create - Create new target (for Kendo Grid)
        [HttpPost]
        public IActionResult Create([FromBody] Target model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only SM can create targets
                if (!currentEmployee.IsSM)
                {
                    return Json(new { success = false, message = "Only Sales Managers can create targets" });
                }

                model.SMEmpId = currentEmployee.EmployeeId;
                targetService.Create(model);

                return Json(new { success = true, message = "Target created successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating target: {ex.Message}");
                return Json(new { success = false, message = "Error creating target" });
            }
        }

        // GET: Target/GetVillages - Get available villages
        [HttpGet]
        public IActionResult GetVillages()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var villages = targetService.GetVillages();

                return Json(new { success = true, data = villages });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching villages: {ex.Message}");
                return Json(new { success = false, message = "Error fetching villages" });
            }
        }

        // GET: Target/GetStats - Get target statistics
        [HttpGet]
        public IActionResult GetStats()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var targetService = new TargetService(_db);
                var stats = targetService.GetTargetStatsByStatus();

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching target stats: {ex.Message}");
                return Json(new { success = false, message = "Error fetching statistics" });
            }
        }
    }

    public class ApproveTargetRequest
    {
        public int TargetId { get; set; }
        public int? BCMEmpId { get; set; }
    }

    public class ConvertTargetRequest
    {
        public int TargetId { get; set; }
        public int? BCMEmpId { get; set; }
    }

    public class RejectTargetRequest
    {
        public int TargetId { get; set; }
        public string Reason { get; set; } = "";
    }
}

