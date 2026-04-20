using Microsoft.AspNetCore.Mvc;
using BankApp.BLL;
using BankApp.BankDAL;
using BankApp.Models;
using System.Diagnostics;

namespace BankApp.Controllers
{
    public class GroupController : Controller
    {
        private readonly ILogger<GroupController> _logger;
        private readonly DatabaseHelper _db;
        private readonly AuthService _authService;

        public GroupController(ILogger<GroupController> logger, DatabaseHelper db)
        {
            _logger = logger;
            _db = db;
            _authService = new AuthService(db);
        }

        // GET: Group/Index - Main single-page view
        public IActionResult Index()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // GET: Group/GetAll - API endpoint for fetching all groups
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var groups = groupService.GetAll();

                // Filter based on employee role
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);
                if (currentEmployee.IsSM)
                {
                    groups = groups.Where(g => g.SMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBM)
                {
                    groups = groups.Where(g => g.BMEmpId == currentEmployee.EmployeeId).ToList();
                }
                else if (currentEmployee.IsBCM)
                {
                    groups = groups.Where(g => g.BCMEmpId == currentEmployee.EmployeeId).ToList();
                }

                return Json(new { success = true, data = groups });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching groups: {ex.Message}");
                return Json(new { success = false, message = "Error fetching data" });
            }
        }

        // GET: Group/GetById - API endpoint for fetching a specific group
        [HttpGet]
        public IActionResult GetById(int id)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var group = groupService.GetById(id);

                if (group == null)
                {
                    return Json(new { success = false, message = "Group not found" });
                }

                return Json(new { success = true, data = group });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching group: {ex.Message}");
                return Json(new { success = false, message = "Error fetching group" });
            }
        }

        // POST: Group/Save - Create or Update group
        [HttpPost]
        public IActionResult Save([FromBody] Group model)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                if (model.GroupId == 0)
                {
                    // Creating new group
                    model.SMEmpId = currentEmployee.EmployeeId;
                    groupService.Create(model);
                }
                else
                {
                    // Updating existing group
                    var existingGroup = groupService.GetById(model.GroupId);
                    if (existingGroup == null)
                    {
                        return Json(new { success = false, message = "Group not found" });
                    }

                    // Check permissions
                    if (existingGroup.SMEmpId != currentEmployee.EmployeeId)
                    {
                        return Json(new { success = false, message = "Unauthorized to modify this group" });
                    }

                    groupService.Update(model);
                }

                return Json(new { success = true, message = "Group saved successfully", data = model });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving group: {ex.Message}");
                return Json(new { success = false, message = "Error saving group" });
            }
        }

        // POST: Group/Approve - Approve group (BM/BCM operation)
        [HttpPost]
        public IActionResult Approve([FromBody] ApproveGroupRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                // Only BM and BCM can approve groups
                if (!currentEmployee.IsBM && !currentEmployee.IsBCM)
                {
                    return Json(new { success = false, message = "Unauthorized to approve groups" });
                }

                groupService.ApproveGroup(request.GroupId, currentEmployee.EmployeeId, request.BCMEmpId);

                return Json(new { success = true, message = "Group approved successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error approving group: {ex.Message}");
                return Json(new { success = false, message = "Error approving group" });
            }
        }

        // POST: Group/AddMember - Add customer to group
        [HttpPost]
        public IActionResult AddMember([FromBody] AddMemberRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var group = groupService.GetById(request.GroupId);
                if (group == null)
                {
                    return Json(new { success = false, message = "Group not found" });
                }

                // Check permissions
                if (group.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to modify this group" });
                }

                groupService.AddGroupMember(request.GroupId, request.CustomerId);

                return Json(new { success = true, message = "Member added successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding member: {ex.Message}");
                return Json(new { success = false, message = "Error adding member" });
            }
        }

        // POST: Group/RemoveMember - Remove customer from group
        [HttpPost]
        public IActionResult RemoveMember([FromBody] RemoveMemberRequest request)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var group = groupService.GetById(request.GroupId);
                if (group == null)
                {
                    return Json(new { success = false, message = "Group not found" });
                }

                // Check permissions
                if (group.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to modify this group" });
                }

                groupService.RemoveGroupMember(request.GroupId, request.CustomerId);

                return Json(new { success = true, message = "Member removed successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing member: {ex.Message}");
                return Json(new { success = false, message = "Error removing member" });
            }
        }

        // POST: Group/Delete - Delete group
        [HttpPost]
        public IActionResult Delete([FromBody] int groupId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var currentEmployee = AuthController.GetCurrentEmployee(HttpContext, _authService);

                var group = groupService.GetById(groupId);
                if (group == null)
                {
                    return Json(new { success = false, message = "Group not found" });
                }

                // Check permissions
                if (group.SMEmpId != currentEmployee.EmployeeId)
                {
                    return Json(new { success = false, message = "Unauthorized to delete this group" });
                }

                groupService.Delete(groupId);

                return Json(new { success = true, message = "Group deleted successfully" });
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting group: {ex.Message}");
                return Json(new { success = false, message = "Error deleting group" });
            }
        }

        // GET: Group/GetMembers - Get group members
        [HttpGet]
        public IActionResult GetMembers(int groupId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var members = groupService.GetGroupMembers(groupId);

                return Json(new { success = true, data = members });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching group members: {ex.Message}");
                return Json(new { success = false, message = "Error fetching members" });
            }
        }

        // GET: Group/GetAvailableCustomers - Get customers available for group membership
        [HttpGet]
        public IActionResult GetAvailableCustomers()
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var customers = groupService.GetAvailableCustomers();

                return Json(new { success = true, data = customers });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching available customers: {ex.Message}");
                return Json(new { success = false, message = "Error fetching customers" });
            }
        }

        // GET: Group/GetMeetingDetails - Get meeting details for a group
        [HttpGet]
        public IActionResult GetMeetingDetails(int groupId)
        {
            if (!AuthController.IsUserLoggedIn(HttpContext))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var groupService = new GroupService(_db);
                var group = groupService.GetById(groupId);

                if (group == null)
                {
                    return Json(new { success = false, message = "Group not found" });
                }

                // Get group members with their loan information
                var members = groupService.GetGroupMembersWithLoans(groupId);

                // Calculate total EMI for the group
                decimal totalEMI = 0;
                var memberDetails = new List<object>();

                foreach (var member in members)
                {
                    decimal monthlyEMI = 0;
                    if (member.CurrentLoan != null)
                    {
                        // Calculate EMI (simplified calculation)
                        monthlyEMI = member.CurrentLoan.MonthlyEMI;
                    }

                    memberDetails.Add(new
                    {
                        name = member.Name,
                        monthlyEMI = monthlyEMI,
                        loanAmount = member.CurrentLoan?.Principal ?? 0,
                        status = "Active"
                    });

                    totalEMI += monthlyEMI;
                }

                var meetingData = new
                {
                    groupId = group.GroupId,
                    groupName = group.GroupName,
                    members = memberDetails,
                    totalEMI = totalEMI,
                    meetingDate = DateTime.UtcNow.ToString("yyyy-MM-dd")
                };

                return Json(new { success = true, data = meetingData });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching meeting details: {ex.Message}");
                return Json(new { success = false, message = "Error fetching meeting details" });
            }
        }
    }

    public class ApproveGroupRequest
    {
        public int GroupId { get; set; }
        public int? BCMEmpId { get; set; }
    }

    public class AddMemberRequest
    {
        public int GroupId { get; set; }
        public int CustomerId { get; set; }
    }

    public class RemoveMemberRequest
    {
        public int GroupId { get; set; }
        public int CustomerId { get; set; }
    }
}
