using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Data;

namespace SeatBooking.Web.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;

    public AdminService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminResult> ValidateAsync(string username, string password)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
        if (admin == null)
            return new AdminResult { Success = false, ErrorMessage = "账号或密码错误" };

        if (!BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash))
            return new AdminResult { Success = false, ErrorMessage = "账号或密码错误" };

        return new AdminResult { Success = true };
    }
}
