using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IStatisticsService
{
    Task<ApiResponse<DashboardResponse>> GetDashboardAsync();
    Task<ApiResponse<TaskStatisticsResponse>> GetTaskStatisticsAsync(string? period);
    Task<ApiResponse<ApprovalStatisticsResponse>> GetApprovalStatisticsAsync(string? period);
    Task<ApiResponse<OrgOverviewResponse>> GetOrgOverviewAsync();
}

public class DashboardResponse
{
    public int TotalEmployees { get; set; }
    public int ActiveTasks { get; set; }
    public int PendingApprovals { get; set; }
    public int UnreadNotices { get; set; }
    public List<TrendPoint> TaskCompletionTrend { get; set; } = [];
    public List<TrendPoint> ApprovalTrend { get; set; } = [];
    public TaskStatusDistribution TaskDistribution { get; set; } = new();
    public List<DeptEmployeeCount> DeptEmployeeDistribution { get; set; } = [];
    public List<RecentActivity> RecentActivities { get; set; } = [];
}

public class TrendPoint
{
    public string Date { get; set; } = "";
    public int Count { get; set; }
}

public class TaskStatusDistribution
{
    public int Todo { get; set; }
    public int InProgress { get; set; }
    public int Done { get; set; }
}

public class DeptEmployeeCount
{
    public string DepartmentName { get; set; } = "";
    public int Count { get; set; }
}

public class RecentActivity
{
    public string Type { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Username { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TaskStatisticsResponse
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Overdue { get; set; }
    public double CompletionRate { get; set; }
    public double AvgCompletionDays { get; set; }
    public List<TrendPoint> MonthlyTrend { get; set; } = [];
    public List<PriorityDistribution> PriorityDistribution { get; set; } = [];
}

public class PriorityDistribution
{
    public string Priority { get; set; } = "";
    public int Count { get; set; }
}

public class ApprovalStatisticsResponse
{
    public int Total { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
    public int Pending { get; set; }
    public double ApprovalRate { get; set; }
    public double AvgApprovalHours { get; set; }
    public List<TrendPoint> MonthlyTrend { get; set; } = [];
}

public class OrgOverviewResponse
{
    public int TotalDepartments { get; set; }
    public int TotalEmployees { get; set; }
    public List<DeptEmployeeCount> DeptDistribution { get; set; } = [];
    public List<PositionDistribution> PositionDistribution { get; set; } = [];
    public List<StatusDistribution> StatusDistribution { get; set; } = [];
}

public class PositionDistribution
{
    public string Position { get; set; } = "";
    public int Count { get; set; }
}

public class StatusDistribution
{
    public string Status { get; set; } = "";
    public int Count { get; set; }
}
