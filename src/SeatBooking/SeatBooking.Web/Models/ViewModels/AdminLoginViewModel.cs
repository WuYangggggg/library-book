using System.ComponentModel.DataAnnotations;

namespace SeatBooking.Web.Models.ViewModels;

public class AdminLoginViewModel
{
    [Required(ErrorMessage = "请输入账号")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "请输入密码")]
    public string Password { get; set; } = string.Empty;
}
