using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class HomeController : BaseController
{
    private readonly IUserService _userService;

    public HomeController(IUserService userService)
    {
        _userService = userService;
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

        var vm = new HomeViewModel
        {
            CurrentUserName = HttpContext.Session.GetString("CurrentUserName"),
            Users = users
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
