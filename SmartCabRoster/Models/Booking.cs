namespace SmartCabRoster.Models;

public class Booking
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime BookingDate { get; set; }
    public string PickupAddress { get; set; } = string.Empty;
    public double PickupLatitude { get; set; }
    public double PickupLongitude { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed
    public DateTime CreatedAt { get; set; }
    
    // Navigation (loaded separately)
    public Employee? Employee { get; set; }
}
