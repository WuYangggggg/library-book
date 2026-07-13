using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Data;
using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Services;

public class SeatService : ISeatService
{
    private readonly AppDbContext _context;

    public SeatService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Seat>> GetSeatsAsync(string? area)
    {
        var query = _context.Seats.Where(s => s.IsActive);
        if (!string.IsNullOrEmpty(area))
            query = query.Where(s => s.Area == area);
        return await query.OrderBy(s => s.SeatNumber).ToListAsync();
    }

    public async Task<Seat?> GetSeatDetailAsync(int id)
    {
        return await _context.Seats.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Seat>> GetAllSeatsAsync()
    {
        return await _context.Seats.OrderBy(s => s.SeatNumber).ToListAsync();
    }

    public async Task<SeatResult> CreateSeatAsync(Seat seat)
    {
        var exists = await _context.Seats.AnyAsync(s => s.SeatNumber == seat.SeatNumber && s.IsActive);
        if (exists)
            return new SeatResult { Success = false, ErrorMessage = "该编号已存在" };

        seat.IsActive = true;
        seat.Status = SeatStatus.Available;
        _context.Seats.Add(seat);
        await _context.SaveChangesAsync();
        return new SeatResult { Success = true };
    }

    public async Task<SeatResult> UpdateSeatAsync(int id, Seat seat)
    {
        var existing = await _context.Seats.FindAsync(id);
        if (existing == null)
            return new SeatResult { Success = false, ErrorMessage = "座位不存在" };

        existing.SeatNumber = seat.SeatNumber;
        existing.Area = seat.Area;
        existing.Description = seat.Description;
        await _context.SaveChangesAsync();
        return new SeatResult { Success = true };
    }

    public async Task<SeatResult> SoftDeleteSeatAsync(int id)
    {
        var seat = await _context.Seats.FindAsync(id);
        if (seat == null)
            return new SeatResult { Success = false, ErrorMessage = "座位不存在" };

        var hasActiveBooking = await _context.Bookings.AnyAsync(b => b.SeatId == id && b.Status == BookingStatus.Pending);
        if (hasActiveBooking)
            return new SeatResult { Success = false, ErrorMessage = "该座位有进行中的预约，无法停用" };

        seat.IsActive = false;
        await _context.SaveChangesAsync();
        return new SeatResult { Success = true };
    }

    public async Task<SeatResult> ToggleMaintenanceAsync(int id)
    {
        var seat = await _context.Seats.FindAsync(id);
        if (seat == null)
            return new SeatResult { Success = false, ErrorMessage = "座位不存在" };

        if (seat.Status == SeatStatus.Booked)
            return new SeatResult { Success = false, ErrorMessage = "该座位已被预约，请先结束或取消相关预约" };

        seat.Status = seat.Status == SeatStatus.Maintenance ? SeatStatus.Available : SeatStatus.Maintenance;
        await _context.SaveChangesAsync();
        return new SeatResult { Success = true };
    }
}
