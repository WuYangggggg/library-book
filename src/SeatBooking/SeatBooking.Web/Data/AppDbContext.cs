using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Models.Entities;
using SeatBooking.Web.Models.Enums;

namespace SeatBooking.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<OperationLog> OperationLogs => Set<OperationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Name).IsUnique();
        });

        modelBuilder.Entity<Seat>(e =>
        {
            e.Property(s => s.Status)
             .HasConversion<int>();
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.Property(b => b.Status)
             .HasConversion<int>();

            e.HasOne(b => b.User)
             .WithMany(u => u.Bookings)
             .HasForeignKey(b => b.UserId)
             .OnDelete(DeleteBehavior.NoAction);

            e.HasOne(b => b.Seat)
             .WithMany(s => s.Bookings)
             .HasForeignKey(b => b.SeatId)
             .OnDelete(DeleteBehavior.NoAction);

            e.HasIndex(b => new { b.SeatId, b.BookingDate, b.StartTime })
             .HasDatabaseName("IX_Bookings_Unique_Active")
             .IsUnique()
             .HasFilter("[Status] = 0");
        });

        modelBuilder.Entity<Admin>(e =>
        {
            e.HasIndex(a => a.Username).IsUnique();
        });

        modelBuilder.Entity<OperationLog>(e =>
        {
            e.HasIndex(o => o.CreatedAt);
        });
    }
}
