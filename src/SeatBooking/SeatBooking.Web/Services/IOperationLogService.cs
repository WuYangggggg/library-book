namespace SeatBooking.Web.Services;

public interface IOperationLogService
{
    Task LogAsync(string adminName, string action, string? targetType = null, int? targetId = null, string? detail = null);
    Task<LogListResult> GetLogsAsync(string? actionFilter, string? adminFilter, string? startDate, string? endDate, int page = 1, int pageSize = 50);
}

public class LogListResult
{
    public List<OperationLogItem> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public string? ActionFilter { get; set; }
    public string? AdminFilter { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public List<string> DistinctActions { get; set; } = new();
}

public class OperationLogItem
{
    public int Id { get; set; }
    public string AdminName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? TargetType { get; set; }
    public int? TargetId { get; set; }
    public string? Detail { get; set; }
    public string CreatedAtDisplay { get; set; } = string.Empty;
}