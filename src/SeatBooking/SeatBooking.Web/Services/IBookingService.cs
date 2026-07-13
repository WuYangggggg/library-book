namespace SeatBooking.Web.Services;

public interface IBookingService
{
}

public class BookingResult
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
