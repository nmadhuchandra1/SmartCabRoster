using SmartCabRoster.Models;
using SmartCabRoster.Services.Data;

namespace SmartCabRoster.Services;

public interface IAttendanceService
{
    Task<List<Attendance>> GetAttendanceByDateAsync(DateTime date);
    Task<Attendance> MarkAttendanceAsync(Attendance attendance);
    Task<int> GetAttendanceCountAsync(DateTime date);
}

public class AttendanceService : IAttendanceService
{
    private readonly ICsvDataService<Attendance> _csvService;
    private readonly IEmployeeService _employeeService;
    private const string FileName = "attendance.csv";

    public AttendanceService(ICsvDataService<Attendance> csvService, IEmployeeService employeeService)
    {
        _csvService = csvService;
        _employeeService = employeeService;
    }

    public async Task<List<Attendance>> GetAttendanceByDateAsync(DateTime date)
    {
        var attendance = await _csvService.ReadAllAsync(FileName);
        var filtered = attendance.Where(a => a.Date.Date == date.Date).ToList();

        // Load employee navigation
        foreach (var record in filtered)
        {
            record.Employee = await _employeeService.GetEmployeeByIdAsync(record.EmployeeId);
        }

        return filtered;
    }

    public async Task<Attendance> MarkAttendanceAsync(Attendance attendance)
    {
        await _csvService.AddAsync(FileName, attendance);
        return attendance;
    }

    public async Task<int> GetAttendanceCountAsync(DateTime date)
    {
        var attendance = await GetAttendanceByDateAsync(date);
        return attendance.Count(a => a.Status == "Present");
    }
}
