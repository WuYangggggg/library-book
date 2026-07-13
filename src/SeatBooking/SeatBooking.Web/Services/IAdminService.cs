namespace SeatBooking.Web.Services;

public interface IAdminService
{
    Task<AdminResult> ValidateAsync(string username, string password);
}

public class AdminResult
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
