using SeatBooking.Web.Services;

namespace SeatBooking.Web.Models.ViewModels;

public class MyBookingsViewModel
{
    public List<MyBookingItem> Bookings { get; set; } = new();
    public string CurrentUserName { get; set; } = string.Empty;
}
