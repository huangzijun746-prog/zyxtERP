import axios, { type AxiosInstance, type InternalAxiosRequestConfig } from 'axios'
import { getToken, setToken, getRefreshToken, setRefreshToken, removeToken } from '@/utils/token'

export interface ApiResponse<T = any> {
  code: number
  message: string
  data: T
  timestamp: string
}

export interface LoginResult {
  accessToken: string
  refreshToken: string
  expiresIn: number
}

const request: AxiosInstance = axios.create({
  baseURL: '/api/v1',
  timeout: 15000,
})

let isRefreshing = false
let refreshQueue: Array<(token: string | null) => void> = []

function clearAuthAndRedirect() {
  removeToken()
  localStorage.removeItem('user_info')
  if (window.location.pathname !== '/auth') {
    window.location.href = '/auth'
  }
}

async function refreshAccessToken(): Promise<string | null> {
  const refresh = getRefreshToken()
  if (!refresh) return null

  try {
    const { data: body } = await axios.post<ApiResponse<LoginResult>>(
      '/api/v1/auth/refresh-token',
      { refreshToken: refresh },
      { timeout: 15000 }
    )
    if (body.code !== 200 || !body.data?.accessToken) return null

    setToken(body.data.accessToken)
    setRefreshToken(body.data.refreshToken)
    return body.data.accessToken
  } catch {
    return null
  }
}

function notifyRefreshWaiters(token: string | null) {
  refreshQueue.forEach((cb) => cb(token))
  refreshQueue = []
}

async function obtainAccessToken(): Promise<string | null> {
  if (isRefreshing) {
    return new Promise((resolve) => {
      refreshQueue.push(resolve)
    })
  }

  isRefreshing = true
  try {
    const token = await refreshAccessToken()
    notifyRefreshWaiters(token)
    return token
  } finally {
    isRefreshing = false
  }
}

request.interceptors.request.use(
  (config) => {
    const token = getToken()
    if (token && config.headers) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

request.interceptors.response.use(
  (response) => {
    const body: ApiResponse = response.data
    if (body.code !== 200) {
      if (body.code === 401) {
        clearAuthAndRedirect()
      }
      return Promise.reject(new Error(body.message || '请求失败'))
    }
    return body.data
  },
  async (error) => {
    const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean }
    const status = error.response?.status

    if (status === 401 && originalRequest && !originalRequest._retry) {
      const isAuthEndpoint = originalRequest.url?.includes('/auth/login')
        || originalRequest.url?.includes('/auth/register')
        || originalRequest.url?.includes('/auth/refresh-token')

      if (!isAuthEndpoint) {
        originalRequest._retry = true
        const newToken = await obtainAccessToken()
        if (newToken) {
          originalRequest.headers.Authorization = `Bearer ${newToken}`
          return request(originalRequest)
        }
        clearAuthAndRedirect()
      }
    }

    const message = error.response?.data?.message || error.message
    return Promise.reject(new Error(message))
  }
)

export default request
