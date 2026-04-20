using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class TargetService
    {
        private readonly TargetRepository _targetRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly CustomerRepository _customerRepository;

        public TargetService(DatabaseHelper db)
        {
            _targetRepository = new TargetRepository(db);
            _employeeRepository = new EmployeeRepository(db);
            _customerRepository = new CustomerRepository(db);
        }

        public List<Target> GetAll()
        {
            return _targetRepository.GetAll();
        }

        public Target? GetById(int id)
        {
            return _targetRepository.GetById(id);
        }

        public List<Target> GetBySM(int smEmpId)
        {
            return _targetRepository.GetBySM(smEmpId);
        }

        public List<Target> GetByVillage(string village)
        {
            return _targetRepository.GetByVillage(village);
        }

        public void Create(Target target)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(target.Name))
                throw new ArgumentException("Target name is required");

            if (string.IsNullOrWhiteSpace(target.Phone))
                throw new ArgumentException("Target phone is required");

            if (string.IsNullOrWhiteSpace(target.Address))
                throw new ArgumentException("Target address is required");

            if (string.IsNullOrWhiteSpace(target.Village))
                throw new ArgumentException("Target village is required");

            // Validate SM employee exists and is an SM
            var smEmployee = _employeeRepository.GetById(target.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            // Set default values
            target.Status = "Identified";
            target.CreatedAt = DateTime.UtcNow;
            target.UpdatedAt = DateTime.UtcNow;

            _targetRepository.Create(target);
        }

        public void Update(Target target)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(target.Name))
                throw new ArgumentException("Target name is required");

            if (string.IsNullOrWhiteSpace(target.Phone))
                throw new ArgumentException("Target phone is required");

            if (string.IsNullOrWhiteSpace(target.Address))
                throw new ArgumentException("Target address is required");

            if (string.IsNullOrWhiteSpace(target.Village))
                throw new ArgumentException("Target village is required");

            // Validate SM employee exists and is an SM
            var smEmployee = _employeeRepository.GetById(target.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            target.UpdatedAt = DateTime.UtcNow;

            _targetRepository.Update(target);
        }

        public void ApproveTarget(int targetId, int bmEmpId, int? bcmEmpId = null)
        {
            var target = _targetRepository.GetById(targetId);
            if (target == null)
                throw new ArgumentException("Target not found");

            if (target.Status != "Identified")
                throw new ArgumentException("Only identified targets can be approved");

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

            target.BMEmpId = bmEmpId;
            target.BCMEmpId = bcmEmpId;
            target.Status = "Approved";
            target.UpdatedAt = DateTime.UtcNow;

            _targetRepository.Update(target);
        }

        public void ConvertToCustomer(int targetId, int bmEmpId, int? bcmEmpId = null)
        {
            var target = _targetRepository.GetById(targetId);
            if (target == null)
                throw new ArgumentException("Target not found");

            if (target.Status != "Approved")
                throw new ArgumentException("Target must be approved before conversion");

            // Create customer from target
            var customer = new Customer
            {
                Name = target.Name,
                Phone = target.Phone,
                Address = target.Address,
                Email = target.Email,
                SMEmpId = target.SMEmpId,
                BMEmpId = bmEmpId,
                BCMEmpId = bcmEmpId,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _customerRepository.Create(customer);

            // Update target status
            _targetRepository.ConvertToCustomer(targetId, customer.CustomerId);
        }

        public void RejectTarget(int targetId, string reason)
        {
            var target = _targetRepository.GetById(targetId);
            if (target == null)
                throw new ArgumentException("Target not found");

            if (target.Status != "Identified")
                throw new ArgumentException("Only identified targets can be rejected");

            target.Status = "Rejected";
            target.Remarks = reason;
            target.UpdatedAt = DateTime.UtcNow;

            _targetRepository.Update(target);
        }

        public void Delete(int id)
        {
            var target = _targetRepository.GetById(id);
            if (target == null)
                throw new ArgumentException("Target not found");

            // Prevent deletion of approved or converted targets
            if (target.Status == "Approved" || target.Status == "Converted")
                throw new ArgumentException("Cannot delete approved or converted targets");

            _targetRepository.Delete(id);
        }

        public List<string> GetVillages()
        {
            return _targetRepository.GetVillages();
        }

        public Dictionary<string, int> GetTargetStatsByStatus()
        {
            var targets = _targetRepository.GetAll();
            return targets.GroupBy(t => t.Status)
                         .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetTargetStatsByVillage()
        {
            var targets = _targetRepository.GetAll();
            return targets.GroupBy(t => t.Village)
                         .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
