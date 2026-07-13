using SeatBooking.Web.Models.Entities;

namespace SeatBooking.Web.Services;

public interface IBookingService
{
    Task<BookingResult> CreateBookingAsync(int userId, int seatId, DateOnly bookingDate, string timeSlot);
    Task<List<MyBookingItem>> GetMyBookingsAsync(int userId);
    Task<BookingResult> CancelBookingAsync(int userId, int bookingId);
    Task<List<AdminBookingItem>> GetAllBookingsAsync(string? dateFilter, int? statusFilter, string? areaFilter);
    Task<BookingResult> AdminEndBookingAsync(int bookingId);
}

public class BookingResult
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

public class AdminBookingItem
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string DateDisplay { get; set; } = string.Empty;
    public string TimeDisplay { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public int StatusValue { get; set; }
}

public class MyBookingItem
{
    public int Id { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public DateOnly BookingDate { get; set; }
    public string StartTimeDisplay { get; set; } = string.Empty;
    public string EndTimeDisplay { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public int StatusValue { get; set; }
}
