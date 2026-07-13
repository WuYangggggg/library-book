using Microsoft.EntityFrameworkCore;
using SeatBooking.Web.Data;
using SeatBooking.Web.Models.Entities;

namespace SeatBooking.Web.Services;

public class OperationLogService : IOperationLogService
{
    private readonly AppDbContext _context;

    public OperationLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(string adminName, string action, string? targetType = null, int? targetId = null, string? detail = null)
    {
        _context.OperationLogs.Add(new OperationLog
        {
            AdminName = adminName,
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            Detail = detail,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task<LogListResult> GetLogsAsync(string? actionFilter, string? adminFilter, string? startDate, string? endDate, int page = 1, int pageSize = 50)
    {
        var query = _context.OperationLogs.AsQueryable();

        if (!string.IsNullOrEmpty(actionFilter))
            query = query.Where(o => o.Action == actionFilter);
        if (!string.IsNullOrEmpty(adminFilter))
            query = query.Where(o => o.AdminName == adminFilter);
        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
            query = query.Where(o => o.CreatedAt >= start.ToUniversalTime());
        if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
            query = query.Where(o => o.CreatedAt <= end.ToUniversalTime().AddDays(1));

        var distinctActions = await _context.OperationLogs
            .Select(o => o.Action).Distinct().OrderBy(a => a).ToListAsync();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OperationLogItem
            {
                Id = o.Id,
                AdminName = o.AdminName,
                Action = o.Action,
                TargetType = o.TargetType,
                TargetId = o.TargetId,
                Detail = o.Detail,
                CreatedAtDisplay = o.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
            })
            .ToListAsync();

        return new LogListResult
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            ActionFilter = actionFilter,
            AdminFilter = adminFilter,
            StartDate = startDate,
            EndDate = endDate,
            DistinctActions = distinctActions
        };
    }
}