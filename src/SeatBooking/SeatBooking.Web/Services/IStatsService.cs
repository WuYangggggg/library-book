using SeatBooking.Web.Models.ViewModels;

namespace SeatBooking.Web.Services;

public interface IStatsService
{
    Task<AdminStatsViewModel> GetTodayStatsAsync();
}
