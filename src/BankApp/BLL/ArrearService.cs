using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class ArrearService
    {
        private readonly ArrearRepository _arrearRepository;
        private readonly LoanRepository _loanRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly PaymentRepository _paymentRepository;

        public ArrearService(DatabaseHelper db)
        {
            _arrearRepository = new ArrearRepository(db);
            _loanRepository = new LoanRepository(db);
            _customerRepository = new CustomerRepository(db);
            _employeeRepository = new EmployeeRepository(db);
            _paymentRepository = new PaymentRepository(db);
        }

        public List<Arrear> GetAll()
        {
            return _arrearRepository.GetAll();
        }

        public Arrear? GetById(int arrearId)
        {
            return _arrearRepository.GetAll().FirstOrDefault(a => a.ArrearId == arrearId);
        }

        public List<Arrear> GetByLoan(int loanId)
        {
            return _arrearRepository.GetByLoan(loanId);
        }

        public List<Arrear> GetByCustomer(int customerId)
        {
            return _arrearRepository.GetByCustomer(customerId);
        }

        public List<Arrear> GetActiveArrears()
        {
            return _arrearRepository.GetActiveArrears();
        }

        public void CreateArrear(Arrear arrear)
        {
            // Business logic validation
            if (arrear.ArrearAmount <= 0)
                throw new ArgumentException("Arrear amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(arrear.ArrearType))
                throw new ArgumentException("Arrear type is required");

            if (!new[] { "EMI", "Meeting", "Penalty" }.Contains(arrear.ArrearType))
                throw new ArgumentException("Invalid arrear type");

            // Validate loan exists and is active
            var loan = _loanRepository.GetById(arrear.LoanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            if (loan.Status != "Active" && loan.Status != "Disbursed")
                throw new ArgumentException("Arrears can only be created for active or disbursed loans");

            // Validate customer exists
            var customer = _customerRepository.GetById(arrear.CustomerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            // Validate employee exists
            var employee = _employeeRepository.GetById(arrear.ReportedByEmpId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            // Set default values
            arrear.Status = "Active";
            arrear.CreatedAt = DateTime.UtcNow;
            arrear.UpdatedAt = DateTime.UtcNow;

            _arrearRepository.Create(arrear);
        }

        public void ResolveArrear(int arrearId, int resolvedByEmpId, string remarks)
        {
            var arrear = _arrearRepository.GetAll().FirstOrDefault(a => a.ArrearId == arrearId);
            if (arrear == null)
                throw new ArgumentException("Arrear not found");

            if (arrear.Status != "Active")
                throw new ArgumentException("Only active arrears can be resolved");

            // Validate employee
            var employee = _employeeRepository.GetById(resolvedByEmpId);
            if (employee == null)
                throw new ArgumentException("Invalid employee ID");

            _arrearRepository.ResolveArrear(arrearId, DateTime.UtcNow, remarks);
        }

        public void EscalateArrear(int arrearId, int escalatedByEmpId, string reason)
        {
            var arrear = _arrearRepository.GetAll().FirstOrDefault(a => a.ArrearId == arrearId);
            if (arrear == null)
                throw new ArgumentException("Arrear not found");

            if (arrear.Status != "Active")
                throw new ArgumentException("Only active arrears can be escalated");

            // Validate employee
            var employee = _employeeRepository.GetById(escalatedByEmpId);
            if (employee == null)
                throw new ArgumentException("Invalid employee ID");

            // Update status to Escalated and add remarks
            arrear.Status = "Escalated";
            arrear.Remarks += $" Escalated by {employee.Name}: {reason}";
            arrear.UpdatedAt = DateTime.UtcNow;

            _arrearRepository.Update(arrear);
        }

        public void Recover(int arrearId, decimal recoveryAmount, int recoveredByEmpId)
        {
            var arrear = _arrearRepository.GetAll().FirstOrDefault(a => a.ArrearId == arrearId);
            if (arrear == null)
                throw new ArgumentException("Arrear not found");

            if (arrear.Status != "Active")
                throw new ArgumentException("Only active arrears can be recovered");

            if (recoveryAmount <= 0 || recoveryAmount > arrear.ArrearAmount)
                throw new ArgumentException("Invalid recovery amount");

            // Validate employee
            var employee = _employeeRepository.GetById(recoveredByEmpId);
            if (employee == null)
                throw new ArgumentException("Invalid employee ID");

            // Create a payment record for the recovery
            var payment = new Payment
            {
                LoanId = arrear.LoanId,
                CustomerId = arrear.CustomerId,
                Amount = recoveryAmount,
                PaymentType = "Arrear Recovery",
                PaymentDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow,
                CollectedByEmpId = recoveredByEmpId,
                Status = "Paid",
                Remarks = $"Arrear recovery for {arrear.ArrearType}",
                CreatedAt = DateTime.UtcNow
            };

            _paymentRepository.Create(payment);

            // If fully recovered, resolve the arrear
            if (recoveryAmount >= arrear.ArrearAmount)
            {
                _arrearRepository.ResolveArrear(arrearId, DateTime.UtcNow, "Fully recovered through payment");
            }
            else
            {
                // Update arrear amount
                arrear.ArrearAmount -= recoveryAmount;
                arrear.UpdatedAt = DateTime.UtcNow;
                _arrearRepository.Update(arrear);
            }
        }

        public void CreateArrearFromOverduePayment(Payment overduePayment, int reportedByEmpId, string arrearType)
        {
            var arrear = new Arrear
            {
                LoanId = overduePayment.LoanId,
                CustomerId = overduePayment.CustomerId,
                ArrearAmount = overduePayment.Amount,
                ArrearType = arrearType,
                ReportedByEmpId = reportedByEmpId,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            CreateArrear(arrear);
        }

        public void Update(Arrear arrear)
        {
            if (arrear == null)
                throw new ArgumentNullException(nameof(arrear));

            if (arrear.ArrearAmount <= 0)
                throw new ArgumentException("Arrear amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(arrear.ArrearType))
                throw new ArgumentException("Arrear type is required");

            arrear.UpdatedAt = DateTime.UtcNow;
            _arrearRepository.Update(arrear);
        }

        public void Delete(int id)
        {
            var arrear = _arrearRepository.GetAll().FirstOrDefault(a => a.ArrearId == id);
            if (arrear != null && arrear.Status == "Resolved")
                throw new ArgumentException("Cannot delete resolved arrears");

            _arrearRepository.Delete(id);
        }

        public decimal GetTotalArrearsByLoan(int loanId)
        {
            return _arrearRepository.GetTotalArrearsByLoan(loanId);
        }

        public decimal GetTotalArrearsByCustomer(int customerId)
        {
            var arrears = _arrearRepository.GetByCustomer(customerId);
            return arrears.Where(a => a.Status == "Active").Sum(a => a.ArrearAmount);
        }

        public List<string> GetArrearTypes()
        {
            return new List<string> { "EMI", "Meeting", "Penalty" };
        }

        public object GetArrearStats()
        {
            var allArrears = _arrearRepository.GetAll();
            return new
            {
                TotalArrears = allArrears.Count,
                ActiveArrears = allArrears.Count(a => a.Status == "Active"),
                ResolvedArrears = allArrears.Count(a => a.Status == "Resolved"),
                EscalatedArrears = allArrears.Count(a => a.Status == "Escalated"),
                TotalAmount = allArrears.Where(a => a.Status == "Active").Sum(a => a.ArrearAmount)
            };
        }

        public List<Payment> GetOverduePayments()
        {
            // Get payments that are overdue (due date < today and status != Paid)
            return _paymentRepository.GetAll().Where(p => p.DueDate < DateTime.UtcNow && p.Status != "Paid").ToList();
        }

        public void GenerateEMIDefaultArrear(int loanId, DateTime dueDate, int reportedByEmpId)
        {
            var loan = _loanRepository.GetById(loanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            // Check if EMI is due and not paid
            var payments = _paymentRepository.GetByLoan(loanId);
            var lastPayment = payments.Where(p => p.PaymentType == "EMI" && p.DueDate <= dueDate)
                                     .OrderByDescending(p => p.PaymentDate)
                                     .FirstOrDefault();

            if (lastPayment == null || lastPayment.PaymentDate > dueDate)
            {
                // Create arrear for missed EMI
                var arrear = new Arrear
                {
                    LoanId = loanId,
                    CustomerId = loan.CustomerId,
                    ArrearAmount = loan.MonthlyEMI,
                    ArrearType = "EMI",
                    Status = "Active",
                    ReportedByEmpId = reportedByEmpId,
                    Remarks = $"Missed EMI payment due on {dueDate:yyyy-MM-dd}",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _arrearRepository.Create(arrear);
            }
        }
    }
}

