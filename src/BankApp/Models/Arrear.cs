namespace BankApp.Models
{
    public class Arrear
    {
        public int ArrearId { get; set; }
        public int LoanId { get; set; }
        public int CustomerId { get; set; }
        public int? PaymentId { get; set; }
        public decimal ArrearAmount { get; set; }
        public string ArrearType { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public int ReportedByEmpId { get; set; }
        public int SMEmpId => ReportedByEmpId; // Alias for compatibility
        public DateTime? ResolutionDate { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Loan? Loan { get; set; }
        public Customer? Customer { get; set; }
        public Employee? ReportedByEmployee { get; set; }
    }
}
