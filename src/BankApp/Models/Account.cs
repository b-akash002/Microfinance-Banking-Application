namespace BankApp.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public int CustomerId { get; set; }
        public int OpenedByEmpId { get; set; }
        public string Status { get; set; } = "Active";
        public int SMEmpId { get; set; }
        public int BMEmpId { get; set; }
        public int BCMEmpId { get; set; }
        public DateTime OpeningDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Customer? Customer { get; set; }
        public Employee? OpenedByEmployee { get; set; }
    }
}
