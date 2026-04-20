namespace BankApp.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int CustomerId { get; set; }
        public int AccountId { get; set; }
        public int ProcessedByEmpId { get; set; }
        public int? SMEmpId { get; set; }
        public int? BMEmpId { get; set; }
        public int? BCMEmpId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Customer? Customer { get; set; }
        public Account? Account { get; set; }
        public Employee? ProcessedByEmployee { get; set; }
    }
}

