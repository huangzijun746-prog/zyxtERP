import request from './request'

export interface RoleItem {
  id: number
  name: string
  code: string
}

export function getRoleList() {
  return request.get<any, RoleItem[]>('/roles')
}
