using System.ComponentModel.DataAnnotations;

namespace SeatBooking.Web.Models.ViewModels;

public class SeatEditViewModel
{
    [Required(ErrorMessage = "座位编号为必填")]
    [MaxLength(20)]
    public string? SeatNumber { get; set; }

    [Required(ErrorMessage = "区域为必填")]
    [MaxLength(50)]
    public string? Area { get; set; }

    [MaxLength(200)]
    public string? Description { get; set; }
}
