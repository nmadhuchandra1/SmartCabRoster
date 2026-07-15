namespace SmartCabRoster.Models;

public class RouteDetails
{
    public int CabId { get; set; }
    public string CabNumber { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string DriverPhone { get; set; } = string.Empty;
    public double TotalDistance { get; set; }
    public double EstimatedDuration { get; set; }
    public List<RouteStop> Stops { get; set; } = new();
}

public class RouteStop
{
    public int Order { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeePhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime EstimatedPickupTime { get; set; }
}

public class RouteOptimizationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int CabsUsed { get; set; }
    public double TotalDistance { get; set; }
    public double EstimatedTimeHours { get; set; }
    public int EmployeesGrouped { get; set; }
    public List<CabAssignment> Assignments { get; set; } = new();
}

public class CabAssignment
{
    public int CabId { get; set; }
    public string CabNumber { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public double Distance { get; set; }
    public List<int> EmployeeIds { get; set; } = new();
}

public class EmployeeCluster
{
    public int ClusterId { get; set; }
    public List<Booking> Bookings { get; set; } = new();
    public double CentroidLatitude { get; set; }
    public double CentroidLongitude { get; set; }
}
