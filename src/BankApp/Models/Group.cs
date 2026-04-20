namespace BankApp.Models
{
    public class Group
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string GroupCode { get; set; } = string.Empty;
        public string Village { get; set; } = string.Empty;
        public int SMEmpId { get; set; } // SM who created the group
        public int? BMEmpId { get; set; } // BM who approved
        public string Status { get; set; } = "Active"; // Active, Inactive, Completed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Employee? SMEmployee { get; set; }
     //   public int GroupId { get; set; }
        public int? BCMEmpId { get; set; }
        public List<GroupMember>? Members { get; set; }
    }

    public class GroupMember
    {
        public int GroupMemberId { get; set; }
        public int GroupId { get; set; }
        public int CustomerId { get; set; }
        public int TargetId { get; set; }
        public bool IsLeader { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Group? Group { get; set; }
        public Target? Target { get; set; }
    }
}
