import request from './request'

export interface LoginParams {
  username: string
  password: string
}

export interface RegisterParams {
  username: string
  phone: string
  code: string
  password: string
  confirmPassword: string
  roleId?: number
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
  children: MenuInfo[]
}

export interface UserInfo {
  id: number
  username: string
  email?: string
  phone?: string
  avatar?: string
  gender?: string
  birthday?: string
  joinDate?: string
  position?: string
  employeeNo?: string
  permissions: string[]
  menus: MenuInfo[]
  roleName?: string
  roles?: string[]
}

export interface LoginResult {
  accessToken: string
  refreshToken: string
  expiresIn: number
  user: UserInfo
}

export function login(params: LoginParams) {
  return request.post<any, LoginResult>('/auth/login', params)
}

export function register(params: RegisterParams) {
  return request.post('/auth/register', params)
}

export function refreshToken(token: string) {
  return request.post('/auth/refresh-token', { refreshToken: token })
}

export function logout() {
  return request.post('/auth/logout')
}

export function getCurrentUser() {
  return request.get<any, UserInfo>('/auth/current-user')
}

export interface UserListItem {
  id: number
  username: string
  email?: string
  phone?: string
  isActive: boolean
  roleName?: string
  roleId?: number
  createdAt: string
}

export function upgradeUserRole(userId: number, roleId: number) {
  return request.put(`/auth/users/${userId}/role`, { roleId })
}

export function getUsers() {
  return request.get<any, UserListItem[]>('/auth/users')
}

export function deactivateAccount(password: string) {
  return request.post('/auth/deactivate', { password })
}

export interface UpdateProfileParams {
  phone?: string
  email?: string
  gender?: string
  birthday?: string
}

export function updateProfile(params: UpdateProfileParams) {
  return request.put<any, UserInfo>('/auth/profile', params)
}
