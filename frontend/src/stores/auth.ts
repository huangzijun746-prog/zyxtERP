import { defineStore } from 'pinia'
import { ref } from 'vue'
import { login as loginApi, logout as logoutApi, type LoginParams, type UserInfo } from '@/api/auth'
import { setToken, removeToken, setRefreshToken, removeRefreshToken } from '@/utils/token'
import { usePermissionStore } from './permission'

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem('access_token'))
  const loading = ref(false)
  const showProfileCompletion = ref(false)
  const userInfo = ref<UserInfo | null>(null)

  // Init from storage
  const raw = localStorage.getItem('user_info')
  if (raw) {
    try { userInfo.value = JSON.parse(raw) } catch { /* ignore */ }
  }

  async function login(params: LoginParams) {
    loading.value = true
    try {
      const res = await loginApi(params)
      setToken(res.accessToken)
      setRefreshToken(res.refreshToken)
      token.value = res.accessToken
      userInfo.value = res.user
      localStorage.setItem('user_info', JSON.stringify(res.user))
      // Sync permissions
      const permStore = usePermissionStore()
      permStore.menus = res.user.menus || []
      permStore.permissions = res.user.permissions || []
      if (!res.user.phone && !res.user.email) {
        showProfileCompletion.value = true
      }
      return true
    } finally {
      loading.value = false
    }
  }

  async function logout() {
    try {
      await logoutApi()
    } finally {
      removeToken()
      removeRefreshToken()
      token.value = null
      userInfo.value = null
      localStorage.removeItem('user_info')
    }
  }

  return { token, loading, userInfo, showProfileCompletion, login, logout }
})
