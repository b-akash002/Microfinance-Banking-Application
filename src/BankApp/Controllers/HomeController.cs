using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BankApp.Models;
using BankApp.BLL;
using BankApp.BankDAL;

namespace BankApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public HomeController(ILogger<HomeController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        public IActionResult Index()
        {
            // Check if user is logged in
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            var dashboardModel = new DashboardViewModel();

            try
            {
                // Get current employee
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                dashboardModel.CurrentEmployee = currentEmployee;

                // Initialize services
                var targetService = new TargetService(_db);
                var customerService = new CustomerService(_db);
                var loanService = new LoanService(_db);
                var paymentService = new PaymentService(_db);
                var arrearService = new ArrearService(_db);
                var groupService = new GroupService(_db);

                // Get statistics based on employee role
                if (currentEmployee.IsSM)
                {
                    // SM sees their own targets, customers, groups
                    dashboardModel.TargetsCount = targetService.GetBySM(currentEmployee.EmployeeId).Count;
                dashboardModel.CustomersCount = customerService.GetAll().Count(c => c.SMEmpId == currentEmployee.EmployeeId);
                dashboardModel.GroupsCount = groupService.GetBySM(currentEmployee.EmployeeId).Count;
                dashboardModel.LoansCount = loanService.GetAll().Count(l => l.SMEmpId == currentEmployee.EmployeeId);
            }
            else if (currentEmployee.IsBM)
            {
                // BM sees all data they oversee
                dashboardModel.TargetsCount = targetService.GetAll().Count(t => t.BMEmpId == currentEmployee.EmployeeId);
                dashboardModel.CustomersCount = customerService.GetAll().Count(c => c.BMEmpId == currentEmployee.EmployeeId);
                dashboardModel.GroupsCount = groupService.GetAll().Count(g => g.BMEmpId == currentEmployee.EmployeeId);
                dashboardModel.LoansCount = loanService.GetAll().Count(l => l.BMEmpId == currentEmployee.EmployeeId);
            }
            else if (currentEmployee.IsBCM)
            {
                // BCM sees all data they oversee
                dashboardModel.TargetsCount = targetService.GetAll().Count(t => t.BCMEmpId == currentEmployee.EmployeeId);
                dashboardModel.CustomersCount = customerService.GetAll().Count(c => c.BCMEmpId == currentEmployee.EmployeeId);
                dashboardModel.GroupsCount = groupService.GetAll().Count(g => g.BCMEmpId == currentEmployee.EmployeeId);
                dashboardModel.LoansCount = loanService.GetAll().Count(l => l.BCMEmpId == currentEmployee.EmployeeId);
            }
            else
            {
                // Admin sees all data
                dashboardModel.TargetsCount = targetService.GetAll().Count;
                dashboardModel.CustomersCount = customerService.GetAll().Count;
                dashboardModel.GroupsCount = groupService.GetAll().Count;
                dashboardModel.LoansCount = loanService.GetAll().Count;
            }

            // Common statistics
            var allLoans = loanService.GetAll();
            dashboardModel.TotalLoanAmount = allLoans.Sum(l => l.TotalAmount);
            dashboardModel.ActiveLoansCount = allLoans.Count(l => l.Status == "Active" || l.Status == "Disbursed");

            var allPayments = paymentService.GetAll();
            dashboardModel.TotalPaymentsReceived = allPayments.Where(p => p.Status == "Paid").Sum(p => p.Amount);

            var activeArrears = arrearService.GetActiveArrears();
            dashboardModel.TotalArrearsAmount = activeArrears.Sum(a => a.ArrearAmount);
            dashboardModel.ArrearsCount = activeArrears.Count;

            // Recent activities (last 30 days)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            dashboardModel.RecentPayments = allPayments
                .Where(p => p.PaymentDate >= thirtyDaysAgo && p.Status == "Paid")
                .OrderByDescending(p => p.PaymentDate)
                .Take(5)
                .ToList();

            dashboardModel.RecentArrears = activeArrears
                .Where(a => a.CreatedAt >= thirtyDaysAgo)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToList();

            // Monthly payment collection for current year
            var currentYear = DateTime.UtcNow.Year;
            dashboardModel.MonthlyCollections = new Dictionary<string, decimal>();
            for (int month = 1; month <= 12; month++)
            {
                var monthName = new DateTime(currentYear, month, 1).ToString("MMM");
                var collection = paymentService.GetMonthlyPaymentCollection(currentYear, month);
                dashboardModel.MonthlyCollections[monthName] = collection;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard data");
            ViewBag.Error = "Error loading dashboard data: " + ex.Message;
        }

        return View(dashboardModel);
    }

    public IActionResult Privacy()
    {
        if (!AuthController.IsUserLoggedIn(HttpContext))
        {
            return RedirectToAction("Login", "Auth");
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class DashboardViewModel
{
    public Employee? CurrentEmployee { get; set; }
    public int TargetsCount { get; set; }
    public int CustomersCount { get; set; }
    public int GroupsCount { get; set; }
    public int LoansCount { get; set; }
    public int ActiveLoansCount { get; set; }
    public decimal TotalLoanAmount { get; set; }
    public decimal TotalPaymentsReceived { get; set; }
    public decimal TotalArrearsAmount { get; set; }
    public int ArrearsCount { get; set; }
    public List<Payment> RecentPayments { get; set; } = new List<Payment>();
    public List<Arrear> RecentArrears { get; set; } = new List<Arrear>();
    public Dictionary<string, decimal> MonthlyCollections { get; set; } = new Dictionary<string, decimal>();
}
}

