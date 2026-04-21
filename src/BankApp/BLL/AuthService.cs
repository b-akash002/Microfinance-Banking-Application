using BankApp.BankDAL;
using BankApp.Models;
using System.Security.Cryptography;
using System.Text;

namespace BankApp.BLL
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService(DatabaseHelper db)
        {
            _userRepository = new UserRepository(db);
        }

        public Employee? ValidateUser(string username, string password)
        {
            var employee = _userRepository.GetByUsername(username);
            if (employee == null)
                return null;

            // Verify password hash
            if (!VerifyPassword(password, employee.PasswordHash))
                return null;

            return employee;
        }

        public void RegisterEmployee(Employee employee, string plainPassword)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(employee.Name))
                throw new ArgumentException("Employee name is required");

            if (string.IsNullOrWhiteSpace(employee.Username))
                throw new ArgumentException("Username is required");

            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Password is required");

            if (plainPassword.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters long");

            // Check if username already exists
            if (_userRepository.UsernameExists(employee.Username))
                throw new ArgumentException("Username already exists");

            // Hash the password
            employee.PasswordHash = HashPassword(plainPassword);

            // Set default values
            employee.IsActive = true;
            employee.CreatedAt = DateTime.UtcNow;
            employee.UpdatedAt = DateTime.UtcNow;

            _userRepository.CreateEmployee(employee);
        }

        public Employee? GetByUsername(string username)
        {
            return _userRepository.GetByUsername(username);
        }

        public List<Employee> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }

        public void UpdateEmployee(Employee employee)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(employee.Name))
                throw new ArgumentException("Employee name is required");

            if (string.IsNullOrWhiteSpace(employee.Username))
                throw new ArgumentException("Username is required");

            // Check if username already exists (excluding current employee)
            if (_userRepository.UsernameExists(employee.Username, employee.EmployeeId))
                throw new ArgumentException("Username already exists");

            employee.UpdatedAt = DateTime.UtcNow;

            _userRepository.UpdateEmployee(employee);
        }

        public void ChangePassword(int employeeId, string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                throw new ArgumentException("New password must be at least 6 characters long");

            // Get employee
            var employee = _userRepository.GetAllUsers().FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            // Verify current password
            if (!VerifyPassword(currentPassword, employee.PasswordHash))
                throw new ArgumentException("Current password is incorrect");

            // Hash new password
            var newPasswordHash = HashPassword(newPassword);

            _userRepository.ChangePassword(employeeId, newPasswordHash);
        }

        public void DeactivateEmployee(int employeeId)
        {
            var employee = _userRepository.GetAllUsers().FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            employee.IsActive = false;
            employee.UpdatedAt = DateTime.UtcNow;

            _userRepository.UpdateEmployee(employee);
        }

        public void ActivateEmployee(int employeeId)
        {
            var employee = _userRepository.GetAllUsers().FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            employee.IsActive = true;
            employee.UpdatedAt = DateTime.UtcNow;

            _userRepository.UpdateEmployee(employee);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            // Convert to HEX format to match database
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash.ToLower();
        }
    }
}

