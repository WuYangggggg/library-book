using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await context.Users.AnyAsync())
            return;

        var users = new List<User>
        {
            new() { Name = "zs001", DisplayName = "张三" },
            new() { Name = "ls002", DisplayName = "李四" },
            new() { Name = "ww003", DisplayName = "王五" },
            new() { Name = "zl004", DisplayName = "赵六" }
        };
        context.Users.AddRange(users);

        var areas = new[] { "二楼自习区", "三楼阅览区", "四楼电脑区" };
        var seats = new List<Seat>();
        int seatCounter = 1;
        foreach (var area in areas)
        {
            for (int i = 1; i <= 3; i++)
            {
                seats.Add(new Seat
                {
                    SeatNumber = $"{(char)('A' + Array.IndexOf(areas, area))}-{i:D2}",
                    Area = area,
                    Description = i == 1 ? "靠窗" : i == 2 ? "有电源" : "标准座位",
                    IsActive = true,
                    Status = SeatStatus.Available
                });
                seatCounter++;
            }
        }
        context.Seats.AddRange(seats);

        var admin = new Admin
        {
            Username = "admin",
            PasswordHash = BCryptHash("123456")
        };
        context.Admins.Add(admin);

        await context.SaveChangesAsync();
    }

    private static string BCryptHash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
