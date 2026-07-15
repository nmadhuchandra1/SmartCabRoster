using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace SmartCabRoster.Services.Data;

public interface ICsvDataService<T> where T : class
{
    Task<List<T>> ReadAllAsync(string fileName);
    Task<T?> ReadByIdAsync(string fileName, int id);
    Task WriteAllAsync(string fileName, List<T> records);
    Task AddAsync(string fileName, T record);
    Task UpdateAsync(string fileName, T record, Func<T, bool> predicate);
    Task DeleteAsync(string fileName, Func<T, bool> predicate);
}

public class CsvDataService<T> : ICsvDataService<T> where T : class
{
    private readonly string _dataPath;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public CsvDataService(IConfiguration configuration)
    {
        _dataPath = configuration["AppSettings:CsvDataPath"] ?? "Data/CSV";
        
        // Ensure directory exists
        if (!Directory.Exists(_dataPath))
        {
            Directory.CreateDirectory(_dataPath);
        }
    }

    public async Task<List<T>> ReadAllAsync(string fileName)
    {
        var filePath = Path.Combine(_dataPath, fileName);
        
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }

        await _semaphore.WaitAsync();
        try
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            });
            
            var records = csv.GetRecords<T>().ToList();
            return records;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<T?> ReadByIdAsync(string fileName, int id)
    {
        var records = await ReadAllAsync(fileName);
        var idProperty = typeof(T).GetProperty("Id");
        
        if (idProperty == null)
            return null;

        return records.FirstOrDefault(r => (int)idProperty.GetValue(r)! == id);
    }

    public async Task WriteAllAsync(string fileName, List<T> records)
    {
        var filePath = Path.Combine(_dataPath, fileName);

        await _semaphore.WaitAsync();
        try
        {
            using var writer = new StreamWriter(filePath);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            
            await csv.WriteRecordsAsync(records);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task AddAsync(string fileName, T record)
    {
        var records = await ReadAllAsync(fileName);
        
        // Auto-increment ID if it has an Id property
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty != null)
        {
            var maxId = records.Count > 0
                ? records.Max(r => (int)idProperty.GetValue(r)!)
                : 0;
            idProperty.SetValue(record, maxId + 1);
        }

        records.Add(record);
        await WriteAllAsync(fileName, records);
    }

    public async Task UpdateAsync(string fileName, T record, Func<T, bool> predicate)
    {
        var records = await ReadAllAsync(fileName);
        var index = records.FindIndex(r => predicate(r));
        
        if (index >= 0)
        {
            records[index] = record;
            await WriteAllAsync(fileName, records);
        }
    }

    public async Task DeleteAsync(string fileName, Func<T, bool> predicate)
    {
        var records = await ReadAllAsync(fileName);
        records.RemoveAll(r => predicate(r));
        await WriteAllAsync(fileName, records);
    }
}
