using _9Seven_CNPM.Models;
using _9Seven_CNPM.Models.Dtos;

namespace _9Seven_CNPM.Services
{
    public interface IShiftService
    {
        Task<ShiftAssignment> AssignShiftAsync(AssignShiftRequest request);
        Task<ShiftAssignment?> GetShiftAsync(int id);
        Task<IEnumerable<ShiftAssignment>> GetEmployeeShiftsAsync(int employeeId);
        Task<IEnumerable<ShiftAssignment>> GetShiftsByDateAsync(DateTime date);
        Task<ShiftAssignment?> UpdateShiftAsync(int id, UpdateShiftRequest request);
        Task<bool> DeleteShiftAsync(int id);
        Task<IEnumerable<ShiftAssignment>> GetAllShiftsAsync();
    }

    public class ShiftService : IShiftService
    {
        private static List<ShiftAssignment> _shifts = new();
        private static int _nextId = 1;
        private readonly IEmployeeService _employeeService;

        public ShiftService(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<ShiftAssignment> AssignShiftAsync(AssignShiftRequest request)
        {
            if (request.EmployeeId <= 0)
                throw new ArgumentException("Valid employee ID is required");

            var employee = await _employeeService.GetEmployeeAsync(request.EmployeeId);
            if (employee == null)
                throw new ArgumentException("Employee not found");

            if (!Enum.TryParse<ShiftType>(request.ShiftType, true, out var shiftType))
                throw new ArgumentException("Invalid shift type. Use: Morning, Afternoon, or Evening");

            if (request.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("Cannot assign shifts to past dates");

            // Check if employee already has a shift on this date
            var existingShift = _shifts.FirstOrDefault(s =>
                s.EmployeeId == request.EmployeeId && s.Date.Date == request.Date.Date);

            if (existingShift != null)
                throw new ArgumentException("Employee already has a shift assigned for this date");

            var shift = new ShiftAssignment
            {
                Id = _nextId++,
                EmployeeId = request.EmployeeId,
                Employee = employee,
                ShiftType = shiftType,
                Date = request.Date,
                CreatedDate = DateTime.UtcNow
            };

            _shifts.Add(shift);
            return shift;
        }

        public Task<ShiftAssignment?> GetShiftAsync(int id)
        {
            var shift = _shifts.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(shift);
        }

        public Task<IEnumerable<ShiftAssignment>> GetEmployeeShiftsAsync(int employeeId)
        {
            var shifts = _shifts
                .Where(s => s.EmployeeId == employeeId)
                .OrderBy(s => s.Date)
                .ToList();

            return Task.FromResult((IEnumerable<ShiftAssignment>)shifts);
        }

        public Task<IEnumerable<ShiftAssignment>> GetShiftsByDateAsync(DateTime date)
        {
            var shifts = _shifts
                .Where(s => s.Date.Date == date.Date)
                .OrderBy(s => s.ShiftType)
                .ToList();

            return Task.FromResult((IEnumerable<ShiftAssignment>)shifts);
        }

        public Task<ShiftAssignment?> UpdateShiftAsync(int id, UpdateShiftRequest request)
        {
            var shift = _shifts.FirstOrDefault(s => s.Id == id);
            if (shift == null)
                return Task.FromResult<ShiftAssignment?>(null);

            if (!string.IsNullOrWhiteSpace(request.ShiftType))
            {
                if (!Enum.TryParse<ShiftType>(request.ShiftType, true, out var shiftType))
                    throw new ArgumentException("Invalid shift type");

                shift.ShiftType = shiftType;
            }

            if (request.Date.HasValue)
            {
                if (request.Date.Value < DateTime.UtcNow.Date)
                    throw new ArgumentException("Cannot assign shifts to past dates");

                var existingShift = _shifts.FirstOrDefault(s =>
                    s.EmployeeId == shift.EmployeeId && s.Date.Date == request.Date.Value.Date && s.Id != id);

                if (existingShift != null)
                    throw new ArgumentException("Employee already has a shift assigned for this date");

                shift.Date = request.Date.Value;
            }

            shift.UpdatedDate = DateTime.UtcNow;
            return Task.FromResult((ShiftAssignment?)shift);
        }

        public Task<bool> DeleteShiftAsync(int id)
        {
            var shift = _shifts.FirstOrDefault(s => s.Id == id);
            if (shift == null)
                return Task.FromResult(false);

            _shifts.Remove(shift);
            return Task.FromResult(true);
        }

        public Task<IEnumerable<ShiftAssignment>> GetAllShiftsAsync()
        {
            var shifts = _shifts.OrderByDescending(s => s.Date).ToList();
            return Task.FromResult((IEnumerable<ShiftAssignment>)shifts);
        }
    }
}
