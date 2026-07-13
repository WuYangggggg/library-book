using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Data;
using SeatBooking.Web.Models.Enums;
using SeatBooking.Web.Models.ViewModels;

namespace SeatBooking.Web.Services;

public class StatsService : IStatsService
{
    private readonly AppDbContext _context;

    public StatsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminStatsViewModel> GetTodayStatsAsync()
    {
        var today = DateTime.Today;

        var todayTotal = await _context.Bookings.CountAsync(b => b.BookingDate == today);
        var todayPending = await _context.Bookings.CountAsync(b => b.BookingDate == today && b.Status == BookingStatus.Pending);
        var todayCompleted = await _context.Bookings.CountAsync(b => b.BookingDate == today && b.Status == BookingStatus.Completed);
        var todayCancelled = await _context.Bookings.CountAsync(b => b.BookingDate == today && b.Status == BookingStatus.Cancelled);

        var totalActiveSeats = await _context.Seats.CountAsync(s => s.IsActive);
        var bookedSeats = await _context.Seats.CountAsync(s => s.IsActive && s.Status == SeatStatus.Booked);
        var utilizationRate = totalActiveSeats > 0 ? (double)bookedSeats / totalActiveSeats * 100 : 0;

        var areaDistribution = await _context.Bookings
            .Where(b => b.BookingDate == today)
            .Join(_context.Seats, b => b.SeatId, s => s.Id, (b, s) => s.Area)
            .GroupBy(a => a)
            .Select(g => new AreaDistributionItem { Area = g.Key, Count = g.Count() })
            .ToListAsync();

        var rawTimeSlots = await _context.Bookings
            .Where(b => b.BookingDate == today)
            .GroupBy(b => b.StartTime.Hour)
            .Select(g => new { Hour = g.Key, Count = g.Count() })
            .ToListAsync();

        var timeSlotDistribution = rawTimeSlots.Select(g => new TimeSlotDistributionItem
        {
            TimeSlot = g.Hour switch
            {
                8 => "上午 08:00~12:00",
                13 => "下午 13:00~17:00",
                18 => "晚上 18:00~21:00",
                _ => $"时段 {g.Hour}:00"
            },
            Count = g.Count
        }).ToList();

        return new AdminStatsViewModel
        {
            TodayTotal = todayTotal,
            TodayPending = todayPending,
            TodayCompleted = todayCompleted,
            TodayCancelled = todayCancelled,
            UtilizationRate = Math.Round(utilizationRate, 1),
            AreaDistribution = areaDistribution,
            TimeSlotDistribution = timeSlotDistribution
        };
    }
}
