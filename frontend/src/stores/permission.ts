import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { MenuInfo } from '@/api/auth'

export const usePermissionStore = defineStore('permission', () => {
  const menus = ref<MenuInfo[]>([])
  const permissions = ref<string[]>([])

  function setFromStorage() {
    const raw = localStorage.getItem('user_info')
    if (raw) {
      try {
        const info = JSON.parse(raw)
        menus.value = info.menus || []
        permissions.value = info.permissions || []
      } catch { /* ignore */ }
    }
  }

  function hasPermission(code: string): boolean {
    return permissions.value.includes(code)
  }

  // Init from localStorage
  setFromStorage()

  return { menus, permissions, setFromStorage, hasPermission }
})
