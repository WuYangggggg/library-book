using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Models.Enums;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class BookingsController : BaseController
{
    private readonly ISeatService _seatService;
    private readonly IBookingService _bookingService;

    public BookingsController(ISeatService seatService, IBookingService bookingService)
    {
        _seatService = seatService;
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Create(int seatId)
    {
        var userId = HttpContext.Session.GetInt32("CurrentUserId");
        if (userId == null)
            return RedirectToAction("Index", "Home");

        var seat = await _seatService.GetSeatDetailAsync(seatId);
        if (seat == null)
            return NotFound();

        if (!seat.IsActive || seat.Status == SeatStatus.Maintenance)
        {
            TempData["Error"] = "该座位当前维护中，暂不可预约";
            return RedirectToAction("Detail", "Seats", new { id = seatId });
        }

        if (seat.Status != SeatStatus.Available)
        {
            TempData["Error"] = "该座位当前已被预约";
            return RedirectToAction("Detail", "Seats", new { id = seatId });
        }

        var slots = BookingService.GetTimeSlots();
        var vm = new BookingCreateViewModel
        {
            SeatId = seat.Id,
            SeatNumber = seat.SeatNumber,
            Area = seat.Area,
            Description = seat.Description,
            SeatStatus = (int)seat.Status,
            BookingDate = DateOnly.FromDateTime(DateTime.Today),
            TimeSlots = slots.Select(s => new TimeSlotOption
            {
                Key = s.Label.StartsWith("上午") ? "morning"
                    : s.Label.StartsWith("下午") ? "afternoon"
                    : "evening",
                Label = s.Label
            }).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        var userId = HttpContext.Session.GetInt32("CurrentUserId");
        if (userId == null)
            return RedirectToAction("Index", "Home");

        if (!ModelState.IsValid)
        {
            var seat = await _seatService.GetSeatDetailAsync(model.SeatId);
            if (seat != null)
            {
                model.SeatNumber = seat.SeatNumber;
                model.Area = seat.Area;
                model.Description = seat.Description;
            }

            var slots = BookingService.GetTimeSlots();
            model.TimeSlots = slots.Select(s => new TimeSlotOption
            {
                Key = s.Label.StartsWith("上午") ? "morning"
                    : s.Label.StartsWith("下午") ? "afternoon"
                    : "evening",
                Label = s.Label
            }).ToList();
            return View(model);
        }

        var result = await _bookingService.CreateBookingAsync(
            userId.Value, model.SeatId, model.BookingDate!.Value, model.SelectedTimeSlot!);

        if (!result.Success)
        {
            ModelState.AddModelError("", result.ErrorMessage);

            var seat = await _seatService.GetSeatDetailAsync(model.SeatId);
            if (seat != null)
            {
                model.SeatNumber = seat.SeatNumber;
                model.Area = seat.Area;
                model.Description = seat.Description;
            }

            var slots = BookingService.GetTimeSlots();
            model.TimeSlots = slots.Select(s => new TimeSlotOption
            {
                Key = s.Label.StartsWith("上午") ? "morning"
                    : s.Label.StartsWith("下午") ? "afternoon"
                    : "evening",
                Label = s.Label
            }).ToList();
            return View(model);
        }

        TempData["Success"] = "预约成功！";
        return RedirectToAction("MyBookings");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = HttpContext.Session.GetInt32("CurrentUserId");
        if (userId == null)
            return RedirectToAction("Index", "Home");

        var result = await _bookingService.CancelBookingAsync(userId.Value, id);

        if (!result.Success)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "预约已取消";

        return RedirectToAction("MyBookings");
    }

    public async Task<IActionResult> MyBookings()
    {
        var userId = HttpContext.Session.GetInt32("CurrentUserId");
        if (userId == null)
            return RedirectToAction("Index", "Home");

        var bookings = await _bookingService.GetMyBookingsAsync(userId.Value);
        var vm = new MyBookingsViewModel
        {
            Bookings = bookings,
            CurrentUserName = HttpContext.Session.GetString("CurrentUserName") ?? ""
        };

        return View(vm);
    }
}
