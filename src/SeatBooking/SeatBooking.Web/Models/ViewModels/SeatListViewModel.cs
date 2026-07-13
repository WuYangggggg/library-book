using SeatBooking.Web.Models.Entities;

namespace SeatBooking.Web.Models.ViewModels;

public class SeatListViewModel
{
    public List<Seat> Seats { get; set; } = new();
    public string? SelectedArea { get; set; }
    public List<string> Areas { get; set; } = new();
}
