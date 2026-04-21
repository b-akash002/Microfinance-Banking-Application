using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ILogger<CustomerController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public CustomerController(ILogger<CustomerController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Customer/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Customer/GetAll - API endpoint for fetching all customers
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var customers = customerService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    customers = customers.Where(c => c.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    customers = customers.Where(c => c.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    customers = customers.Where(c => c.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = customers });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customers: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Customer/GetById - API endpoint for fetching a specific customer
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var customer = customerService.GetById(id);

                if (customer == null)
                {
                    return Json(new { success = false, message = "Customer not found" });
                }

                return Json(new { success = true, data = customer });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching customer: {ex.Message}");
                return Json(new { success = false, message = "Error fetching customer" });
            }
        }

        // POST: Customer/Save - Create or Update customer
        [HttpPost]
        public IActionResult Save([FromBody] Customer model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.CustomerId == 0)
                {
                    // Creating new customer
                    model.SMEmpId = currentEmployee.EmployeeId; // Assign current employee as SM
                    customerService.Create(model);
                }
                else
                {
                    // Updating existing customer
                    var existingCustomer = customerService.GetById(model.CustomerId);
                    if (existingCustomer == null)
                    {
                        return Json(new { success = false, message = "Customer not found" });
                    }

                    // Check permissions based on role
                    if (currentEmployee.IsSM && existingCustomer.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this customer" });
                    }

                    customerService.Update(model);
                }

                return Json(new { success = true, message = "Customer saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving customer: {ex.Message}");
                return Json(new { success = false, message = "Error saving customer" });
            }
        }

        // POST: Customer/Approve - Approve customer (BM/BCM operation)
        [HttpPost]
        public IActionResult Approve([FromBody] ApproveCustomerRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can approve customers
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to approve customers" });
                }

                customerService.ApproveCustomer(request.CustomerId, currentEmployee.EmployeeId, request.BCMEmpId);

                return Json(new { success = true, message = "Customer approved successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error approving customer: {ex.Message}");
                return Json(new { success = false, message = "Error approving customer" });
            }
        }

        // POST: Customer/Delete - Delete customer
        [HttpPost]
        public IActionResult Delete([FromBody] int customerId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var customer = customerService.GetById(customerId);
                if (customer == null)
                {
                    return Json(new { success = false, message = "Customer not found" });
                }

                // Check permissions
                if (currentEmployee.IsSM && customer.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this customer" });
                }

                customerService.Delete(customerId);

                return Json(new { success = true, message = "Customer deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting customer: {ex.Message}");
                return Json(new { success = false, message = "Error deleting customer" });
            }
        }

        // PUT: Customer/Update - Update customer (for Kendo Grid)
        [HttpPut]
        public IActionResult Update([FromBody] Customer model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var existingCustomer = customerService.GetById(model.CustomerId);
                if (existingCustomer == null)
                {
                    return Json(new { success = false, message = "Customer not found" });
                }

                // Check permissions based on role
                if (currentEmployee.IsSM && existingCustomer.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to modify this customer" });
                }

                customerService.Update(model);

                return Json(new { success = true, message = "Customer updated successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating customer: {ex.Message}");
                return Json(new { success = false, message = "Error updating customer" });
            }
        }

        // POST: Customer/Create - Create new customer (for Kendo Grid)
        [HttpPost]
        public IActionResult Create([FromBody] Customer model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var customerService = new CustomerService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Set the SM employee ID
                model.SMEmpId = currentEmployee.EmployeeId;
                customerService.Create(model);

                return Json(new { success = true, message = "Customer created successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating customer: {ex.Message}");
                return Json(new { success = false, message = "Error creating customer" });
            }
        }

        // GET: Customer/GetGroups - Get available groups for customer assignment
        [HttpGet]
        public IActionResult GetGroups()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var groups = groupService.GetAll().Where(g => g.Status == "Active" || g.Status == "Approved");

                return Json(new { success = true, data = groups });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching groups: {ex.Message}");
                return Json(new { success = false, message = "Error fetching groups" });
            }
        }
    }

    public class ApproveCustomerRequest
    {
        public int CustomerId { get; set; }
        public int? BCMEmpId { get; set; }
    }
}

