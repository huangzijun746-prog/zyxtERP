import request from './request'

export interface AttendanceRecord {
  id: number
  employeeId: number
  employeeName: string
  departmentName?: string
  checkInTime: string
  checkOutTime?: string
  checkInLocation?: string
  checkOutLocation?: string
  remark?: string
  status: string
  createdAt: string
}

export interface AttendanceQuery {
  page?: number
  pageSize?: number
  employeeId?: number
  departmentId?: number
  startDate?: string
  endDate?: string
}

export interface AttendanceStats {
  workDays: number
  onTimeDays: number
  lateDays: number
  absentDays: number
  onTimeRate: number
  recentRecords: AttendanceRecord[]
}

export function checkIn(employeeId: number, location?: string) {
  return request.post('/attendance/check-in', { employeeId, location })
}

export function checkOut(attendanceId: number) {
  return request.post(`/attendance/check-out/${attendanceId}`)
}

export function getAttendanceRecords(params: AttendanceQuery) {
  return request.get('/attendance/records', { params })
}

export function getTodayStatus(employeeId: number) {
  return request.get('/attendance/today', { params: { employeeId } })
}

export function getAttendanceStats(employeeId: number, period?: string) {
  return request.get('/attendance/stats', { params: { employeeId, period } })
}
