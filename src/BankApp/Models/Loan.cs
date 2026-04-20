namespace BankApp.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int CustomerId { get; set; }
        public int AccountId { get; set; }
        public string LoanType { get; set; } = "Personal"; // Personal, Business, Agricultural, MicroCredit
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public string Status { get; set; } = "Pending";
        public string Purpose { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public int? ApprovedByBMEmpId { get; set; }
        public int? ApprovedByBCMEmpId { get; set; }
        public DateTime? DisbursementDate { get; set; }
        public bool IsLoanClosed { get; set; } = false; // 0 = Open, 1 = Closed
        public int EMIsPaid { get; set; } = 0; // Total EMIs paid
        public int CurrentEMINumber { get; set; } = 1; // Next EMI to be collected (1, 2, 3...)
        public int EMIPaymentStatus { get; set; } = 0; // 0 = Miss/Pending, 1 = Paid on time
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Customer? Customer { get; set; }
        public Account? Account { get; set; }
        public Employee? BMEmployee { get; set; }
        public int SMEmpId { get; set; }
        public int BMEmpId { get; set; }
        public int? BCMEmpId { get; set; }
        //  public int LoanId { get; set; }
    
        public Employee? BCMEmployee { get; set; }
        public List<LoanDisbursement>? Disbursements { get; set; }
        public List<Payment>? Payments { get; set; }
        public List<Arrear>? Arrears { get; set; }

        // Calculated properties
        public decimal TotalAmount { get; set; }
        public decimal MonthlyEMI { get; set; }
        public decimal TotalPaid => Payments?.Where(p => p.Status == "Paid").Sum(p => p.Amount) ?? 0;
        public decimal OutstandingAmount => TotalAmount - TotalPaid;
    }

    public class LoanDisbursement
    {
        public int DisbursementId { get; set; }
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DisbursementDate { get; set; }
        public int DisbursedByEmpId { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Loan? Loan { get; set; }
        public Employee? DisbursedByEmployee { get; set; }
    }
}

