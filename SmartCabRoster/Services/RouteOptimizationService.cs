using SmartCabRoster.Models;
using SmartCabRoster.Services.Data;
using SmartCabRoster.Services.AI;

namespace SmartCabRoster.Services;

public interface IRouteOptimizationService
{
    Task<RouteOptimizationResult> OptimizeRoutesAsync(List<Booking> bookings, List<Cab> cabs, List<Driver> drivers, DateTime date);
    Task<List<RouteDetails>> GetRouteDetailsByDateAsync(DateTime date);
    Task<RouteDetails?> GetRouteDetailsByDriverAsync(int driverId, DateTime date);
    Task<bool> PublishRoutesAsync(DateTime date);
}

public class RouteOptimizationService : IRouteOptimizationService
{
    private readonly ICsvDataService<Assignment> _assignmentService;
    private readonly IClusteringService _clusteringService;
    private readonly IBookingService _bookingService;
    private readonly ICabService _cabService;
    private readonly IDriverService _driverService;
    private readonly IEmployeeService _employeeService;
    private readonly IConfiguration _configuration;

    public RouteOptimizationService(
        ICsvDataService<Assignment> assignmentService,
        IClusteringService clusteringService,
        IBookingService bookingService,
        ICabService cabService,
        IDriverService driverService,
        IEmployeeService employeeService,
        IConfiguration configuration)
    {
        _assignmentService = assignmentService;
        _clusteringService = clusteringService;
        _bookingService = bookingService;
        _cabService = cabService;
        _driverService = driverService;
        _employeeService = employeeService;
        _configuration = configuration;
    }

    public async Task<RouteOptimizationResult> OptimizeRoutesAsync(List<Booking> bookings, List<Cab> cabs, List<Driver> drivers, DateTime date)
    {
        var result = new RouteOptimizationResult();

        try
        {
            if (bookings.Count == 0)
            {
                result.Success = false;
                result.Message = "No bookings to optimize.";
                return result;
            }

            if (cabs.Count == 0)
            {
                result.Success = false;
                result.Message = "No cabs available.";
                return result;
            }

            if (drivers.Count == 0)
            {
                result.Success = false;
                result.Message = "No drivers available.";
                return result;
            }

            // Get office location from config
            var officeLat = double.Parse(_configuration["AppSettings:OfficeLocation:Latitude"] ?? "12.9352");
            var officeLon = double.Parse(_configuration["AppSettings:OfficeLocation:Longitude"] ?? "77.6245");

            // Step 1: Cluster employees by location
            var numberOfClusters = Math.Min(cabs.Count, bookings.Count);
            var clusters = await _clusteringService.ClusterEmployeesByLocationAsync(bookings, numberOfClusters);

            // Step 2: Sort clusters by size and allocate cabs
            var sortedClusters = clusters.OrderByDescending(c => c.Bookings.Count).ToList();
            var availableCabs = new Queue<Cab>(cabs.OrderByDescending(c => c.Capacity));
            var availableDrivers = new Queue<Driver>(drivers);

            double totalDistance = 0;
            int assignmentId = (await _assignmentService.ReadAllAsync("assignments.csv")).Count + 1;

            // Step 3: For each cluster, assign cab, driver, and optimize route
            foreach (var cluster in sortedClusters)
            {
                if (availableCabs.Count == 0 || availableDrivers.Count == 0)
                    break;

                var cab = availableCabs.Dequeue();
                var driver = availableDrivers.Dequeue();

                // Limit bookings to cab capacity
                var clusterBookings = cluster.Bookings.Take(cab.Capacity).ToList();

                // Optimize pickup order
                var orderedBookings = await _clusteringService.OptimizePickupOrderAsync(clusterBookings, officeLat, officeLon);

                // Calculate route distance
                double routeDistance = 0;
                double currentLat = officeLat;
                double currentLon = officeLon;

                var startTime = DateTime.Parse(_configuration["AppSettings:DefaultStartTime"] ?? "08:00:00");
                var pickupDuration = int.Parse(_configuration["AppSettings:AveragePickupDuration"] ?? "10");
                var currentTime = new DateTime(date.Year, date.Month, date.Day, startTime.Hour, startTime.Minute, 0);

                // Create assignments
                for (int i = 0; i < orderedBookings.Count; i++)
                {
                    var booking = orderedBookings[i];
                    var distance = _clusteringService.CalculateDistance(
                        currentLat, currentLon,
                        booking.PickupLatitude, booking.PickupLongitude
                    );

                    routeDistance += distance;
                    currentLat = booking.PickupLatitude;
                    currentLon = booking.PickupLongitude;

                    // Estimate time (assuming 30 km/h average speed)
                    var travelMinutes = (int)(distance / 30.0 * 60);
                    currentTime = currentTime.AddMinutes(travelMinutes);

                    var assignment = new Assignment
                    {
                        Id = assignmentId++,
                        BookingId = booking.Id,
                        CabId = cab.Id,
                        DriverId = driver.Id,
                        PickupTime = currentTime,
                        PickupOrder = i + 1,
                        EstimatedDistance = routeDistance,
                        RouteDate = date,
                        Status = "Assigned"
                    };

                    await _assignmentService.AddAsync("assignments.csv", assignment);

                    // Update booking status
                    booking.Status = "Confirmed";
                    await _bookingService.UpdateBookingAsync(booking);

                    currentTime = currentTime.AddMinutes(pickupDuration);
                }

                totalDistance += routeDistance;

                result.Assignments.Add(new CabAssignment
                {
                    CabId = cab.Id,
                    CabNumber = cab.CabNumber,
                    DriverId = driver.Id,
                    DriverName = driver.Name,
                    EmployeeCount = orderedBookings.Count,
                    Distance = routeDistance,
                    EmployeeIds = orderedBookings.Select(b => b.EmployeeId).ToList()
                });
            }

            result.Success = true;
            result.Message = "Routes optimized successfully!";
            result.CabsUsed = result.Assignments.Count;
            result.TotalDistance = Math.Round(totalDistance, 2);
            result.EstimatedTimeHours = Math.Round(totalDistance / 30.0, 2); // 30 km/h average
            result.EmployeesGrouped = result.Assignments.Sum(a => a.EmployeeCount);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Error during optimization: {ex.Message}";
        }

        return result;
    }

    public async Task<List<RouteDetails>> GetRouteDetailsByDateAsync(DateTime date)
    {
        var assignments = await _assignmentService.ReadAllAsync("assignments.csv");
        var dateAssignments = assignments.Where(a => a.RouteDate.Date == date.Date).ToList();

        var routeDetailsList = new List<RouteDetails>();
        var groupedByCab = dateAssignments.GroupBy(a => a.CabId);

        foreach (var group in groupedByCab)
        {
            var firstAssignment = group.First();
            var cab = await _cabService.GetCabByIdAsync(firstAssignment.CabId);
            var driver = await _driverService.GetDriverByIdAsync(firstAssignment.DriverId);

            if (cab == null || driver == null) continue;

            var stops = new List<RouteStop>();
            foreach (var assignment in group.OrderBy(a => a.PickupOrder))
            {
                var booking = await _bookingService.GetBookingByIdAsync(assignment.BookingId);
                if (booking?.Employee == null) continue;

                stops.Add(new RouteStop
                {
                    Order = assignment.PickupOrder,
                    EmployeeId = booking.EmployeeId,
                    EmployeeName = booking.Employee.Name,
                    EmployeePhone = booking.Employee.Phone,
                    Address = booking.PickupAddress,
                    Latitude = booking.PickupLatitude,
                    Longitude = booking.PickupLongitude,
                    EstimatedPickupTime = assignment.PickupTime
                });
            }

            routeDetailsList.Add(new RouteDetails
            {
                CabId = cab.Id,
                CabNumber = cab.CabNumber,
                DriverId = driver.Id,
                DriverName = driver.Name,
                DriverPhone = driver.Phone,
                TotalDistance = group.Max(a => a.EstimatedDistance),
                EstimatedDuration = stops.Count * 10, // Simple estimation
                Stops = stops
            });
        }

        return routeDetailsList;
    }

    public async Task<RouteDetails?> GetRouteDetailsByDriverAsync(int driverId, DateTime date)
    {
        var routes = await GetRouteDetailsByDateAsync(date);
        return routes.FirstOrDefault(r => r.DriverId == driverId);
    }

    public async Task<bool> PublishRoutesAsync(DateTime date)
    {
        // In a real app, this might send notifications
        // For demo, just ensure all assignments are marked as "Assigned"
        var assignments = await _assignmentService.ReadAllAsync("assignments.csv");
        var dateAssignments = assignments.Where(a => a.RouteDate.Date == date.Date).ToList();

        foreach (var assignment in dateAssignments)
        {
            if (assignment.Status != "Assigned")
            {
                assignment.Status = "Assigned";
                await _assignmentService.UpdateAsync("assignments.csv", assignment, a => a.Id == assignment.Id);
            }
        }

        return true;
    }
}
