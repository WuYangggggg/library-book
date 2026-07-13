using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public abstract class BaseController : Controller
{
    private IUserService? _userService;

    protected IUserService UserService => _userService ??= HttpContext.RequestServices.GetRequiredService<IUserService>();

    public override async Task OnActionExecutionAsync(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context, Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate next)
    {
        var result = await next();

        if (result.Exception == null && ViewBag.Users == null)
        {
            var users = await UserService.GetAllUsersAsync();
            ViewBag.Users = users;
        }
    }
}
