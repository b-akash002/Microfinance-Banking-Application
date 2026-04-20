using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;
        private readonly GroupRepository _groupRepository;
        private readonly EmployeeRepository _employeeRepository;

        public CustomerService(DatabaseHelper db)
        {
            _customerRepository = new CustomerRepository(db);
            _groupRepository = new GroupRepository(db);
            _employeeRepository = new EmployeeRepository(db);
        }

        public List<Customer> GetAll()
        {
            return _customerRepository.GetAll();
        }

        public Customer? GetById(int id)
        {
            return _customerRepository.GetById(id);
        }

        public List<Customer> GetByGroup(int groupId)
        {
            return _customerRepository.GetByGroup(groupId);
        }

        public void Create(Customer customer)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new ArgumentException("Customer name is required");

            if (string.IsNullOrWhiteSpace(customer.Phone))
                throw new ArgumentException("Customer phone is required");

            if (string.IsNullOrWhiteSpace(customer.Address))
                throw new ArgumentException("Customer address is required");

            // Validate SMEmpId exists and is an SM
            var smEmployee = _employeeRepository.GetById(customer.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            // Validate group if provided
            if (customer.GroupId.HasValue)
            {
                var group = _groupRepository.GetById(customer.GroupId.Value);
                if (group == null)
                    throw new ArgumentException("Invalid group ID");
            }

            // Set default values
            customer.Status = "Active";
            customer.CreatedAt = DateTime.UtcNow;
            customer.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Create(customer);
        }

        public void Update(Customer customer)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new ArgumentException("Customer name is required");

            if (string.IsNullOrWhiteSpace(customer.Phone))
                throw new ArgumentException("Customer phone is required");

            if (string.IsNullOrWhiteSpace(customer.Address))
                throw new ArgumentException("Customer address is required");

            // Validate SMEmpId exists and is an SM
            var smEmployee = _employeeRepository.GetById(customer.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            // Validate group if provided
            if (customer.GroupId.HasValue)
            {
                var group = _groupRepository.GetById(customer.GroupId.Value);
                if (group == null)
                    throw new ArgumentException("Invalid group ID");
            }

            customer.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Update(customer);
        }

        public void Delete(int id)
        {
            // Check if customer has active loans
            var customer = _customerRepository.GetById(id);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            // Business logic: prevent deletion if customer has active loans
            // This would require checking LoanRepository - for now, allow deletion
            // In a real application, you'd check for active loans and prevent deletion

            _customerRepository.Delete(id);
        }

        public void ApproveCustomer(int customerId, int bmEmpId, int? bcmEmpId = null)
        {
            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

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

            customer.BMEmpId = bmEmpId;
            customer.BCMEmpId = bcmEmpId;
            customer.Status = "Approved";
            customer.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Update(customer);
        }

        public void ConvertTargetToCustomer(int targetId, int bmEmpId, int? bcmEmpId = null)
        {
            var targetRepository = new TargetRepository(_customerRepository.GetType().GetProperty("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_customerRepository) as DatabaseHelper ?? throw new InvalidOperationException("Cannot access database helper"));
            var target = targetRepository.GetById(targetId);

            if (target == null)
                throw new ArgumentException("Target not found");

            if (target.Status != "Approved")
                throw new ArgumentException("Target must be approved before conversion");

            // Create new customer from target
            var customer = new Customer
            {
                Name = target.Name,
                Phone = target.Phone,
                Address = target.Address,
                SMEmpId = target.SMEmpId,
                BMEmpId = bmEmpId,
                BCMEmpId = bcmEmpId,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _customerRepository.Create(customer);

            // Update target status
            target.Status = "Converted";
            targetRepository.Update(target);
        }
    }
}

