using SmartCabRoster.Models;
using SmartCabRoster.Services.Data;

namespace SmartCabRoster.Services;

public interface IDriverService
{
    Task<List<Driver>> GetAllDriversAsync();
    Task<List<Driver>> GetAvailableDriversAsync(DateTime date);
    Task<Driver?> GetDriverByIdAsync(int id);
    Task<Driver> AddDriverAsync(Driver driver);
    Task<Driver> UpdateDriverAsync(Driver driver);
    Task<bool> DeleteDriverAsync(int id);
}

public class DriverService : IDriverService
{
    private readonly ICsvDataService<Driver> _csvService;
    private const string FileName = "drivers.csv";

    public DriverService(ICsvDataService<Driver> csvService)
    {
        _csvService = csvService;
    }

    public async Task<List<Driver>> GetAllDriversAsync()
    {
        return await _csvService.ReadAllAsync(FileName);
    }

    public async Task<List<Driver>> GetAvailableDriversAsync(DateTime date)
    {
        var drivers = await GetAllDriversAsync();
        return drivers.Where(d => d.IsActive && d.Status == "Available").ToList();
    }

    public async Task<Driver?> GetDriverByIdAsync(int id)
    {
        return await _csvService.ReadByIdAsync(FileName, id);
    }

    public async Task<Driver> AddDriverAsync(Driver driver)
    {
        await _csvService.AddAsync(FileName, driver);
        return driver;
    }

    public async Task<Driver> UpdateDriverAsync(Driver driver)
    {
        await _csvService.UpdateAsync(FileName, driver, d => d.Id == driver.Id);
        return driver;
    }

    public async Task<bool> DeleteDriverAsync(int id)
    {
        await _csvService.DeleteAsync(FileName, d => d.Id == id);
        return true;
    }
}
