using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Models.Enums;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class HomeController : BaseController
{
    private readonly IUserService _userService;
    private readonly IStatsService _statsService;
    private readonly ISeatService _seatService;

    public HomeController(IUserService userService, IStatsService statsService, ISeatService seatService)
    {
        _userService = userService;
        _statsService = statsService;
        _seatService = seatService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllUsersAsync();

        if (HttpContext.Session.GetInt32("CurrentUserId") == null)
        {
            var defaultUser = await _userService.GetDefaultUserAsync();
            if (defaultUser != null)
            {
                HttpContext.Session.SetInt32("CurrentUserId", defaultUser.Id);
                HttpContext.Session.SetString("CurrentUserName", defaultUser.DisplayName);
            }
        }

        var stats = await _statsService.GetStatsAsync(null, null);
        var allSeats = await _seatService.GetSeatsAsync(null);
        var available = allSeats.Count(s => s.Status == SeatStatus.Available && s.IsActive);

        var vm = new HomeViewModel
        {
            CurrentUserName = HttpContext.Session.GetString("CurrentUserName"),
            Users = users,
            TodayBookings = stats.Total,
            ActiveSeats = allSeats.Count(s => s.IsActive),
            AvailableSeats = available
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult SwitchUser(int userId, string userName)
    {
        HttpContext.Session.SetInt32("CurrentUserId", userId);
        HttpContext.Session.SetString("CurrentUserName", userName);
        return RedirectToAction("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
