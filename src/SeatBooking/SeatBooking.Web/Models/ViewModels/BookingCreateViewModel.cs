using System.ComponentModel.DataAnnotations;

namespace SeatBooking.Web.Models.ViewModels;

public class BookingCreateViewModel
{
    public int SeatId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SeatStatus { get; set; }

    [Required(ErrorMessage = "请选择预约日期")]
    public DateOnly? BookingDate { get; set; }

    [Required(ErrorMessage = "请选择一个时段")]
    public string? SelectedTimeSlot { get; set; }

    public List<TimeSlotOption> TimeSlots { get; set; } = new();
}

public class TimeSlotOption
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}
