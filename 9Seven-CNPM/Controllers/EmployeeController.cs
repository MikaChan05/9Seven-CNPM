using _9Seven_CNPM.Models.Dtos;
using _9Seven_CNPM.Services;
using Microsoft.AspNetCore.Mvc;

namespace _9Seven_CNPM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {
            try
            {
                var employee = await _employeeService.CreateEmployeeAsync(request);
                var response = MapToResponse(employee);
                return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id },
                    new { success = true, data = response, message = "Employee created successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _employeeService.GetEmployeeAsync(id);

            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            var response = MapToResponse(employee);
            return Ok(new { success = true, data = response });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var responses = employees.Select(MapToResponse).ToList();
            return Ok(new { success = true, data = responses, count = responses.Count });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeRequest request)
        {
            try
            {
                var employee = await _employeeService.UpdateEmployeeAsync(id, request);

                if (employee == null)
                    return NotFound(new { success = false, message = "Employee not found" });

                var response = MapToResponse(employee);
                return Ok(new { success = true, data = response, message = "Employee updated successfully" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var success = await _employeeService.DeleteEmployeeAsync(id);

            if (!success)
                return NotFound(new { success = false, message = "Employee not found" });

            return Ok(new { success = true, message = "Employee deleted successfully" });
        }

        private static EmployeeResponse MapToResponse(Models.Employee employee)
        {
            return new EmployeeResponse
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Position = employee.Position,
                Salary = employee.Salary,
                StartDate = employee.StartDate,
                CreatedDate = employee.CreatedDate,
                UpdatedDate = employee.UpdatedDate
            };
        }
    }
}
