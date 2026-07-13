using System.ComponentModel.DataAnnotations;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Models.Entities;

public class Seat
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string SeatNumber { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Area { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public SeatStatus Status { get; set; } = SeatStatus.Available;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
