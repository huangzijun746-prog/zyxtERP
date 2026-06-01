// ==========================================
//  统一类型定义 — 与后端 Entity / DTO 对齐
// ==========================================

// ---- 通用 ----
export interface ApiResponse<T = unknown> {
  code: number
  message: string
  data: T
  timestamp: string
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
}

export interface PageParams {
  page?: number
  pageSize?: number
  keyword?: string
}

// ---- 组织架构 ----
export interface Department {
  id: number
  name: string
  parentId?: number
  sort: number
  headId?: number
  headName?: string
  children: Department[]
  createdAt: string
}

export interface Employee {
  id: number
  name: string
  gender: number
  phone?: string
  email?: string
  departmentId: number
  departmentName?: string
  position?: string
  status: number
  hiredDate?: string
  userId?: number
  createdAt: string
}

// ---- 用户 / 角色 / 权限 ----
export interface UserInfo {
  id: number
  username: string
  email?: string
  phone?: string
  avatar?: string
  permissions: string[]
  menus: MenuInfo[]
}

export interface MenuInfo {
  id: number
  parentId?: number
  name: string
  path?: string
  component?: string
  icon?: string
  sort: number
  type?: string
  permission?: string
  children: MenuInfo[]
}

export interface Role {
  id: number
  name: string
  code: string
  description?: string
  createdAt: string
}

export interface Permission {
  id: number
  name: string
  code: string
  module: string
}

// ---- 任务协同 ----
export interface TaskItem {
  id: number
  title: string
  description?: string
  assigneeId?: number
  assigneeName?: string
  priority: number
  status: number
  progress: number
  dueDate?: string
  tags?: string[]
  createdAt: string
}

export interface TaskComment {
  id: number
  taskId: number
  content: string
  userId: number
  userName: string
  createdAt: string
}

// ---- 审批流程 ----
export interface Approval {
  id: number
  type: number
  title: string
  content?: string
  applicantId: number
  applicantName: string
  status: number
  currentStep?: number
  createdAt: string
}

export interface ApprovalStep {
  id: number
  approvalId: number
  approverId: number
  approverName: string
  stepOrder: number
  status: number
  comment?: string
  handledAt?: string
}

// ---- 公告通知 ----
export interface Notice {
  id: number
  title: string
  content: string
  type: number
  level: number
  publisherId: number
  publisherName: string
  publishScope: number
  createdAt: string
}

// ---- 文件管理 ----
export interface FolderItem {
  id: number
  name: string
  parentId?: number
  ownerType: number
  ownerId: number
  children: FolderItem[]
  createdAt: string
}

export interface FileItem {
  id: number
  name: string
  size: number
  type: string
  folderId: number
  uploaderId: number
  uploaderName: string
  downloadCount: number
  createdAt: string
}

// ---- 日志 ----
export interface OperationLog {
  id: number
  userId: number
  userName: string
  module: string
  action: string
  description: string
  ip?: string
  createdAt: string
}

export interface LoginLog {
  id: number
  userId: number
  userName: string
  ip?: string
  device?: string
  result: number
  createdAt: string
}

// ---- 考勤 ----
export interface AttendanceRecord {
  id: number
  employeeId: number
  employeeName: string
  checkInTime?: string
  checkOutTime?: string
  status: string
  createdAt: string
}

// ---- 即时通讯 ----
export interface Message {
  id: number
  senderId: number
  senderName: string
  receiverId?: number
  content: string
  contentType: number
  isRead: boolean
  createdAt: string
}
