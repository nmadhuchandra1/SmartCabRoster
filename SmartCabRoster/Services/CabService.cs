using SmartCabRoster.Models;
using SmartCabRoster.Services.Data;

namespace SmartCabRoster.Services;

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

public class CabService : ICabService
{
    private readonly ICsvDataService<Cab> _csvService;
    private const string FileName = "cabs.csv";

    public CabService(ICsvDataService<Cab> csvService)
    {
        _csvService = csvService;
    }

    public async Task<List<Cab>> GetAllCabsAsync()
    {
        return await _csvService.ReadAllAsync(FileName);
    }

    public async Task<List<Cab>> GetAvailableCabsAsync(DateTime date)
    {
        var cabs = await GetAllCabsAsync();
        return cabs.Where(c => c.IsActive && c.Status == "Available").ToList();
    }

    public async Task<Cab?> GetCabByIdAsync(int id)
    {
        return await _csvService.ReadByIdAsync(FileName, id);
    }

    public async Task<Cab> AddCabAsync(Cab cab)
    {
        await _csvService.AddAsync(FileName, cab);
        return cab;
    }

    public async Task<Cab> UpdateCabAsync(Cab cab)
    {
        await _csvService.UpdateAsync(FileName, cab, c => c.Id == cab.Id);
        return cab;
    }

    public async Task<bool> DeleteCabAsync(int id)
    {
        await _csvService.DeleteAsync(FileName, c => c.Id == id);
        return true;
    }

    public async Task<int> GetTotalCapacityAsync()
    {
        var cabs = await GetAvailableCabsAsync(DateTime.Today);
        return cabs.Sum(c => c.Capacity);
    }
}
