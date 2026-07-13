namespace SeatBooking.Web.Models.ViewModels;

public class AdminStatsViewModel
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Completed { get; set; }
    public int Cancelled { get; set; }
    public double UtilizationRate { get; set; }
    public List<AreaDistributionItem> AreaDistribution { get; set; } = new();
    public List<TimeSlotDistributionItem> TimeSlotDistribution { get; set; } = new();
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
}

public class AreaDistributionItem
{
    public string Area { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TimeSlotDistributionItem
{
    public string TimeSlot { get; set; } = string.Empty;
    public int Count { get; set; }
}
