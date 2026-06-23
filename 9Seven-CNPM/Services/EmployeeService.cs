using _9Seven_CNPM.Models;
using _9Seven_CNPM.Models.Dtos;

namespace _9Seven_CNPM.Services
{
    public interface IEmployeeService
    {
        Task<Employee> CreateEmployeeAsync(CreateEmployeeRequest request);
        Task<Employee?> GetEmployeeAsync(int id);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee?> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request);
        Task<bool> DeleteEmployeeAsync(int id);
    }

    public class EmployeeService : IEmployeeService
    {
        private static List<Employee> _employees = new();
        private static int _nextId = 1;

        public Task<Employee> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Employee name is required");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required");

            if (string.IsNullOrWhiteSpace(request.Phone))
                throw new ArgumentException("Phone number is required");

            if (request.Salary < 0)
                throw new ArgumentException("Salary cannot be negative");

            var employee = new Employee
            {
                Id = _nextId++,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Position = request.Position,
                Salary = request.Salary,
                StartDate = request.StartDate,
                CreatedDate = DateTime.UtcNow
            };

            _employees.Add(employee);
            return Task.FromResult(employee);
        }

        public Task<Employee?> GetEmployeeAsync(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(employee);
        }

        public Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            var employees = _employees.OrderByDescending(e => e.CreatedDate).ToList();
            return Task.FromResult((IEnumerable<Employee>)employees);
        }

        public Task<Employee?> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return Task.FromResult<Employee?>(null);

            if (!string.IsNullOrWhiteSpace(request.Name))
                employee.Name = request.Name;

            if (!string.IsNullOrWhiteSpace(request.Email))
                employee.Email = request.Email;

            if (!string.IsNullOrWhiteSpace(request.Phone))
                employee.Phone = request.Phone;

            if (!string.IsNullOrWhiteSpace(request.Position))
                employee.Position = request.Position;

            if (request.Salary.HasValue && request.Salary.Value >= 0)
                employee.Salary = request.Salary.Value;

            employee.UpdatedDate = DateTime.UtcNow;
            return Task.FromResult((Employee?)employee);
        }

        public Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return Task.FromResult(false);

            _employees.Remove(employee);
            return Task.FromResult(true);
        }
    }
}
