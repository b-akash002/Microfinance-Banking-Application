namespace BankApp.Models
{
    public class Target
    {
        public int TargetId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SpouseName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string OccupationType { get; set; } = string.Empty;
        public decimal MonthlyIncome { get; set; }
        public string Status { get; set; } = "Active"; // Active, ConvertedToClient, Inactive
        public int? ConvertedCustomerId { get; set; } // Reference to Customer after loan approval
        public int SMEmpId { get; set; } // SM who identified this target
        public string Village { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Employee? SMEmployee { get; set; }

        public string? Remarks { get; set; }
        public int? BMEmpId { get; set; }
        public int? BCMEmpId { get; set; }
    }
}

