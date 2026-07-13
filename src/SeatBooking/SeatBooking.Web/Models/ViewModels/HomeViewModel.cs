using SeatBooking.Web.Models.Entities;

namespace SeatBooking.Web.Models.ViewModels;

public class HomeViewModel
{
    public string? CurrentUserName { get; set; }
    public List<User> Users { get; set; } = new();
    public int TodayBookings { get; set; }
    public int ActiveSeats { get; set; }
    public int AvailableSeats { get; set; }
}
