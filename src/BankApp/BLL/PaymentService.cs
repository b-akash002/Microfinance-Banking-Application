using BankApp.BankDAL;
using BankApp.Models;

namespace BankApp.BLL
{
    public class PaymentService
    {
        private readonly PaymentRepository _paymentRepository;
        private readonly LoanRepository _loanRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly EmployeeRepository _employeeRepository;

        public PaymentService(DatabaseHelper db)
        {
            _paymentRepository = new PaymentRepository(db);
            _loanRepository = new LoanRepository(db);
            _customerRepository = new CustomerRepository(db);
            _employeeRepository = new EmployeeRepository(db);
        }

        public List<Payment> GetAll()
        {
            return _paymentRepository.GetAll();
        }

        public Payment? GetById(int paymentId)
        {
            return _paymentRepository.GetAll().FirstOrDefault(p => p.PaymentId == paymentId);
        }

        public List<Payment> GetByLoan(int loanId)
        {
            return _paymentRepository.GetByLoan(loanId);
        }

        public List<Payment> GetByCustomer(int customerId)
        {
            return _paymentRepository.GetByCustomer(customerId);
        }

        public void Create(Payment payment)
        {
            // Business logic validation
            if (payment.Amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(payment.PaymentType))
                throw new ArgumentException("Payment type is required");

            if (!new[] { "EMI", "Penalty", "Arrear Recovery", "Prepayment" }.Contains(payment.PaymentType))
                throw new ArgumentException("Invalid payment type");

            // Validate loan exists and is active
            var loan = _loanRepository.GetById(payment.LoanId);
            if (loan == null)
                throw new ArgumentException("Loan not found");

            if (loan.Status != "Active" && loan.Status != "Disbursed")
                throw new ArgumentException("Payments can only be made for active or disbursed loans");

            // Validate customer exists
            var customer = _customerRepository.GetById(payment.CustomerId);
            if (customer == null)
                throw new ArgumentException("Customer not found");

            // Validate employee exists
            var employee = _employeeRepository.GetById(payment.CollectedByEmpId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            // For EMI payments, validate amount matches monthly EMI
            if (payment.PaymentType == "EMI" && payment.Amount != loan.MonthlyEMI)
                throw new ArgumentException($"EMI payment amount must be {loan.MonthlyEMI:C}");

            // Set default values
            payment.PaymentDate = DateTime.UtcNow;
            payment.Status = "Paid";
            payment.CreatedAt = DateTime.UtcNow;

            _paymentRepository.Create(payment);
        }

        public void Update(Payment payment)
        {
            // Business logic validation
            if (payment.Amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero");

            if (string.IsNullOrWhiteSpace(payment.PaymentType))
                throw new ArgumentException("Payment type is required");

            payment.UpdatedAt = DateTime.UtcNow;

            _paymentRepository.Update(payment);
        }

        public void Delete(int id)
        {
            // Business logic: prevent deletion of payments older than 30 days
            var payment = _paymentRepository.GetAll().FirstOrDefault(p => p.PaymentId == id);
            if (payment != null && (DateTime.UtcNow - payment.PaymentDate).TotalDays > 30)
                throw new ArgumentException("Cannot delete payments older than 30 days");

            _paymentRepository.Delete(id);
        }

        public decimal GetTotalPaidByLoan(int loanId)
        {
            return _paymentRepository.GetTotalPaidByLoan(loanId);
        }

        public decimal GetTotalPaidByCustomer(int customerId)
        {
            var payments = _paymentRepository.GetByCustomer(customerId);
            return payments.Where(p => p.Status == "Paid").Sum(p => p.Amount);
        }

        public List<Payment> GetOverduePayments(DateTime asOfDate)
        {
            var allPayments = _paymentRepository.GetAll();
            return allPayments.Where(p => p.DueDate < asOfDate && p.Status != "Paid").ToList();
        }

        public List<Payment> GetPaymentsByDateRange(DateTime startDate, DateTime endDate)
        {
            var allPayments = _paymentRepository.GetAll();
            return allPayments.Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate).ToList();
        }

        public void MarkPaymentAsLate(int paymentId)
        {
            var payment = _paymentRepository.GetAll().FirstOrDefault(p => p.PaymentId == paymentId);
            if (payment == null)
                throw new ArgumentException("Payment not found");

            if (payment.Status == "Paid")
                throw new ArgumentException("Cannot mark paid payment as late");

            payment.Status = "Late";
            _paymentRepository.Update(payment);
        }

        public void ProcessBulkPayments(List<Payment> payments, int collectedByEmpId)
        {
            // Validate employee
            var employee = _employeeRepository.GetById(collectedByEmpId);
            if (employee == null)
                throw new ArgumentException("Invalid employee ID");

            foreach (var payment in payments)
            {
                payment.CollectedByEmpId = collectedByEmpId;
                payment.PaymentDate = DateTime.UtcNow;
                payment.Status = "Paid";
                payment.CreatedAt = DateTime.UtcNow;

                Create(payment);
            }
        }

        public void ProcessPayment(int paymentId, int processedByEmpId)
        {
            var payment = GetById(paymentId);
            if (payment == null)
                throw new ArgumentException("Payment not found");

            // Update processed by
            payment.CollectedByEmpId = processedByEmpId;
            payment.Status = "Processed";
            payment.UpdatedAt = DateTime.UtcNow;

            Update(payment);
        }

        public decimal GetMonthlyPaymentCollection(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var payments = GetPaymentsByDateRange(startDate, endDate);
            return payments.Where(p => p.Status == "Paid").Sum(p => p.Amount);
        }

        public List<string> GetPaymentTypes()
        {
            return new List<string> { "Cash", "Bank Transfer", "Cheque", "Online" };
        }

        public object GetPaymentStats()
        {
            var payments = GetAll();
            return new
            {
                TotalPayments = payments.Count,
                PaidPayments = payments.Count(p => p.Status == "Paid"),
                PendingPayments = payments.Count(p => p.Status == "Pending"),
                OverduePayments = payments.Count(p => p.Status == "Overdue"),
                TotalAmount = payments.Where(p => p.Status == "Paid").Sum(p => p.Amount)
            };
        }

        public decimal GetMonthlyCollections(int year, int month)
        {
            return GetMonthlyPaymentCollection(year, month);
        }
    }
}
