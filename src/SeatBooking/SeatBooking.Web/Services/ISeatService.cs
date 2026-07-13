using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Services;

public interface ISeatService
{
    Task<List<Seat>> GetSeatsAsync(string? area);
    Task<Seat?> GetSeatDetailAsync(int id);
    Task<List<Seat>> GetAllSeatsAsync();
    Task<SeatResult> CreateSeatAsync(Seat seat);
    Task<SeatResult> UpdateSeatAsync(int id, Seat seat);
    Task<SeatResult> SoftDeleteSeatAsync(int id);
    Task<SeatResult> ToggleMaintenanceAsync(int id);
}

public class SeatResult
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
