using _9Seven_CNPM.Models;
using _9Seven_CNPM.Models.Dtos;
using _9Seven_CNPM.Services;
using Microsoft.AspNetCore.Mvc;

namespace _9Seven_CNPM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftController : ControllerBase
    {
        private readonly IShiftService _shiftService;
        private readonly IEmployeeService _employeeService;

        public ShiftController(IShiftService shiftService, IEmployeeService employeeService)
        {
            _shiftService = shiftService;
            _employeeService = employeeService;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignShift([FromBody] AssignShiftRequest request)
        {
            try
            {
                var shift = await _shiftService.AssignShiftAsync(request);
                var response = MapToResponse(shift);
                return CreatedAtAction(nameof(GetShift), new { id = shift.Id },
                    new { success = true, data = response, message = "Shift assigned successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetShift(int id)
        {
            var shift = await _shiftService.GetShiftAsync(id);

            if (shift == null)
                return NotFound(new { success = false, message = "Shift not found" });

            var response = MapToResponse(shift);
            return Ok(new { success = true, data = response });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShifts()
        {
            var shifts = await _shiftService.GetAllShiftsAsync();
            var responses = shifts.Select(MapToResponse).ToList();
            return Ok(new { success = true, data = responses, count = responses.Count });
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetEmployeeShifts(int employeeId)
        {
            var employee = await _employeeService.GetEmployeeAsync(employeeId);

            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            var shifts = await _shiftService.GetEmployeeShiftsAsync(employeeId);
            var responses = shifts.Select(MapToResponse).ToList();

            var employeeShifts = new EmployeeShiftsResponse
            {
                EmployeeId = employee.Id,
                EmployeeName = employee.Name,
                Shifts = responses
            };

            return Ok(new { success = true, data = employeeShifts, count = responses.Count });
        }

        [HttpGet("date/{date}")]
        public async Task<IActionResult> GetShiftsByDate(string date)
        {
            if (!DateTime.TryParse(date, out var parsedDate))
                return BadRequest(new { success = false, message = "Invalid date format. Use YYYY-MM-DD" });

            var shifts = await _shiftService.GetShiftsByDateAsync(parsedDate);
            var responses = shifts.Select(MapToResponse).ToList();

            var groupedByShift = responses
                .GroupBy(s => s.ShiftType)
                .Select(g => new
                {
                    shift = g.Key,
                    employees = g.ToList()
                })
                .ToList();

            return Ok(new { success = true, data = groupedByShift, count = responses.Count });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] UpdateShiftRequest request)
        {
            try
            {
                var shift = await _shiftService.UpdateShiftAsync(id, request);

                if (shift == null)
                    return NotFound(new { success = false, message = "Shift not found" });

                var response = MapToResponse(shift);
                return Ok(new { success = true, data = response, message = "Shift updated successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var success = await _shiftService.DeleteShiftAsync(id);

            if (!success)
                return NotFound(new { success = false, message = "Shift not found" });

            return Ok(new { success = true, message = "Shift deleted successfully" });
        }

        private static ShiftAssignmentResponse MapToResponse(ShiftAssignment shift)
        {
            return new ShiftAssignmentResponse
            {
                Id = shift.Id,
                EmployeeId = shift.EmployeeId,
                EmployeeName = shift.Employee?.Name ?? "Unknown",
                ShiftType = shift.ShiftType.ToString(),
                Date = shift.Date,
                CreatedDate = shift.CreatedDate
            };
        }
    }
}
