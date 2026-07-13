using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Data;
using SeatBooking.Web.Models.Entities;

namespace SeatBooking.Web.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetDefaultUserAsync()
    {
        return await _context.Users.OrderBy(u => u.Id).FirstOrDefaultAsync();
    }
}
