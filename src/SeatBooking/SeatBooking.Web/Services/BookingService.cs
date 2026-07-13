using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Data;
using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;
    private static readonly (TimeOnly Start, TimeOnly End, string Label)[] TimeSlots = new[]
    {
        (new TimeOnly(8, 0), new TimeOnly(12, 0), "上午 08:00~12:00"),
        (new TimeOnly(13, 0), new TimeOnly(17, 0), "下午 13:00~17:00"),
        (new TimeOnly(18, 0), new TimeOnly(21, 0), "晚上 18:00~21:00"),
    };

    public static (TimeOnly Start, TimeOnly End, string Label)[] GetTimeSlots() => TimeSlots;

    public static string GetTimeSlotLabel(string slotKey) => slotKey switch
    {
        "morning" => TimeSlots[0].Label,
        "afternoon" => TimeSlots[1].Label,
        "evening" => TimeSlots[2].Label,
        _ => slotKey
    };

    public static (TimeOnly Start, TimeOnly End)? GetTimeSlotRange(string slotKey) => slotKey switch
    {
        "morning" => (TimeSlots[0].Start, TimeSlots[0].End),
        "afternoon" => (TimeSlots[1].Start, TimeSlots[1].End),
        "evening" => (TimeSlots[2].Start, TimeSlots[2].End),
        _ => null
    };

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResult> CreateBookingAsync(int userId, int seatId, DateOnly bookingDate, string timeSlot)
    {
        var seat = await _context.Seats.FindAsync(seatId);
        if (seat == null)
            return new BookingResult { Success = false, ErrorMessage = "座位不存在" };

        if (!seat.IsActive)
            return new BookingResult { Success = false, ErrorMessage = "该座位已停用" };

        if (seat.Status != SeatStatus.Available)
            return new BookingResult { Success = false, ErrorMessage = "该座位当前不可预约" };

        if (bookingDate < DateOnly.FromDateTime(DateTime.Today))
            return new BookingResult { Success = false, ErrorMessage = "预约日期不能是过去" };

        var slotRange = GetTimeSlotRange(timeSlot);
        if (slotRange == null)
            return new BookingResult { Success = false, ErrorMessage = "请选择一个时段" };

        var (startTime, endTime) = slotRange.Value;
        var startDateTime = bookingDate.ToDateTime(startTime);
        var endDateTime = bookingDate.ToDateTime(endTime);

        if (startDateTime <= DateTime.Now)
            return new BookingResult { Success = false, ErrorMessage = "预约时段已过，请选择未来时段" };

        var hasConflict = await _context.Bookings.AnyAsync(b =>
            b.SeatId == seatId &&
            b.BookingDate == bookingDate.ToDateTime(TimeOnly.MinValue) &&
            b.StartTime == startDateTime &&
            b.Status == BookingStatus.Pending);

        if (hasConflict)
            return new BookingResult { Success = false, ErrorMessage = "该座位该时段已被预约，请选择其他座位或时段" };

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var booking = new Booking
            {
                UserId = userId,
                SeatId = seatId,
                BookingDate = bookingDate.ToDateTime(TimeOnly.MinValue),
                StartTime = startDateTime,
                EndTime = endDateTime,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            seat.Status = SeatStatus.Booked;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new BookingResult { Success = true };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<BookingResult> CancelBookingAsync(int userId, int bookingId)
    {
        var booking = await _context.Bookings
            .Include(b => b.Seat)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            return new BookingResult { Success = false, ErrorMessage = "预约不存在" };

        if (booking.UserId != userId)
            return new BookingResult { Success = false, ErrorMessage = "无法操作他人的预约" };

        if (booking.Status != BookingStatus.Pending)
            return new BookingResult { Success = false, ErrorMessage = "该预约已无法取消" };

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            booking.Status = BookingStatus.Cancelled;
            booking.Seat.Status = SeatStatus.Available;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new BookingResult { Success = true };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<BookingResult> AdminEndBookingAsync(int bookingId)
    {
        var booking = await _context.Bookings
            .Include(b => b.Seat)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            return new BookingResult { Success = false, ErrorMessage = "预约不存在" };

        if (booking.Status != BookingStatus.Pending)
            return new BookingResult { Success = false, ErrorMessage = "该预约状态已变更" };

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            booking.Status = BookingStatus.Completed;
            booking.Seat.Status = SeatStatus.Available;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return new BookingResult { Success = true };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<AdminBookingItem>> GetAllBookingsAsync(string? dateFilter, int? statusFilter, string? areaFilter)
    {
        var query = _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Seat)
            .AsQueryable();

        if (!string.IsNullOrEmpty(dateFilter) && DateOnly.TryParse(dateFilter, out var date))
            query = query.Where(b => b.BookingDate == date.ToDateTime(TimeOnly.MinValue));

        if (statusFilter.HasValue)
            query = query.Where(b => (int)b.Status == statusFilter.Value);

        if (!string.IsNullOrEmpty(areaFilter))
            query = query.Where(b => b.Seat.Area == areaFilter);

        return await query
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new AdminBookingItem
            {
                Id = b.Id,
                UserName = b.User.DisplayName,
                SeatNumber = b.Seat.SeatNumber,
                Area = b.Seat.Area,
                DateDisplay = b.BookingDate.ToString("yyyy-MM-dd"),
                TimeDisplay = b.StartTime.ToString("HH:mm") + "~" + b.EndTime.ToString("HH:mm"),
                StatusText = b.Status == BookingStatus.Pending ? "待使用"
                    : b.Status == BookingStatus.Completed ? "已结束"
                    : "已取消",
                StatusValue = (int)b.Status
            })
            .ToListAsync();
    }

    public async Task<List<MyBookingItem>> GetMyBookingsAsync(int userId)
    {
        return await _context.Bookings
            .Where(b => b.UserId == userId)
            .Include(b => b.Seat)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new MyBookingItem
            {
                Id = b.Id,
                SeatNumber = b.Seat.SeatNumber,
                Area = b.Seat.Area,
                BookingDate = DateOnly.FromDateTime(b.BookingDate),
                StartTimeDisplay = b.StartTime.ToString("HH:mm"),
                EndTimeDisplay = b.EndTime.ToString("HH:mm"),
                StatusText = b.Status == BookingStatus.Pending ? "待使用"
                    : b.Status == BookingStatus.Completed ? "已结束"
                    : "已取消",
                StatusValue = (int)b.Status
            })
            .ToListAsync();
    }
}
