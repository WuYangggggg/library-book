using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Filters;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class AdminController : BaseController
{
    private readonly IAdminService _adminService;
    private readonly IBookingService _bookingService;
    private readonly ISeatService _seatService;

    public AdminController(IAdminService adminService, IBookingService bookingService, ISeatService seatService)
    {
        _adminService = adminService;
        _bookingService = bookingService;
        _seatService = seatService;
    }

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
            TempData["Success"] = "预约已结束";

        return RedirectToAction("Bookings");
    }

    [AdminAuthorize]
    public IActionResult Seats()
    {
        return View();
    }

    [AdminAuthorize]
    public IActionResult Stats()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
