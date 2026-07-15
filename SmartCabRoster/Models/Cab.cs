namespace SmartCabRoster.Models;

public class Cab
{
    public int Id { get; set; }
    public string CabNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Status { get; set; } = "Available"; // Available, Maintenance, InUse
    public string Model { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
