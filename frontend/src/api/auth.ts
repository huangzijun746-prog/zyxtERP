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
  permissions: string[]
  menus: MenuInfo[]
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
