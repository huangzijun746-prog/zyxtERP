import request from './request'

export interface DepartmentItem {
  id: number
  name: string
  code?: string
  parentId?: number
  companyId: number
  managerId?: number
  managerName?: string
  sort: number
  level: number
  path?: string
  description?: string
  employeeCount: number
  children: DepartmentItem[]
  createdAt: string
}

export interface CreateDepartmentParams {
  name: string
  code?: string
  parentId?: number
  companyId: number
  managerId?: number
  sort: number
  description?: string
}

export interface UpdateDepartmentParams {
  name: string
  code?: string
  parentId?: number
  managerId?: number
  sort: number
  description?: string
}

export function getDepartmentTree() {
  return request.get<any, DepartmentItem[]>('/departments')
}

export function getDepartment(id: number) {
  return request.get<any, DepartmentItem>(`/departments/${id}`)
}

export function createDepartment(params: CreateDepartmentParams) {
  return request.post('/departments', params)
}

export function updateDepartment(id: number, params: UpdateDepartmentParams) {
  return request.put(`/departments/${id}`, params)
}

export function deleteDepartment(id: number) {
  return request.delete(`/departments/${id}`)
}
