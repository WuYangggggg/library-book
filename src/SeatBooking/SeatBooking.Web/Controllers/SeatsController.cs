using Microsoft.AspNetCore.Mvc;
using SeatBooking.Web.Models.ViewModels;
using SeatBooking.Web.Services;

namespace SeatBooking.Web.Controllers;

public class SeatsController : BaseController
{
    private readonly ISeatService _seatService;

    public SeatsController(ISeatService seatService)
    {
        _seatService = seatService;
    }

    public async Task<IActionResult> Index(string? area)
    {
        var seats = await _seatService.GetSeatsAsync(area);
        var allSeats = await _seatService.GetSeatsAsync(null);
        var areas = allSeats.Select(s => s.Area).Distinct().OrderBy(a => a).ToList();

        var vm = new SeatListViewModel
        {
            Seats = seats,
            SelectedArea = area,
            Areas = areas
        };

        return View(vm);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var seat = await _seatService.GetSeatDetailAsync(id);
        if (seat == null)
            return NotFound();

        return View(seat);
    }
}
