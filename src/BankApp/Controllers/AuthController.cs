using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BankApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;
        private readonly DatabaseHelper _db;

        public AuthController(DatabaseHelper db)
        {
            _db = db;
            _authService = new AuthService(db);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            try
            {
                var employee = _authService.ValidateUser(username, password);
                if (employee != null)
                {
                    // Store user session
                    HttpContext.Session.SetString("EmployeeId", employee.EmployeeId.ToString());
                    HttpContext.Session.SetString("EmployeeName", employee.Name);
                    HttpContext.Session.SetString("EmployeeRole", employee.Designation);
                    HttpContext.Session.SetString("Username", employee.Username);

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Invalid username or password";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Login failed: " + ex.Message;
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Employee employee, string password, string confirmPassword)
        {
            try
            {
                if (password != confirmPassword)
                {
                    ViewBag.Error = "Passwords do not match";
                    return View(employee);
                }

                _authService.RegisterEmployee(employee, password);
                ViewBag.Success = "Employee registered successfully";
                return RedirectToAction("Login");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View(employee);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Registration failed: " + ex.Message;
                return View(employee);
            }
        }

        public IActionResult ChangePassword()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login");

            try
            {
                if (newPassword != confirmPassword)
                {
                    ViewBag.Error = "New passwords do not match";
                    return View();
                }

                var employeeId = int.Parse(HttpContext.Session.GetString("EmployeeId"));
                _authService.ChangePassword(employeeId, currentPassword, newPassword);

                ViewBag.Success = "Password changed successfully";
                return View();
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Password change failed: " + ex.Message;
                return View();
            }
        }

        public IActionResult Profile()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login");

            var employeeId = int.Parse(HttpContext.Session.GetString("EmployeeId"));
            var employee = _authService.GetAllUsers().FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee == null)
                return RedirectToAction("Login");

            return View(employee);
        }

        [HttpPost]
        public IActionResult UpdateProfile(Employee employee)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login");

            try
            {
                var currentEmployeeId = int.Parse(HttpContext.Session.GetString("EmployeeId"));
                employee.EmployeeId = currentEmployeeId;

                _authService.UpdateEmployee(employee);

                // Update session
                HttpContext.Session.SetString("EmployeeName", employee.Name);
                HttpContext.Session.SetString("Username", employee.Username);

                ViewBag.Success = "Profile updated successfully";
                return View("Profile", employee);
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Profile", employee);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Profile update failed: " + ex.Message;
                return View("Profile", employee);
            }
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("EmployeeId"));
        }

        public static bool IsUserLoggedIn(HttpContext context)
        {
            return !string.IsNullOrEmpty(context.Session.GetString("EmployeeId"));
        }

        public static Employee? GetCurrentEmployee(HttpContext context, AuthService authService)
        {
            var employeeIdStr = context.Session.GetString("EmployeeId");
            if (string.IsNullOrEmpty(employeeIdStr))
                return null;

            if (int.TryParse(employeeIdStr, out var employeeId))
            {
                return authService.GetAllUsers().FirstOrDefault(e => e.EmployeeId == employeeId);
            }

            return null;
        }
    }
}

