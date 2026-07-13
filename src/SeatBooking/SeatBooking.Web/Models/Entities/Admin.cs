using System.ComponentModel.DataAnnotations;

namespace SeatBooking.Web.Models.Entities;

public class Admin
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string PasswordHash { get; set; } = string.Empty;
}
