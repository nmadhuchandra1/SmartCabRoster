namespace SmartCabRoster.Models;

public class Assignment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int CabId { get; set; }
    public int DriverId { get; set; }
    public DateTime PickupTime { get; set; }
    public int PickupOrder { get; set; }
    public double EstimatedDistance { get; set; } // in km
    public DateTime RouteDate { get; set; }
    public string Status { get; set; } = "Assigned"; // Assigned, InProgress, Completed
    
    // Navigation (loaded separately)
    public Booking? Booking { get; set; }
    public Cab? Cab { get; set; }
    public Driver? Driver { get; set; }
}
