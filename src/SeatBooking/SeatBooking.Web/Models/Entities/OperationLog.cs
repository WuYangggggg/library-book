using System.ComponentModel.DataAnnotations;

namespace SeatBooking.Web.Models.Entities;

public class OperationLog
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string AdminName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? TargetType { get; set; }

    public int? TargetId { get; set; }

    [MaxLength(500)]
    public string? Detail { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}