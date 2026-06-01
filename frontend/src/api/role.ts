import request from './request'

export interface RoleItem {
  id: number
  name: string
  code: string
  description?: string
  isSystem: boolean
  userCount: number
  createdAt: string
}

export interface CreateRoleParams {
  name: string
  code: string
  description?: string
}

export interface UpdateRoleParams {
  name: string
  description?: string
}

export interface PermissionItem {
  id: number
  name: string
  code: string
  group: string
}

export interface PermissionGroup {
  group: string
  permissions: PermissionItem[]
}

export function getRoleList() {
  return request.get<any, RoleItem[]>('/roles')
}

export function getRole(id: number) {
  return request.get<any, RoleItem>(`/roles/${id}`)
}

export function createRole(params: CreateRoleParams) {
  return request.post<any, RoleItem>('/roles', params)
}

export function updateRole(id: number, params: UpdateRoleParams) {
  return request.put<any, RoleItem>(`/roles/${id}`, params)
}

export function deleteRole(id: number) {
  return request.delete(`/roles/${id}`)
}

export function getRolePermissions(roleId: number) {
  return request.get<any, PermissionItem[]>(`/roles/${roleId}/permissions`)
}

export function assignRolePermissions(roleId: number, permissionIds: number[]) {
  return request.put(`/roles/${roleId}/permissions`, permissionIds)
}

export function getAllPermissions() {
  return request.get<any, PermissionGroup[]>('/roles/permissions/all')
}
