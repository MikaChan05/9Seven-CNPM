namespace _9Seven_CNPM.Models
{
    public enum ShiftType
    {
        Morning,    // Sáng
        Afternoon,  // Chiều
        Evening     // Tối
    }

    public class ShiftAssignment
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public ShiftType ShiftType { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
    }
}
