using SmartCabRoster.Models;
using SmartCabRoster.Services.Data;

namespace SmartCabRoster.Services;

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

public class BookingService : IBookingService
{
    private readonly ICsvDataService<Booking> _csvService;
    private readonly IEmployeeService _employeeService;
    private const string FileName = "bookings.csv";

    public BookingService(ICsvDataService<Booking> csvService, IEmployeeService employeeService)
    {
        _csvService = csvService;
        _employeeService = employeeService;
    }

    public async Task<List<Booking>> GetAllBookingsAsync(DateTime? date = null)
    {
        var bookings = await _csvService.ReadAllAsync(FileName);
        
        if (date.HasValue)
        {
            bookings = bookings.Where(b => b.BookingDate.Date == date.Value.Date).ToList();
        }

        // Load employee navigation
        foreach (var booking in bookings)
        {
            booking.Employee = await _employeeService.GetEmployeeByIdAsync(booking.EmployeeId);
        }

        return bookings;
    }

    public async Task<List<Booking>> GetBookingsByEmployeeAsync(int employeeId)
    {
        var bookings = await _csvService.ReadAllAsync(FileName);
        var filtered = bookings.Where(b => b.EmployeeId == employeeId).ToList();

        foreach (var booking in filtered)
        {
            booking.Employee = await _employeeService.GetEmployeeByIdAsync(booking.EmployeeId);
        }

        return filtered;
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        var booking = await _csvService.ReadByIdAsync(FileName, id);
        if (booking != null)
        {
            booking.Employee = await _employeeService.GetEmployeeByIdAsync(booking.EmployeeId);
        }
        return booking;
    }

    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
        booking.CreatedAt = DateTime.Now;
        booking.Status = "Pending";
        await _csvService.AddAsync(FileName, booking);
        return booking;
    }

    public async Task<Booking> UpdateBookingAsync(Booking booking)
    {
        await _csvService.UpdateAsync(FileName, booking, b => b.Id == booking.Id);
        return booking;
    }

    public async Task<bool> CancelBookingAsync(int id)
    {
        var booking = await GetBookingByIdAsync(id);
        if (booking == null) return false;

        booking.Status = "Cancelled";
        await UpdateBookingAsync(booking);
        return true;
    }

    public async Task<List<Booking>> GetPendingBookingsAsync(DateTime date)
    {
        var bookings = await GetAllBookingsAsync(date);
        return bookings.Where(b => b.Status == "Pending").ToList();
    }

    public async Task<int> GetBookingCountAsync(DateTime date)
    {
        var bookings = await GetAllBookingsAsync(date);
        return bookings.Count;
    }
}
