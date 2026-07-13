using SeatBooking.Web.Models.Entities;

namespace SeatBooking.Web.Services;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync();
    Task<User?> GetDefaultUserAsync();
}
