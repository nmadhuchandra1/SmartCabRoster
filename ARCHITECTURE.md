# SmartCabRoster - System Architecture

## Technology Stack
- **Framework**: Blazor Server (.NET 8.0)
- **Data Storage**: CSV Files
- **AI Integration**: OpenAI API (with fallback heuristic)
- **Geospatial**: NetTopologySuite
- **Excel Processing**: EPPlus/ClosedXML
- **UI**: Bootstrap 5

---

## 1. SCREENS ARCHITECTURE

### 1.1 Common Layout
```
+----------------------------------------------------------+
|  [Logo] SmartCabRoster    [Home] [Role Switcher] [Help] |
+----------------------------------------------------------+
|                                                           |
|                    Page Content Area                      |
|                                                           |
+----------------------------------------------------------+
```

### 1.2 EMPLOYEE SCREENS

#### 1.2.1 Employee Dashboard (`/employee`)
**Purpose**: Book cab and view assignment

**Layout**:
```
+----------------------------------------------------------+
| Welcome, [Employee Name]                    [Profile]    |
+----------------------------------------------------------+
| 
| [Book Cab for Tomorrow]
| 
| +------------------------------------------------------+
| | Your Booking Status                                   |
| | Date: [Tomorrow's Date]                              |
| | Pickup Location: [Address]                           |
| | Status: [Pending / Confirmed / Cancelled]            |
| +------------------------------------------------------+
| 
| [Book New Cab] [Cancel Booking]
| 
+----------------------------------------------------------+
| Your Cab Assignment (if confirmed)                       |
+----------------------------------------------------------+
| Cab Number:     [KA-01-AB-1234]                         |
| Driver:         [John Doe - 9876543210]                 |
| Pickup Time:    [8:15 AM]                               |
| Pickup Order:   [3rd Stop]                              |
| Total Stops:    [5]                                     |
+----------------------------------------------------------+
```

**Components**:
- Booking form (Date, Pickup Location)
- Assignment card
- Status indicators

---

#### 1.2.2 Book Cab Page (`/employee/book`)
**Purpose**: Create new booking

**Layout**:
```
+----------------------------------------------------------+
| Book Cab for Tomorrow                                    |
+----------------------------------------------------------+
| 
| Travel Date: [Tomorrow - Non-editable]
| 
| Pickup Location:
| Street Address: [___________________________________]
| Landmark:       [___________________________________]
| Pin Code:       [______]
| 
| Or Select from your saved locations:
| [🏠 Home] [📍 Location 1] [+ Add New]
| 
| Latitude:  [Auto-filled]
| Longitude: [Auto-filled]
| 
| [Submit Booking] [Cancel]
| 
+----------------------------------------------------------+
```

---

### 1.3 DRIVER SCREENS

#### 1.3.1 Driver Dashboard (`/driver`)
**Purpose**: View daily assignments and route

**Layout**:
```
+----------------------------------------------------------+
| Welcome, Driver [Name]                                   |
+----------------------------------------------------------+
| Today's Assignment - [Date]                              |
+----------------------------------------------------------+
| 
| Assigned Cab: [KA-01-AB-1234]
| Total Pickups: [5 Employees]
| Route Distance: [12.5 km]
| Estimated Duration: [45 mins]
| 
| +------------------------------------------------------+
| | Pickup Route (in order)                               |
| +------------------------------------------------------+
| | 1. [8:00 AM] - Raj Kumar                             |
| |    📍 123 MG Road, Bangalore - 560001                |
| |    📞 9876543210                                      |
| +------------------------------------------------------+
| | 2. [8:15 AM] - Priya Sharma                          |
| |    📍 456 Residency Road, Bangalore - 560025         |
| |    📞 9876543211                                      |
| +------------------------------------------------------+
| | 3. [8:25 AM] - Amit Patel                            |
| |    📍 789 Indiranagar, Bangalore - 560038            |
| |    📞 9876543212                                      |
| +------------------------------------------------------+
| | [View on Map]                                         |
| +------------------------------------------------------+
| 
| [Start Route] [Mark Complete]
| 
+----------------------------------------------------------+
```

**Components**:
- Assignment summary card
- Pickup sequence list
- Map visualization (simple)
- Navigation buttons

---

### 1.4 ADMIN SCREENS

#### 1.4.1 Admin Dashboard (`/admin`)
**Purpose**: Overview and quick actions

**Layout**:
```
+----------------------------------------------------------+
| Admin Dashboard                              [Date Picker]
+----------------------------------------------------------+
| 
| +---------------+  +---------------+  +---------------+
| | 📊 Statistics |  | 🚗 Cabs       |  | 👥 Drivers    |
| | Bookings: 45  |  | Total: 10     |  | Total: 12     |
| | Active: 42    |  | Available: 8  |  | Available: 10 |
| | Pending: 3    |  | In Use: 2     |  | On Duty: 2    |
| +---------------+  +---------------+  +---------------+
| 
| Quick Actions:
| [👥 Manage Employees] [🚗 Manage Cabs] [🚘 Manage Drivers]
| [📊 View Attendance] [🤖 Generate AI Route Plan]
| 
| Recent Activity:
| - 45 bookings received for tomorrow
| - Route optimization pending
| - Last sync: 2 mins ago
| 
+----------------------------------------------------------+
```

---

#### 1.4.2 Manage Employees (`/admin/employees`)
**Purpose**: View and upload employee data

**Layout**:
```
+----------------------------------------------------------+
| Employee Management                                       |
+----------------------------------------------------------+
| 
| [📤 Upload from Excel] [+ Add Employee] [🔍 Search___]
| 
| Excel Format: Download Template
| 
| +------------------------------------------------------+
| | ID | Name        | Email           | Phone      | Dept  | Home Address          |
| |----|-------------|-----------------|------------|-------|-----------------------|
| | 1  | Raj Kumar   | raj@company.com | 9876543210 | IT    | 123 MG Road, Blr     |
| | 2  | Priya Sharma| priya@co.com    | 9876543211 | HR    | 456 Residency Rd     |
| | 3  | Amit Patel  | amit@co.com     | 9876543212 | Sales | 789 Indiranagar      |
| +------------------------------------------------------+
| 
| Showing 1-10 of 150 employees [< 1 2 3 ... 15 >]
| 
+----------------------------------------------------------+
```

---

#### 1.4.3 Manage Cabs (`/admin/cabs`)
**Purpose**: Manage cab inventory

**Layout**:
```
+----------------------------------------------------------+
| Cab Management                                            |
+----------------------------------------------------------+
| 
| [+ Add Cab] [🔍 Search___]
| 
| +------------------------------------------------------+
| | Cab Number      | Capacity | Status      | Actions   |
| |-----------------|----------|-------------|-----------|
| | KA-01-AB-1234   | 6        | Available   | [Edit][Del]|
| | KA-01-AB-5678   | 4        | Available   | [Edit][Del]|
| | KA-01-CD-9012   | 7        | Maintenance | [Edit][Del]|
| +------------------------------------------------------+
| 
+----------------------------------------------------------+
```

---

#### 1.4.4 Manage Drivers (`/admin/drivers`)
**Purpose**: Manage driver pool

**Layout**:
```
+----------------------------------------------------------+
| Driver Management                                         |
+----------------------------------------------------------+
| 
| [+ Add Driver] [🔍 Search___]
| 
| +------------------------------------------------------+
| | Name        | License No  | Phone      | Status      | Actions   |
| |-------------|-------------|------------|-------------|-----------|
| | John Doe    | KA12345678  | 9876543210 | Available   | [Edit][Del]|
| | Mike Smith  | KA23456789  | 9876543211 | Available   | [Edit][Del]|
| | Sara Jones  | KA34567890  | 9876543212 | On Leave    | [Edit][Del]|
| +------------------------------------------------------+
| 
+----------------------------------------------------------+
```

---

#### 1.4.5 View Attendance (`/admin/attendance`)
**Purpose**: Track daily cab usage

**Layout**:
```
+----------------------------------------------------------+
| Attendance Report                        [Date: ______]  |
+----------------------------------------------------------+
| 
| [Export to Excel]
| 
| Summary: 42 employees used cab service today (out of 45 bookings)
| 
| +------------------------------------------------------+
| | Employee     | Cab Number    | Driver      | Status  |
| |--------------|---------------|-------------|---------|
| | Raj Kumar    | KA-01-AB-1234 | John Doe    | Picked  |
| | Priya Sharma | KA-01-AB-1234 | John Doe    | Picked  |
| | Amit Patel   | KA-01-AB-5678 | Mike Smith  | Picked  |
| | Neha Gupta   | KA-01-AB-5678 | Mike Smith  | Missed  |
| +------------------------------------------------------+
| 
| [< Previous Day] [Next Day >]
| 
+----------------------------------------------------------+
```

---

#### 1.4.6 AI Route Generation (`/admin/route-optimization`)
**Purpose**: Trigger and view AI optimization results

**Layout**:
```
+----------------------------------------------------------+
| AI Route Optimization                                     |
+----------------------------------------------------------+
| 
| Target Date: [Tomorrow] [Select Date]
| 
| Current Status:
| - Total Bookings: 45
| - Available Cabs: 8 (Total capacity: 48)
| - Available Drivers: 10
| 
| [🤖 Generate Optimized Routes]
| 
+----------------------------------------------------------+
| Optimization Results:                                     |
+----------------------------------------------------------+
| ✅ Successfully optimized!
| 
| Summary:
| - Cabs Used: 8 out of 8 available
| - Total Distance: 95.5 km
| - Estimated Time: 6 hours (total)
| - Employees Grouped: 45
| - Groups Created: 8
| 
| +------------------------------------------------------+
| | Cab Number    | Driver      | Employees | Distance   |
| |---------------|-------------|-----------|------------|
| | KA-01-AB-1234 | John Doe    | 6         | 12.5 km    |
| | KA-01-AB-5678 | Mike Smith  | 5         | 10.2 km    |
| | KA-01-CD-9012 | Sara Jones  | 6         | 15.8 km    |
| +------------------------------------------------------+
| 
| [View Detailed Routes] [Publish to Employees] [Re-optimize]
| 
+----------------------------------------------------------+
```

---

## 2. API / SERVICES ARCHITECTURE

### 2.1 Service Layer Structure

```
Services/
├── IEmployeeService.cs
├── EmployeeService.cs
├── IBookingService.cs
├── BookingService.cs
├── ICabService.cs
├── CabService.cs
├── IDriverService.cs
├── DriverService.cs
├── IAttendanceService.cs
├── AttendanceService.cs
├── AI/
│   ├── IRouteOptimizationService.cs
│   ├── RouteOptimizationService.cs
│   ├── IClusteringService.cs
│   └── ClusteringService.cs
└── Data/
    ├── ICsvDataService.cs
    └── CsvDataService.cs
```

### 2.2 Service Contracts

#### 2.2.1 IEmployeeService
```csharp
public interface IEmployeeService
{
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(int id);
    Task<Employee> AddEmployeeAsync(Employee employee);
    Task<Employee> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int id);
    Task<int> ImportFromExcelAsync(Stream fileStream);
    Task<List<Employee>> SearchEmployeesAsync(string searchTerm);
}
```

#### 2.2.2 IBookingService
```csharp
public interface IBookingService
{
    Task<List<Booking>> GetAllBookingsAsync(DateTime? date = null);
    Task<List<Booking>> GetBookingsByEmployeeAsync(int employeeId);
    Task<Booking?> GetBookingByIdAsync(int id);
    Task<Booking> CreateBookingAsync(Booking booking);
    Task<Booking> UpdateBookingAsync(Booking booking);
    Task<bool> CancelBookingAsync(int id);
    Task<List<Booking>> GetPendingBookingsAsync(DateTime date);
    Task<int> GetBookingCountAsync(DateTime date);
}
```

#### 2.2.3 ICabService
```csharp
public interface ICabService
{
    Task<List<Cab>> GetAllCabsAsync();
    Task<List<Cab>> GetAvailableCabsAsync(DateTime date);
    Task<Cab?> GetCabByIdAsync(int id);
    Task<Cab> AddCabAsync(Cab cab);
    Task<Cab> UpdateCabAsync(Cab cab);
    Task<bool> DeleteCabAsync(int id);
    Task<int> GetTotalCapacityAsync();
}
```

#### 2.2.4 IDriverService
```csharp
public interface IDriverService
{
    Task<List<Driver>> GetAllDriversAsync();
    Task<List<Driver>> GetAvailableDriversAsync(DateTime date);
    Task<Driver?> GetDriverByIdAsync(int id);
    Task<Driver> AddDriverAsync(Driver driver);
    Task<Driver> UpdateDriverAsync(Driver driver);
    Task<bool> DeleteDriverAsync(int id);
}
```

#### 2.2.5 IAttendanceService
```csharp
public interface IAttendanceService
{
    Task<List<Attendance>> GetAttendanceByDateAsync(DateTime date);
    Task<Attendance> MarkAttendanceAsync(Attendance attendance);
    Task<int> GetAttendanceCountAsync(DateTime date);
    Task<Stream> ExportToExcelAsync(DateTime date);
}
```

#### 2.2.6 IRouteOptimizationService
```csharp
public interface IRouteOptimizationService
{
    Task<RouteOptimizationResult> OptimizeRoutesAsync(
        List<Booking> bookings,
        List<Cab> cabs,
        List<Driver> drivers,
        DateTime date
    );
    
    Task<RouteDetails> GetRouteDetailsAsync(int assignmentId);
    Task<bool> PublishRoutesAsync(DateTime date);
}

public class RouteOptimizationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public int CabsUsed { get; set; }
    public double TotalDistance { get; set; }
    public double EstimatedTimeHours { get; set; }
    public int EmployeesGrouped { get; set; }
    public List<CabAssignment> Assignments { get; set; }
}
```

#### 2.2.7 IClusteringService
```csharp
public interface IClusteringService
{
    Task<List<EmployeeCluster>> ClusterEmployeesByLocationAsync(
        List<Booking> bookings,
        int numberOfClusters
    );
    
    double CalculateDistance(
        double lat1, double lon1,
        double lat2, double lon2
    );
    
    Task<List<Location>> OptimizePickupOrderAsync(
        List<Location> locations,
        Location startPoint
    );
}

public class EmployeeCluster
{
    public int ClusterId { get; set; }
    public List<Booking> Bookings { get; set; }
    public Location Centroid { get; set; }
}
```

#### 2.2.8 ICsvDataService
```csharp
public interface ICsvDataService<T> where T : class
{
    Task<List<T>> ReadAllAsync(string fileName);
    Task<T?> ReadByIdAsync(string fileName, int id);
    Task WriteAllAsync(string fileName, List<T> records);
    Task AddAsync(string fileName, T record);
    Task UpdateAsync(string fileName, T record, Func<T, bool> predicate);
    Task DeleteAsync(string fileName, Func<T, bool> predicate);
}
```

---

## 3. DATA ARCHITECTURE

### 3.1 CSV File Structure

```
Data/CSV/
├── employees.csv
├── cabs.csv
├── drivers.csv
├── bookings.csv
├── assignments.csv
└── attendance.csv
```

### 3.2 Data Models & CSV Schema

#### 3.2.1 employees.csv
```csv
Id,Name,Email,Phone,Department,HomeAddress,Latitude,Longitude,IsActive
1,Raj Kumar,raj.kumar@company.com,9876543210,IT,"123 MG Road, Bangalore - 560001",12.9716,77.5946,true
2,Priya Sharma,priya.sharma@company.com,9876543211,HR,"456 Residency Road, Bangalore - 560025",12.9779,77.6102,true
3,Amit Patel,amit.patel@company.com,9876543212,Sales,"789 Indiranagar, Bangalore - 560038",12.9784,77.6408,true
```

**C# Model**:
```csharp
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Department { get; set; }
    public string HomeAddress { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsActive { get; set; } = true;
}
```

---

#### 3.2.2 cabs.csv
```csv
Id,CabNumber,Capacity,Status,Model,IsActive
1,KA-01-AB-1234,6,Available,Toyota Innova,true
2,KA-01-AB-5678,4,Available,Maruti Ertiga,true
3,KA-01-CD-9012,7,Available,Mahindra Xylo,true
4,KA-01-CD-3456,6,Maintenance,Toyota Innova,true
```

**C# Model**:
```csharp
public class Cab
{
    public int Id { get; set; }
    public string CabNumber { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; } // Available, Maintenance, InUse
    public string Model { get; set; }
    public bool IsActive { get; set; } = true;
}
```

---

#### 3.2.3 drivers.csv
```csv
Id,Name,LicenseNumber,Phone,Email,Status,IsActive
1,John Doe,KA1234567890,9876543210,john.doe@company.com,Available,true
2,Mike Smith,KA2345678901,9876543211,mike.smith@company.com,Available,true
3,Sara Jones,KA3456789012,9876543212,sara.jones@company.com,OnLeave,false
```

**C# Model**:
```csharp
public class Driver
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LicenseNumber { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Status { get; set; } // Available, OnLeave, Assigned
    public bool IsActive { get; set; } = true;
}
```

---

#### 3.2.4 bookings.csv
```csv
Id,EmployeeId,BookingDate,PickupAddress,PickupLatitude,PickupLongitude,Status,CreatedAt
1,1,2026-07-15,"123 MG Road, Bangalore",12.9716,77.5946,Confirmed,2026-07-14T10:30:00
2,2,2026-07-15,"456 Residency Road, Bangalore",12.9779,77.6102,Confirmed,2026-07-14T11:00:00
3,3,2026-07-15,"789 Indiranagar, Bangalore",12.9784,77.6408,Pending,2026-07-14T14:30:00
```

**C# Model**:
```csharp
public class Booking
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime BookingDate { get; set; }
    public string PickupAddress { get; set; }
    public double PickupLatitude { get; set; }
    public double PickupLongitude { get; set; }
    public string Status { get; set; } // Pending, Confirmed, Cancelled, Completed
    public DateTime CreatedAt { get; set; }
    
    // Navigation (not in CSV)
    public Employee? Employee { get; set; }
}
```

---

#### 3.2.5 assignments.csv
```csv
Id,BookingId,CabId,DriverId,PickupTime,PickupOrder,EstimatedDistance,RouteDate,Status
1,1,1,1,2026-07-15T08:00:00,1,5.2,2026-07-15,Assigned
2,2,1,1,2026-07-15T08:15:00,2,3.8,2026-07-15,Assigned
3,4,1,1,2026-07-15T08:25:00,3,4.5,2026-07-15,Assigned
```

**C# Model**:
```csharp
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
    public string Status { get; set; } // Assigned, InProgress, Completed
    
    // Navigation (not in CSV)
    public Booking? Booking { get; set; }
    public Cab? Cab { get; set; }
    public Driver? Driver { get; set; }
}
```

---

#### 3.2.6 attendance.csv
```csv
Id,EmployeeId,Date,CabId,DriverId,Status,PickupTime,Remarks
1,1,2026-07-15,1,1,Present,2026-07-15T08:05:00,On time
2,2,2026-07-15,1,1,Present,2026-07-15T08:18:00,On time
3,3,2026-07-15,2,2,Absent,,Did not show up
```

**C# Model**:
```csharp
public class Attendance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public int? CabId { get; set; }
    public int? DriverId { get; set; }
    public string Status { get; set; } // Present, Absent, Late
    public DateTime? PickupTime { get; set; }
    public string? Remarks { get; set; }
    
    // Navigation (not in CSV)
    public Employee? Employee { get; set; }
}
```

---

### 3.3 Additional DTOs/Models

#### RouteDetails
```csharp
public class RouteDetails
{
    public int CabId { get; set; }
    public string CabNumber { get; set; }
    public int DriverId { get; set; }
    public string DriverName { get; set; }
    public string DriverPhone { get; set; }
    public double TotalDistance { get; set; }
    public double EstimatedDuration { get; set; }
    public List<RouteStop> Stops { get; set; }
}

public class RouteStop
{
    public int Order { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }
    public string EmployeePhone { get; set; }
    public string Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime EstimatedPickupTime { get; set; }
}
```

#### Location
```csharp
public class Location
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Address { get; set; }
}
```

---

## 4. SYSTEM WORKFLOW

### 4.1 Booking Workflow
```
Employee → Book Cab
    ↓
Booking Service → Create Booking (Status: Pending)
    ↓
Save to bookings.csv
    ↓
Confirmation shown to employee
```

### 4.2 Route Optimization Workflow
```
Admin → Trigger AI Route Generation
    ↓
Fetch all pending bookings for date
    ↓
Fetch available cabs and drivers
    ↓
AI Clustering Service:
    - Group employees by location proximity
    - Use K-means or DBSCAN clustering
    ↓
Allocation Service:
    - Assign clusters to cabs (respect capacity)
    - Assign drivers to cabs
    ↓
Route Optimization Service:
    - For each cab's cluster, optimize pickup order
    - Calculate pickup times
    - Estimate distances
    ↓
Save to assignments.csv
    ↓
Update booking status to "Confirmed"
    ↓
Display results to admin
    ↓
Publish → Employees & Drivers can now view assignments
```

### 4.3 Driver Route View Workflow
```
Driver → View Dashboard
    ↓
Assignment Service → Fetch assignments for driver and date
    ↓
Load related bookings, employees
    ↓
Order by PickupOrder
    ↓
Display route with employee details
```

### 4.4 Attendance Tracking Workflow
```
Driver → Mark pickup status (optional feature)
    OR
Admin → Manual entry
    ↓
Attendance Service → Create/Update attendance record
    ↓
Save to attendance.csv
    ↓
Admin can view attendance report
```

---

## 5. AI OPTIMIZATION ALGORITHM

### 5.1 Clustering Algorithm (Simplified K-means)
```
Input: List of employee pickup locations, Number of available cabs
Output: Clusters of employees

1. Set K = number of available cabs
2. Randomly select K initial centroids from employee locations
3. Repeat until convergence:
   a. Assign each employee to nearest centroid (Haversine distance)
   b. Recalculate centroid as mean of cluster locations
   c. Check if centroids moved significantly
4. Ensure no cluster exceeds cab capacity
   - If cluster too large, split it
   - If cluster too small, merge with nearest
5. Return clusters
```

### 5.2 Route Optimization (Nearest Neighbor TSP)
```
Input: List of pickup locations in a cluster, Start point (office/depot)
Output: Optimized pickup order

1. Current location = Start point
2. Remaining locations = All pickup locations
3. Route = []
4. While remaining locations not empty:
   a. Find nearest location to current location
   b. Add to route with estimated time
   c. Remove from remaining locations
   d. Update current location
5. Calculate total distance and time
6. Return optimized route
```

### 5.3 OpenAI Integration (Optional Enhancement)
```
Prompt to OpenAI:
"Given these employee locations [list], available cabs with capacities [list],
optimize the grouping and routing to minimize total travel distance and time.
Return JSON with cab assignments and pickup order."

Parse response and use as route plan.
```

---

## 6. COMPONENT HIERARCHY

### 6.1 Shared Components
```
Shared/
├── MainLayout.razor (Common layout)
├── NavMenu.razor (Navigation)
├── RoleSwitcher.razor (Demo role switching)
├── Components/
│   ├── BookingCard.razor
│   ├── AssignmentCard.razor
│   ├── CabList.razor
│   ├── DriverList.razor
│   ├── EmployeeTable.razor
│   ├── RouteMap.razor (Simple visualization)
│   └── StatusBadge.razor
```

### 6.2 Page Component Structure
```
Pages/
├── Index.razor (Landing/role selection)
├── Employee/
│   ├── EmployeeDashboard.razor
│   └── BookCab.razor
├── Driver/
│   └── DriverDashboard.razor
├── Admin/
│   ├── AdminDashboard.razor
│   ├── ManageEmployees.razor
│   ├── ManageCabs.razor
│   ├── ManageDrivers.razor
│   ├── ViewAttendance.razor
│   └── RouteOptimization.razor
```

---

## 7. CONFIGURATION

### 7.1 appsettings.json
```json
{
  "AppSettings": {
    "CsvDataPath": "Data/CSV",
    "BookingWindowCloseTime": "20:00:00",
    "DefaultStartTime": "08:00:00",
    "AveragePickupDuration": 10,
    "OfficeLocation": {
      "Latitude": 12.9352,
      "Longitude": 77.6245,
      "Address": "Company Office, Bangalore"
    }
  },
  "OpenAI": {
    "ApiKey": "",
    "Model": "gpt-4",
    "UseFallbackIfNoKey": true
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

---

## 8. SEED DATA STRATEGY

### Initial CSV Files (Pre-populated)
- **10 Employees** (diverse locations across Bangalore)
- **5 Cabs** (various capacities: 4, 6, 7 seaters)
- **6 Drivers** (5 available, 1 on leave)
- **Sample bookings** for demo
- **Sample assignments** (pre-optimized route)

This allows immediate demo without data entry.

---

## 9. DEMO FLOW

### Recommended Presentation Sequence:
1. **Landing Page** → Select Admin role
2. **Admin Dashboard** → Show statistics
3. **Manage Employees** → Show bulk upload feature
4. **View Bookings** → Show 45 pending bookings
5. **AI Route Optimization** → Click "Generate Routes"
   - Show before: unorganized bookings
   - Show after: optimized groups with distances
6. **Switch to Driver role** → Show assigned route with pickup order
7. **Switch to Employee role** → Show cab assignment details
8. **Back to Admin** → Show attendance report

### Key Metrics to Highlight:
- "Reduced total distance by X%"
- "Optimized from N possible combinations"
- "Grouped employees into K efficient routes"
- "Saved Y hours of manual planning"

---

## Summary

This architecture provides:
- ✅ **3 distinct user experiences** (Employee, Driver, Admin)
- ✅ **10+ screens** covering all use cases
- ✅ **8 core services** with clear contracts
- ✅ **6 CSV data files** for persistence
- ✅ **AI-powered optimization** with fallback
- ✅ **Demo-ready** with seed data
- ✅ **Simple deployment** (single command: `dotnet run`)

**Next Steps**: Ready to start implementing the Blazor project structure?
