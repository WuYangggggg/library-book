using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Models.ViewModels;

public class AdminSeatsViewModel
{
    public List<AdminSeatItem> Seats { get; set; } = new();
}

public class AdminSeatItem
{
    public int Id { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public int StatusValue { get; set; }
    public bool CanToggleMaintenance { get; set; }
    public bool CanDelete { get; set; }
}
