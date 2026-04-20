using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class LoanService
    {
        private readonly LoanRepository _loanRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly PaymentRepository _paymentRepository;

        public LoanService(DatabaseHelper db)
        {
            _loanRepository = new LoanRepository(db);
            _customerRepository = new CustomerRepository(db);
            _employeeRepository = new EmployeeRepository(db);
            _paymentRepository = new PaymentRepository(db);
        }

        public List<Loan> GetAll()
        {
            return _loanRepository.GetAll();
        }

        public List<Loan> GetByGroup(int groupId)
        {
            var customers = _customerRepository.GetByGroup(groupId);
            var customerIds = customers.Select(c => c.CustomerId).ToList();
            return _loanRepository.GetAll().Where(l => customerIds.Contains(l.CustomerId)).ToList();
        }

        public Loan? GetById(int id)
        {
            return _loanRepository.GetById(id);
        }

        public List<Loan> GetByCustomer(int customerId)
        {
            return _loanRepository.GetByCustomer(customerId);
        }

        public List<string> GetLoanTypes()
        {
            return new List<string> { "Personal", "Business", "Agricultural", "MicroCredit" };
        }

        public void Create(Loan loan)
        {
            Apply(loan);
        }

        public void Apply(Loan loan)
        {
            // Business logic validation
            if (loan.Principal <= 0)
                throw new ArgumentException("Loan principal must be greater than zero");

            if (loan.InterestRate < 0 || loan.InterestRate > 100)
                throw new ArgumentException("Invalid interest rate");

            if (loan.TermMonths <= 0)
                throw new ArgumentException("Loan term must be greater than zero");

            // Validate customer exists and is approved
            var customer = _customerRepository.GetById(loan.CustomerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            if (customer.Status != "Approved")
                throw new ArgumentException("Customer must be approved before loan application");

            // Validate SM employee
            var smEmployee = _employeeRepository.GetById(loan.SMEmpId);
            if (smEmployee == null || !smEmployee.IsSM)
                throw new ArgumentException("Invalid SM employee ID");

            // Calculate EMI and total amount
            loan.MonthlyEMI = CalculateEMI(loan.Principal, loan.InterestRate, loan.TermMonths);
            loan.TotalAmount = loan.MonthlyEMI * loan.TermMonths;

            // Set default values
            loan.Status = "Applied";
            loan.DisbursementDate = DateTime.UtcNow;
            loan.CreatedAt = DateTime.UtcNow;
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.Create(loan);
        }

        public void ApproveLoan(int loanId, int bmEmpId, int? bcmEmpId = null)
        {
            var loan = _loanRepository.GetById(loanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            if (loan.Status != "Applied")
                throw new ArgumentException("Only applied loans can be approved");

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

            loan.BMEmpId = bmEmpId;
            loan.BCMEmpId = bcmEmpId;
            loan.Status = "Approved";
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.Update(loan);
        }

        public object GetLoanStats()
        {
            var loans = _loanRepository.GetAll();
            return new
            {
                TotalLoans = loans.Count,
                ApprovedLoans = loans.Count(l => l.Status == "Approved"),
                DisbursedLoans = loans.Count(l => l.Status == "Disbursed"),
                TotalAmount = loans.Where(l => l.Status == "Disbursed").Sum(l => l.TotalAmount)
            };
        }

        public void Repay(int loanId, decimal amount, int collectedByEmpId, string paymentType = "EMI")
        {
            var loan = _loanRepository.GetById(loanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            if (loan.Status != "Disbursed" && loan.Status != "Active")
                throw new ArgumentException("Loan must be disbursed or active for repayment");

            if (amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero");

            // Validate employee
            var employee = _employeeRepository.GetById(collectedByEmpId);
            if (employee == null)
                throw new ArgumentException("Invalid employee ID");

            // Calculate outstanding amount
            var totalPaid = _paymentRepository.GetTotalPaidByLoan(loanId);
            var outstandingAmount = loan.TotalAmount - totalPaid;

            if (amount > outstandingAmount)
                throw new ArgumentException("Payment amount cannot exceed outstanding amount");

            // Create payment record
            var payment = new Payment
            {
                LoanId = loanId,
                CustomerId = loan.CustomerId,
                Amount = amount,
                PaymentType = paymentType,
                PaymentDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddMonths(1), // Next EMI due date
                CollectedByEmpId = collectedByEmpId,
                Status = "Paid",
                Remarks = $"EMI payment of {amount:C}",
                CreatedAt = DateTime.UtcNow
            };

            _paymentRepository.Create(payment);

            // Update loan status if fully paid
            var newTotalPaid = totalPaid + amount;
            if (newTotalPaid >= loan.TotalAmount)
            {
                loan.Status = "Completed";
                loan.UpdatedAt = DateTime.UtcNow;
                _loanRepository.Update(loan);
            }
            else if (loan.Status == "Disbursed")
            {
                loan.Status = "Active";
                loan.UpdatedAt = DateTime.UtcNow;
                _loanRepository.Update(loan);
            }
        }

        public decimal GetOutstandingAmount(int loanId)
        {
            var loan = _loanRepository.GetById(loanId);
            if (loan == null)
                return 0;

            var totalPaid = _paymentRepository.GetTotalPaidByLoan(loanId);
            return loan.TotalAmount - totalPaid;
        }

        public decimal CalculateEMI(decimal principal, decimal interestRate, int termMonths)
        {
            // Monthly interest rate
            var monthlyRate = (double)interestRate / 100 / 12;

            // EMI formula: P * r * (1+r)^n / ((1+r)^n - 1)
            var emi = principal * (decimal)monthlyRate * (decimal)Math.Pow(1 + monthlyRate, termMonths) /
                     ((decimal)Math.Pow(1 + monthlyRate, termMonths) - 1);

            return Math.Round((decimal)emi, 2);
        }

        public void Update(Loan loan)
        {
            // Business logic validation
            if (loan.Principal <= 0)
                throw new ArgumentException("Loan principal must be greater than zero");

            if (loan.InterestRate < 0 || loan.InterestRate > 100)
                throw new ArgumentException("Invalid interest rate");

            if (loan.TermMonths <= 0)
                throw new ArgumentException("Loan term must be greater than zero");

            loan.MonthlyEMI = CalculateEMI(loan.Principal, loan.InterestRate, loan.TermMonths);
            loan.TotalAmount = loan.MonthlyEMI * loan.TermMonths;
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.Update(loan);
        }

        public void Delete(int id)
        {
            var loan = _loanRepository.GetById(id);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            // Prevent deletion of disbursed or active loans
            if (loan.Status == "Disbursed" || loan.Status == "Active" || loan.Status == "Completed")
                throw new ArgumentException("Cannot delete disbursed, active, or completed loans");

            _loanRepository.Delete(id);
        }

        public void DisburseLoan(int loanId, int disbursedByEmpId, decimal disbursementAmount)
        {
            var loan = _loanRepository.GetById(loanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            if (loan.Status != "Approved")
                throw new ArgumentException("Only approved loans can be disbursed");

            if (disbursementAmount <= 0 || disbursementAmount > loan.Principal)
                throw new ArgumentException("Invalid disbursement amount");

            // Validate employee
            var employee = _employeeRepository.GetById(disbursedByEmpId);
            if (employee == null)
                throw new ArgumentException("Invalid employee ID");

            // Update loan status
            loan.Status = "Disbursed";
            loan.DisbursementDate = DateTime.UtcNow;
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.Update(loan);

            // Create disbursement record (assuming there's a table, but for now, just update)
            // If there's LoanDisbursements table, create record
        }

        public void RejectLoan(int loanId, string reason)
        {
            var loan = _loanRepository.GetById(loanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            if (loan.Status != "Pending" && loan.Status != "Under Review")
                throw new ArgumentException("Only pending or under review loans can be rejected");

            loan.Status = "Rejected";
            loan.Remarks = reason;
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.Update(loan);
        }
    }
}

