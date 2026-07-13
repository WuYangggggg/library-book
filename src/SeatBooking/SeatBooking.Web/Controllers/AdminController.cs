using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Filters;
using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class AdminController : Controller
{
    private readonly IAdminService _adminService;
    private readonly IBookingService _bookingService;
    private readonly ISeatService _seatService;
    private readonly IStatsService _statsService;
    private readonly IOperationLogService _logService;

    public AdminController(IAdminService adminService, IBookingService bookingService, ISeatService seatService, IStatsService statsService, IOperationLogService logService)
    {
        _adminService = adminService;
        _bookingService = bookingService;
        _seatService = seatService;
        _statsService = statsService;
        _logService = logService;
    }

    private string AdminName => HttpContext.Session.GetString("AdminName") ?? "unknown";

    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("IsAdminLoggedIn") == "true")
            return RedirectToAction("Bookings");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _adminService.ValidateAsync(model.Username, model.Password);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.ErrorMessage);
            return View(model);
        }

        HttpContext.Session.SetString("IsAdminLoggedIn", "true");
        HttpContext.Session.SetString("AdminName", model.Username);
        await _logService.LogAsync(model.Username, "登录");
        return RedirectToAction("Bookings");
    }

    [AdminAuthorize]
    public async Task<IActionResult> Bookings(string? date, int? status, string? area)
    {
        var bookings = await _bookingService.GetAllBookingsAsync(date, status, area);
        var allSeats = await _seatService.GetSeatsAsync(null);
        var areas = allSeats.Select(s => s.Area).Distinct().OrderBy(a => a).ToList();

        var vm = new AdminBookingsViewModel
        {
            Bookings = bookings,
            DateFilter = date,
            StatusFilter = status,
            AreaFilter = area,
            Areas = areas
        };

        return View(vm);
    }

    [HttpPost]
    [AdminAuthorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EndBooking(int id)
    {
        var result = await _bookingService.AdminEndBookingAsync(id);

        if (!result.Success)
            TempData["Error"] = result.ErrorMessage;
        else
        {
            TempData["Success"] = "预约已结束";
            await _logService.LogAsync(AdminName, "结束预约", "Booking", id, $"预约 #{id} 已结束");
        }

        return RedirectToAction("Bookings");
    }

    [AdminAuthorize]
    public async Task<IActionResult> Seats()
    {
        var seats = await _seatService.GetAllSeatsAsync();
        var items = seats.Select(s => new AdminSeatItem
        {
            Id = s.Id,
            SeatNumber = s.SeatNumber,
            Area = s.Area,
            Description = s.Description,
            IsActive = s.IsActive,
            StatusText = !s.IsActive ? "已停用"
                : s.Status == SeatStatus.Available ? "空闲"
                : s.Status == SeatStatus.Booked ? "已预约"
                : "维护中",
            StatusValue = (int)s.Status,
            CanToggleMaintenance = s.IsActive && s.Status != SeatStatus.Booked,
            CanDelete = s.IsActive && s.Status != SeatStatus.Booked
        }).ToList();

        var vm = new AdminSeatsViewModel { Seats = items };
        return View(vm);
    }

    [HttpPost]
    [AdminAuthorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSeat(SeatEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "请填写必填项（座位编号、区域）";
            return RedirectToAction("Seats");
        }

        var seat = new Seat
        {
            SeatNumber = model.SeatNumber!,
            Area = model.Area!,
            Description = model.Description
        };

        var result = await _seatService.CreateSeatAsync(seat);
        if (!result.Success)
            TempData["Error"] = result.ErrorMessage;
        else
        {
            TempData["Success"] = "座位已新增";
            await _logService.LogAsync(AdminName, "新增座位", "Seat", null, $"{model.SeatNumber} ({model.Area})");
        }

        return RedirectToAction("Seats");
    }

    [HttpPost]
    [AdminAuthorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSeat(int id, SeatEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "请填写必填项（座位编号、区域）";
            return RedirectToAction("Seats");
        }

        var seat = new Seat
        {
            SeatNumber = model.SeatNumber!,
            Area = model.Area!,
            Description = model.Description
        };

        var result = await _seatService.UpdateSeatAsync(id, seat);
        if (!result.Success)
            TempData["Error"] = result.ErrorMessage;
        else
        {
            TempData["Success"] = "座位已更新";
            await _logService.LogAsync(AdminName, "编辑座位", "Seat", id, $"{model.SeatNumber} ({model.Area})");
        }

        return RedirectToAction("Seats");
    }

    [HttpPost]
    [AdminAuthorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSeat(int id)
    {
        var result = await _seatService.SoftDeleteSeatAsync(id);
        if (!result.Success)
            TempData["Error"] = result.ErrorMessage;
        else
        {
            TempData["Success"] = "座位已停用";
            await _logService.LogAsync(AdminName, "停用座位", "Seat", id);
        }

        return RedirectToAction("Seats");
    }

    [HttpPost]
    [AdminAuthorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMaintenance(int id)
    {
        var result = await _seatService.ToggleMaintenanceAsync(id);
        if (!result.Success)
            TempData["Error"] = result.ErrorMessage;
        else
        {
            TempData["Success"] = "维护状态已切换";
            await _logService.LogAsync(AdminName, "切换维护状态", "Seat", id);
        }

        return RedirectToAction("Seats");
    }

    [AdminAuthorize]
    public async Task<IActionResult> Stats(string? startDate, string? endDate)
    {
        DateOnly? start = null, end = null;
        if (!string.IsNullOrEmpty(startDate) && DateOnly.TryParse(startDate, out var s)) start = s;
        if (!string.IsNullOrEmpty(endDate) && DateOnly.TryParse(endDate, out var e)) end = e;

        var vm = await _statsService.GetStatsAsync(start, end);
        return View(vm);
    }

    [AdminAuthorize]
    public async Task<IActionResult> Logs(string? actionFilter, string? adminFilter, string? startDate, string? endDate, int page = 1)
    {
        var result = await _logService.GetLogsAsync(actionFilter, adminFilter, startDate, endDate, page, 50);
        return View(result);
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("IsAdminLoggedIn");
        HttpContext.Session.Remove("AdminName");
        return RedirectToAction("Login");
    }
}
