import request from './request'

export interface LogQueryParams {
  page?: number
  pageSize?: number
  module?: string
  action?: string
  username?: string
  isSuccess?: boolean
  startTime?: string
  endTime?: string
  keyword?: string
}

export interface OperationLogItem {
  id: number
  userId?: number
  username?: string
  module: string
  action: string
  description?: string
  targetType?: string
  targetId?: number
  requestUrl?: string
  requestMethod?: string
  ipAddress?: string
  userAgent?: string
  elapsedMs?: number
  isSuccess: boolean
  errorMessage?: string
  createdAt: string
}

export interface LoginLogItem {
  id: number
  userId?: number
  username?: string
  loginType: string
  isSuccess: boolean
  failReason?: string
  ipAddress?: string
  userAgent?: string
  location?: string
  createdAt: string
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export function getOperationLogs(params: LogQueryParams) {
  return request.get<any, PageResult<OperationLogItem>>('/logs/operation', { params })
}

export function getOperationLogDetail(id: number) {
  return request.get<any, OperationLogItem>(`/logs/operation/${id}`)
}

export function getLoginLogs(params: LogQueryParams) {
  return request.get<any, PageResult<LoginLogItem>>('/logs/login', { params })
}
