namespace _9Seven_CNPM.Models.Dtos
{
    // Employee DTOs
    public class CreateEmployeeRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }
    }

    public class UpdateEmployeeRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Position { get; set; }
        public decimal? Salary { get; set; }
    }

    public class EmployeeResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    // Shift DTOs
    public class AssignShiftRequest
    {
        public int EmployeeId { get; set; }
        public string ShiftType { get; set; } = string.Empty; // "Morning", "Afternoon", "Evening"
        public DateTime Date { get; set; }
    }

    public class UpdateShiftRequest
    {
        public string? ShiftType { get; set; }
        public DateTime? Date { get; set; }
    }

    public class ShiftAssignmentResponse
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string ShiftType { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class EmployeeShiftsResponse
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public List<ShiftAssignmentResponse> Shifts { get; set; } = new();
    }
}
