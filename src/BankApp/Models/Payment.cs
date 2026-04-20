namespace BankApp.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int LoanId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; } = "Cash"; // Cash, Bank Transfer, Cheque
        public DateTime PaymentDate { get; set; }
        public DateTime DueDate { get; set; }
        public int CollectedByEmpId { get; set; }
        public string Status { get; set; } = "Paid"; // Paid, Pending, Overdue
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Loan? Loan { get; set; }
        public Customer? Customer { get; set; }
        public Employee? CollectedByEmployee { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int SMEmpId { get; set; }
        public int BMEmpId { get; set; }
        public int BCMEmpId { get; set; }
    }

    public class GroupMeeting
    {
        public int MeetingId { get; set; }
        public int GroupId { get; set; }
        public DateTime MeetingDate { get; set; }
        public int ScheduledByEmpId { get; set; }
        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled
        public int? AttendanceCount { get; set; }
        public int TotalMembers { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Group? Group { get; set; }
        public Employee? ScheduledByEmployee { get; set; }
        public List<MeetingAttendance>? Attendances { get; set; }
    }

    public class MeetingAttendance
    {
        public int AttendanceId { get; set; }
        public int MeetingId { get; set; }
        public int CustomerId { get; set; }
        public bool IsPresent { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public GroupMeeting? Meeting { get; set; }
        public Customer? Customer { get; set; }
    }
}
