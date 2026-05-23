import request from './request'

export interface RoleInfo {
  id: number
  name: string
  code: string
}

export interface EmployeeItem {
  id: number
  employeeNo: string
  name: string
  gender: number
  phone?: string
  email?: string
  avatar?: string
  departmentId: number
  departmentName?: string
  position?: string
  entryDate?: string
  status: number
  education?: string
  workYears?: number
  roles: RoleInfo[]
  userId?: number
  createdAt: string
}

export interface EmployeeQuery {
  page?: number
  pageSize?: number
  keyword?: string
  departmentId?: number
  status?: number
}

export interface PageResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export interface CreateEmployeeParams {
  name: string
  gender: number
  departmentId: number
  position?: string
  phone?: string
  email?: string
  idCard?: string
  birthday?: string
  entryDate: string
  education?: string
  emergencyContact?: string
  emergencyPhone?: string
}

export interface UpdateEmployeeParams extends CreateEmployeeParams {
  status: number
  workYears?: number
}

export interface ImportResult {
  successCount: number
  failCount: number
  errors: string[]
}

export function getEmployeeList(query: EmployeeQuery) {
  return request.get<any, PageResult<EmployeeItem>>('/employees', { params: query })
}

export function getEmployee(id: number) {
  return request.get<any, EmployeeItem>(`/employees/${id}`)
}

export function createEmployee(params: CreateEmployeeParams) {
  return request.post('/employees', params)
}

export function updateEmployee(id: number, params: UpdateEmployeeParams) {
  return request.put(`/employees/${id}`, params)
}

export function deleteEmployee(id: number) {
  return request.delete(`/employees/${id}`)
}

export function getEmployeeRoles(employeeId: number) {
  return request.get<any, RoleInfo[]>(`/employees/${employeeId}/roles`)
}

export function assignEmployeeRoles(employeeId: number, roleIds: number[]) {
  return request.put(`/employees/${employeeId}/roles`, roleIds)
}

export function importEmployees(file: File) {
  const form = new FormData()
  form.append('file', file)
  return request.post<any, ImportResult>('/employees/import', form, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
}

export function exportEmployees(query: EmployeeQuery) {
  return request.get('/employees/export', {
    params: query,
    responseType: 'blob',
  })
}
