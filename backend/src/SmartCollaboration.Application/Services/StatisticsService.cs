using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class StatisticsService : IStatisticsService
{
    private readonly AppDbContext _db;

    public StatisticsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<DashboardResponse>> GetDashboardAsync()
    {
        var now = DateTime.UtcNow;
        var thirtyDaysAgo = now.AddDays(-30);

        var totalEmployees = await _db.Employees.CountAsync();
        var activeTasks = await _db.Tasks.CountAsync(t => t.Status == Domain.Enums.TaskItemStatus.Todo || t.Status == Domain.Enums.TaskItemStatus.InProgress);
        var pendingApprovals = await _db.ApprovalSteps.CountAsync(s => s.Status == Domain.Enums.ApprovalStepStatus.Pending);
        var unreadNotices = 0; // Would require current user context

        // Task completion trend (last 14 days)
        var taskTrend = await _db.Tasks
            .Where(t => t.CompletedAt.HasValue && t.CompletedAt >= thirtyDaysAgo)
            .GroupBy(t => t.CompletedAt!.Value.Date)
            .Select(g => new TrendPoint { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
            .OrderBy(t => t.Date)
            .ToListAsync();

        // Approval trend
        var approvalTrend = await _db.ApprovalRecords
            .Where(a => a.OperatedAt >= thirtyDaysAgo)
            .GroupBy(a => a.OperatedAt.Date)
            .Select(g => new TrendPoint { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
            .OrderBy(t => t.Date)
            .ToListAsync();

        // Task distribution
        var todoCount = await _db.Tasks.CountAsync(t => t.Status == Domain.Enums.TaskItemStatus.Todo);
        var inProgressCount = await _db.Tasks.CountAsync(t => t.Status == Domain.Enums.TaskItemStatus.InProgress);
        var doneCount = await _db.Tasks.CountAsync(t => t.Status == Domain.Enums.TaskItemStatus.Completed);

        // Dept distribution
        var deptDistribution = await _db.Departments
            .Select(d => new DeptEmployeeCount
            {
                DepartmentName = d.Name,
                Count = d.Employees.Count(e => !e.IsDeleted)
            })
            .Where(d => d.Count > 0)
            .ToListAsync();

        // Recent activities (from operation logs)
        var recentActivities = await _db.OperationLogs
            .OrderByDescending(l => l.CreatedAt)
            .Take(10)
            .Select(l => new RecentActivity
            {
                Type = l.Action,
                Description = l.Description ?? "",
                Username = l.Username,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<DashboardResponse>.Ok(new DashboardResponse
        {
            TotalEmployees = totalEmployees,
            ActiveTasks = activeTasks,
            PendingApprovals = pendingApprovals,
            UnreadNotices = unreadNotices,
            TaskCompletionTrend = taskTrend,
            ApprovalTrend = approvalTrend,
            TaskDistribution = new TaskStatusDistribution { Todo = todoCount, InProgress = inProgressCount, Done = doneCount },
            DeptEmployeeDistribution = deptDistribution,
            RecentActivities = recentActivities
        });
    }

    public async Task<ApiResponse<TaskStatisticsResponse>> GetTaskStatisticsAsync(string? period)
    {
        var now = DateTime.UtcNow;
        var days = period switch
        {
            "7d" => 7,
            "30d" => 30,
            "90d" => 90,
            _ => 30
        };
        var startDate = now.AddDays(-days);

        var query = _db.Tasks.AsQueryable();
        var total = await query.CountAsync();
        var completed = await query.CountAsync(t => t.Status == Domain.Enums.TaskItemStatus.Completed);
        var todayDate = DateOnly.FromDateTime(now);
        var overdue = await query.CountAsync(t => t.DueDate.HasValue && t.DueDate < todayDate && t.Status != Domain.Enums.TaskItemStatus.Completed);
        var completionRate = total > 0 ? (double)completed / total * 100 : 0;

        // Avg completion days
        var avgDays = await query
            .Where(t => t.CompletedAt.HasValue && t.CreatedAt < t.CompletedAt)
            .AverageAsync(t => EF.Functions.DateDiffDay(t.CreatedAt, t.CompletedAt!.Value));

        // Monthly trend
        var monthlyTrend = await query
            .Where(t => t.CompletedAt.HasValue && t.CompletedAt >= startDate)
            .GroupBy(t => t.CompletedAt!.Value.Date)
            .Select(g => new TrendPoint { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
            .OrderBy(t => t.Date)
            .ToListAsync();

        // Priority distribution
        var priorityDist = await query
            .GroupBy(t => t.Priority)
            .Select(g => new PriorityDistribution { Priority = g.Key.ToString(), Count = g.Count() })
            .ToListAsync();

        return ApiResponse<TaskStatisticsResponse>.Ok(new TaskStatisticsResponse
        {
            Total = total,
            Completed = completed,
            Overdue = overdue,
            CompletionRate = Math.Round(completionRate, 1),
            AvgCompletionDays = Math.Round(avgDays, 1),
            MonthlyTrend = monthlyTrend,
            PriorityDistribution = priorityDist
        });
    }

    public async Task<ApiResponse<ApprovalStatisticsResponse>> GetApprovalStatisticsAsync(string? period)
    {
        var now = DateTime.UtcNow;
        var days = period switch { "7d" => 7, "30d" => 30, "90d" => 90, _ => 30 };
        var startDate = now.AddDays(-days);

        var total = await _db.Approvals.CountAsync();
        var approved = await _db.Approvals.CountAsync(a => a.Status == Domain.Enums.ApprovalStatus.Approved);
        var rejected = await _db.Approvals.CountAsync(a => a.Status == Domain.Enums.ApprovalStatus.Rejected);
        var pending = await _db.Approvals.CountAsync(a => a.Status == Domain.Enums.ApprovalStatus.Pending);
        var approvalRate = total > 0 ? (double)approved / total * 100 : 0;

        // Monthly trend
        var monthlyTrend = await _db.Approvals
            .Where(a => a.CreatedAt >= startDate)
            .GroupBy(a => a.CreatedAt.Date)
            .Select(g => new TrendPoint { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
            .OrderBy(t => t.Date)
            .ToListAsync();

        return ApiResponse<ApprovalStatisticsResponse>.Ok(new ApprovalStatisticsResponse
        {
            Total = total,
            Approved = approved,
            Rejected = rejected,
            Pending = pending,
            ApprovalRate = Math.Round(approvalRate, 1),
            AvgApprovalHours = 0, // Would need record-level calculation
            MonthlyTrend = monthlyTrend
        });
    }

    public async Task<ApiResponse<OrgOverviewResponse>> GetOrgOverviewAsync()
    {
        var totalDepts = await _db.Departments.CountAsync();
        var totalEmployees = await _db.Employees.CountAsync();

        var deptDist = await _db.Departments
            .Select(d => new DeptEmployeeCount { DepartmentName = d.Name, Count = d.Employees.Count(e => !e.IsDeleted) })
            .Where(d => d.Count > 0)
            .ToListAsync();

        var positionDist = await _db.Employees
            .GroupBy(e => e.Position ?? "未设置")
            .Select(g => new PositionDistribution { Position = g.Key, Count = g.Count() })
            .ToListAsync();

        var statusDist = await _db.Employees
            .GroupBy(e => e.Status)
            .Select(g => new StatusDistribution { Status = g.Key.ToString(), Count = g.Count() })
            .ToListAsync();

        return ApiResponse<OrgOverviewResponse>.Ok(new OrgOverviewResponse
        {
            TotalDepartments = totalDepts,
            TotalEmployees = totalEmployees,
            DeptDistribution = deptDist,
            PositionDistribution = positionDist,
            StatusDistribution = statusDist
        });
    }
}
