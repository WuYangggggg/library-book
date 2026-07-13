using SeatBooking.Web.Services;

namespace SeatBooking.Web.Models.ViewModels;

public class AdminBookingsViewModel
{
    public List<AdminBookingItem> Bookings { get; set; } = new();
    public string? DateFilter { get; set; }
    public int? StatusFilter { get; set; }
    public string? AreaFilter { get; set; }
    public List<string> Areas { get; set; } = new();
}
