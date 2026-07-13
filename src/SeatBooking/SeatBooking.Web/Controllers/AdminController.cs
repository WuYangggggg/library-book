using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class AdminController : BaseController
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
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

    public IActionResult Bookings()
    {
        if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            return RedirectToAction("Login");

        return View();
    }

    public IActionResult Seats()
    {
        if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            return RedirectToAction("Login");

        return View();
    }

    public IActionResult Stats()
    {
        if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            return RedirectToAction("Login");

        return View();
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
