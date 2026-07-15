namespace SmartCabRoster.Models;

public class Attendance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public int? CabId { get; set; }
    public int? DriverId { get; set; }
    public string Status { get; set; } = "Present"; // Present, Absent, Late
    public DateTime? PickupTime { get; set; }
    public string? Remarks { get; set; }
    
    // Navigation (loaded separately)
    public Employee? Employee { get; set; }
}
