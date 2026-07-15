using SmartCabRoster.Models;
using SmartCabRoster.Services.Data;

namespace SmartCabRoster.Services;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(int id);
    Task<Employee> AddEmployeeAsync(Employee employee);
    Task<Employee> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int id);
    Task<List<Employee>> SearchEmployeesAsync(string searchTerm);
}

public class EmployeeService : IEmployeeService
{
    private readonly ICsvDataService<Employee> _csvService;
    private const string FileName = "employees.csv";

    public EmployeeService(ICsvDataService<Employee> csvService)
    {
        _csvService = csvService;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _csvService.ReadAllAsync(FileName);
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        return await _csvService.ReadByIdAsync(FileName, id);
    }

    public async Task<Employee> AddEmployeeAsync(Employee employee)
    {
        await _csvService.AddAsync(FileName, employee);
        return employee;
    }

    public async Task<Employee> UpdateEmployeeAsync(Employee employee)
    {
        await _csvService.UpdateAsync(FileName, employee, e => e.Id == employee.Id);
        return employee;
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        await _csvService.DeleteAsync(FileName, e => e.Id == id);
        return true;
    }

    public async Task<List<Employee>> SearchEmployeesAsync(string searchTerm)
    {
        var employees = await GetAllEmployeesAsync();
        
        if (string.IsNullOrWhiteSpace(searchTerm))
            return employees;

        searchTerm = searchTerm.ToLower();
        return employees.Where(e =>
            e.Name.ToLower().Contains(searchTerm) ||
            e.Email.ToLower().Contains(searchTerm) ||
            e.Phone.Contains(searchTerm) ||
            e.Department.ToLower().Contains(searchTerm)
        ).ToList();
    }
}
