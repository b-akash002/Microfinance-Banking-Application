using Microsoft.AspNetCore.Mvc;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(ILogger<EmployeeController> logger)
        {
            _logger = logger;
        }

        // GET: Employee/Index - Main single-page view
        public IActionResult Index()
        {
            return View();
        }

        // GET: Employee/GetAll - API endpoint for fetching all employees
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                // Simulated data - in production, fetch from database
                var employees = new List<Employee>
                {
                    new Employee 
                    { 
                        EmployeeId = 1,
                        EmployeeCode = "EMP001",
                        Name = "Suresh Sharma",
                        Phone = "9876543210",
                        Email = "suresh@bankapp.com",
                        Department = "Loan Department",
                        Designation = "Loan Officer",
                        Status = "Active"
                    },
                    new Employee 
                    { 
                        EmployeeId = 2,
                        EmployeeCode = "EMP002",
                        Name = "Anjali Verma",
                        Phone = "9123456780",
                        Email = "anjali@bankapp.com",
                        Department = "Customer Service",
                        Designation = "Relationship Manager",
                        Status = "Active"
                    }
                };
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching employees: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // POST: Employee/Save - Create or Update employee
        [HttpPost]
        public IActionResult Save([FromBody] Employee model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.EmployeeCode))
                {
                    return Json(new { success = false, message = "Name and Employee Code are required" });
                }

                // Simulated save logic
                if (model.EmployeeId == 0)
                {
                    model.EmployeeId = new Random().Next(1, 10000);
                    model.CreatedAt = DateTime.UtcNow;
                }
                model.UpdatedAt = DateTime.UtcNow;

                return Json(new { success = true, message = "Employee saved successfully", data = model });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving employee: {ex.Message}");
                return Json(new { success = false, message = "Error saving employee" });
            }
        }

        // POST: Employee/Delete - Delete employee
        [HttpPost]
        public IActionResult Delete([FromBody] int employeeId)
        {
            try
            {
                // Simulated delete logic
                return Json(new { success = true, message = "Employee deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting employee: {ex.Message}");
                return Json(new { success = false, message = "Error deleting employee" });
            }
        }
    }
}
