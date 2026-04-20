using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class GroupService
    {
        private readonly GroupRepository _groupRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly LoanRepository _loanRepository;

        public GroupService(DatabaseHelper db)
        {
            _groupRepository = new GroupRepository(db);
            _employeeRepository = new EmployeeRepository(db);
            _customerRepository = new CustomerRepository(db);
            _loanRepository = new LoanRepository(db);
        }

        public List<Group> GetAll()
        {
            return _groupRepository.GetAll();
        }

        public Group? GetById(int id)
        {
            return _groupRepository.GetById(id);
        }

        public List<Group> GetBySM(int smEmpId)
        {
            return _groupRepository.GetBySM(smEmpId);
        }

        public List<Customer> GetGroupMembers(int groupId)
        {
            var groupMembers = _groupRepository.GetGroupMembers(groupId);
            var customerIds = groupMembers.Select(gm => gm.CustomerId).Distinct().ToList();
            return _customerRepository.GetAll().Where(c => customerIds.Contains(c.CustomerId)).ToList();
        }

        public void Create(Group group)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(group.GroupName))
                throw new ArgumentException("Group name is required");

            if (string.IsNullOrWhiteSpace(group.Village))
                throw new ArgumentException("Group village is required");

            // Validate SM employee exists and is an SM
            var smEmployee = _employeeRepository.GetById(group.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            // Set default values
            group.Status = "Active";
            group.CreatedAt = DateTime.UtcNow;
            group.UpdatedAt = DateTime.UtcNow;

            _groupRepository.Create(group);
        }

        public void Update(Group group)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(group.GroupName))
                throw new ArgumentException("Group name is required");

            if (string.IsNullOrWhiteSpace(group.Village))
                throw new ArgumentException("Group village is required");

            // Validate SM employee exists and is an SM
            var smEmployee = _employeeRepository.GetById(group.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            group.UpdatedAt = DateTime.UtcNow;

            _groupRepository.Update(group);
        }

        public void AddGroupMember(int groupId, int customerId)
        {
            var group = _groupRepository.GetById(groupId);
            if (group == null)
                throw new ArgumentException("Group not found");

            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            if (customer.GroupId.HasValue)
                throw new ArgumentException("Customer is already part of another group");

            // Check group size limit (typically 5-10 members for microfinance)
            var members = _groupRepository.GetGroupMembers(groupId);
            if (members.Count >= 10)
                throw new ArgumentException("Group has reached maximum member limit");

            _groupRepository.AddGroupMember(new GroupMember
            {
                GroupId = groupId,
                TargetId = customerId, // Assuming customerId corresponds to targetId
                IsLeader = false,
                JoinedAt = DateTime.UtcNow
            });

            // Update customer's group
            customer.GroupId = groupId;
            customer.UpdatedAt = DateTime.UtcNow;
            _customerRepository.Update(customer);
        }

        public void RemoveGroupMember(int groupId, int customerId)
        {
            var group = _groupRepository.GetById(groupId);
            if (group == null)
                throw new ArgumentException("Group not found");

            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            if (customer.GroupId != groupId)
                throw new ArgumentException("Customer is not a member of this group");

            var members = _groupRepository.GetGroupMembers(groupId);
            var member = members.FirstOrDefault(m => m.TargetId == customerId);
            if (member != null)
            {
                _groupRepository.RemoveGroupMember(member.GroupMemberId);
            }

            // Update customer's group
            customer.GroupId = null;
            customer.UpdatedAt = DateTime.UtcNow;
            _customerRepository.Update(customer);
        }

        public void ApproveGroup(int groupId, int bmEmpId, int? bcmEmpId = null)
        {
            var group = _groupRepository.GetById(groupId);
            if (group == null)
                throw new ArgumentException("Group not found");

            if (group.Status != "Active")
                throw new ArgumentException("Only active groups can be approved");

            // Validate BM employee
            var bmEmployee = _employeeRepository.GetById(bmEmpId);
            if (bmEmployee == null || !bmEmployee.IsBM)
                throw new ArgumentException("Invalid BM employee ID");

            // Validate BCM employee if provided
            if (bcmEmpId.HasValue)
            {
                var bcmEmployee = _employeeRepository.GetById(bcmEmpId.Value);
                if (bcmEmployee == null || !bcmEmployee.IsBCM)
                    throw new ArgumentException("Invalid BCM employee ID");
            }

            group.BMEmpId = bmEmpId;
            group.BCMEmpId = bcmEmpId;
            group.Status = "Approved";
            group.UpdatedAt = DateTime.UtcNow;

            _groupRepository.Update(group);
        }

        public void DeactivateGroup(int groupId)
        {
            var group = _groupRepository.GetById(groupId);
            if (group == null)
                throw new ArgumentException("Group not found");

            group.Status = "Inactive";
            group.UpdatedAt = DateTime.UtcNow;

            _groupRepository.Update(group);
        }

        public void Delete(int id)
        {
            var group = _groupRepository.GetById(id);
            if (group == null)
                throw new ArgumentException("Group not found");

            // Check if group has members
            var members = _groupRepository.GetGroupMembers(id);
            if (members.Any())
                throw new ArgumentException("Cannot delete group with active members");

            _groupRepository.Delete(id);
        }

        public List<string> GetVillages()
        {
            return _groupRepository.GetVillages();
        }

        public Dictionary<string, int> GetGroupStatsByStatus()
        {
            var groups = _groupRepository.GetAll();
            return groups.GroupBy(g => g.Status)
                        .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetGroupStatsByVillage()
        {
            var groups = _groupRepository.GetAll();
            return groups.GroupBy(g => g.Village)
                        .ToDictionary(g => g.Key, g => g.Count());
        }

        public int GetGroupSize(int groupId)
        {
            var members = _groupRepository.GetGroupMembers(groupId);
            return members.Count;
        }

        public List<Customer> GetGroupMembersWithLoans(int groupId)
        {
            var customers = _customerRepository.GetByGroup(groupId);
            
            // Enrich with loan information
            foreach (var customer in customers)
            {
                var loans = _loanRepository.GetByCustomer(customer.CustomerId);
                customer.CurrentLoan = loans.FirstOrDefault(); // Assuming one loan per customer
            }

            return customers;
        }

        public List<Customer> GetAvailableCustomers()
        {
            var allCustomers = _customerRepository.GetAll();
            // Filter out customers that are already in a group
            var customersInGroups = _groupRepository.GetAll()
                .SelectMany(g => _groupRepository.GetGroupMembers(g.GroupId))
                .Select(c => c.CustomerId)
                .Distinct()
                .ToList();

            return allCustomers.Where(c => !customersInGroups.Contains(c.CustomerId)).ToList();
        }

        public object GetGroupStats()
        {
            var groups = _groupRepository.GetAll();
            return new
            {
                TotalGroups = groups.Count,
                ActiveGroups = groups.Count(g => g.Status == "Active"),
                InactiveGroups = groups.Count(g => g.Status == "Inactive"),
                TotalMembers = groups.SelectMany(g => _groupRepository.GetGroupMembers(g.GroupId)).Count(),
                GroupsByStatus = GetGroupStatsByStatus(),
                GroupsByVillage = GetGroupStatsByVillage()
            };
        }
    }
}
