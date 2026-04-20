namespace BankApp.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int? GroupId { get; set; }
        public int SMEmpId { get; set; } // SM who converted this customer
        public int? BMEmpId { get; set; } // BM who approved
        public int? BCMEmpId { get; set; } // BCM who approved
        public string Status { get; set; } = "Active"; // Active, Inactive, Defaulted
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Group? Group { get; set; }
        public Employee? SMEmployee { get; set; }
        public Employee? BMEmployee { get; set; }
        public Employee? BCMEmployee { get; set; }
        public List<Loan>? Loans { get; set; }
        public List<Payment>? Payments { get; set; }
        public List<Arrear>? Arrears { get; set; }
        public Loan? CurrentLoan { get; set; } // For convenience
    }
}

