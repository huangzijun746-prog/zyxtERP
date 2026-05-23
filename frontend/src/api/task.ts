import request from './request'

export interface TaskItem {
  id: number
  title: string
  description?: string
  assigneeId?: number
  assigneeName?: string
  assigneeAvatar?: string
  reporterId: number
  reporterName?: string
  departmentId?: number
  departmentName?: string
  priority: number
  status: number
  progress: number
  startDate?: string
  dueDate?: string
  completedAt?: string
  tags?: string
  commentCount: number
  parentTaskId?: number
  subTasks: TaskItem[]
  createdAt: string
  updatedAt: string
}

export interface TaskComment {
  id: number
  taskId: number
  userId: number
  username?: string
  avatar?: string
  content: string
  parentId?: number
  replies: TaskComment[]
  createdAt: string
}

export interface TaskQuery {
  page?: number
  pageSize?: number
  keyword?: string
  status?: number
  priority?: number
  assigneeId?: number
  departmentId?: number
  myTasks?: boolean
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export interface CreateTaskParams {
  title: string
  description?: string
  assigneeId?: number
  departmentId?: number
  priority?: number
  startDate?: string
  dueDate?: string
  tags?: string
}

export interface UpdateTaskParams extends CreateTaskParams {
  status: number
  progress: number
}

export function getTaskList(query: TaskQuery) {
  return request.get<any, PageResult<TaskItem>>('/tasks', { params: query })
}

export function getTask(id: number) {
  return request.get<any, TaskItem>(`/tasks/${id}`)
}

export function createTask(params: CreateTaskParams) {
  return request.post('/tasks', params)
}

export function updateTask(id: number, params: UpdateTaskParams) {
  return request.put(`/tasks/${id}`, params)
}

export function deleteTask(id: number) {
  return request.delete(`/tasks/${id}`)
}

export function updateTaskStatus(id: number, status: number) {
  return request.put(`/tasks/${id}/status`, { status })
}

export function getTaskComments(taskId: number) {
  return request.get<any, TaskComment[]>(`/tasks/${taskId}/comments`)
}

export function addTaskComment(taskId: number, content: string, parentId?: number) {
  return request.post(`/tasks/${taskId}/comments`, { content, parentId })
}

export function getMyTasks() {
  return request.get<any, TaskItem[]>('/tasks/my-tasks')
}
