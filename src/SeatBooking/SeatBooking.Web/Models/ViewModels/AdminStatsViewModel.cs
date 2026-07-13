namespace SeatBooking.Web.Models.ViewModels;

public class AdminStatsViewModel
{
    public int TodayTotal { get; set; }
    public int TodayPending { get; set; }
    public int TodayCompleted { get; set; }
    public int TodayCancelled { get; set; }
    public double UtilizationRate { get; set; }
    public List<AreaDistributionItem> AreaDistribution { get; set; } = new();
    public List<TimeSlotDistributionItem> TimeSlotDistribution { get; set; } = new();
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
