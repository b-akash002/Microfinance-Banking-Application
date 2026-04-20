namespace BankApp.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string? Role { get; set; }
        public bool IsActive { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty; // Sales, Branch Management, Credit
        public string Designation { get; set; } = string.Empty; // SM, BM, BCM
        public string Status { get; set; } = "Active"; // Active, Inactive
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Helper properties
        public bool IsSM => Designation == "SM";
        public bool IsBM => Designation == "BM";
        public bool IsBCM => Designation == "BCM";
        public bool IsAdmin => Designation == "Admin";
    }
}

