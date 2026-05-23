import request from './request'

export interface DashboardData {
  totalEmployees: number
  activeTasks: number
  pendingApprovals: number
  unreadNotices: number
  taskCompletionTrend: TrendPoint[]
  approvalTrend: TrendPoint[]
  taskDistribution: TaskDistribution
  deptEmployeeDistribution: DeptCount[]
  recentActivities: RecentActivity[]
}

export interface TrendPoint {
  date: string
  count: number
}

export interface TaskDistribution {
  todo: number
  inProgress: number
  done: number
}

export interface DeptCount {
  departmentName: string
  count: number
}

export interface RecentActivity {
  type: string
  description: string
  username?: string
  createdAt: string
}

export interface TaskStatistics {
  total: number
  completed: number
  overdue: number
  completionRate: number
  avgCompletionDays: number
  monthlyTrend: TrendPoint[]
  priorityDistribution: { priority: string; count: number }[]
}

export interface ApprovalStatistics {
  total: number
  approved: number
  rejected: number
  pending: number
  approvalRate: number
  avgApprovalHours: number
  monthlyTrend: TrendPoint[]
}

export interface OrgOverview {
  totalDepartments: number
  totalEmployees: number
  deptDistribution: DeptCount[]
  positionDistribution: { position: string; count: number }[]
  statusDistribution: { status: string; count: number }[]
}

export function getDashboard() {
  return request.get<any, DashboardData>('/statistics/dashboard')
}

export function getTaskStatistics(period?: string) {
  return request.get<any, TaskStatistics>('/statistics/tasks', { params: { period } })
}

export function getApprovalStatistics(period?: string) {
  return request.get<any, ApprovalStatistics>('/statistics/approvals', { params: { period } })
}

export function getOrgOverview() {
  return request.get<any, OrgOverview>('/statistics/org')
}
