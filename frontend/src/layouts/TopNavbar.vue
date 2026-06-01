<template>
  <div class="nebula-nav">
    <!-- Left -->
    <div class="nav-left">
      <div class="nav-icon-btn" @click="$emit('toggleSidebar')">
        <el-icon :size="18"><component :is="isCollapse ? 'Expand' : 'Fold'" /></el-icon>
      </div>
      <div class="nav-breadcrumb">
        <span v-for="(item, i) in breadcrumbs" :key="i">
          <span v-if="i > 0" class="crumb-sep">/</span>
          <span :class="{ 'crumb-active': i === breadcrumbs.length - 1 }">{{ item.title }}</span>
        </span>
      </div>
    </div>

    <!-- Right -->
    <div class="nav-right">
      <!-- Search -->
      <div class="search-box">
        <el-icon :size="15"><Search /></el-icon>
        <input v-model="searchText" placeholder="搜索..." class="search-input" />
        <kbd class="search-kbd">⌘K</kbd>
      </div>

      <!-- Icons -->
      <el-tooltip content="全屏" placement="bottom" :show-after="500">
        <div class="nav-icon-btn" @click="toggleFullscreen">
          <el-icon :size="17"><FullScreen /></el-icon>
        </div>
      </el-tooltip>

      <el-popover trigger="click" placement="bottom-end" :width="340" :offset="16" popper-class="notify-popper">
        <template #reference>
          <div class="nav-icon-btn notify-btn">
            <el-icon :size="17"><Bell /></el-icon>
            <span v-if="unreadCount" class="notify-dot">{{ unreadCount > 9 ? '9+' : unreadCount }}</span>
          </div>
        </template>
        <div class="notify-panel">
          <div class="notify-head">
            <strong>通知</strong>
            <span class="notify-mark">全部已读</span>
          </div>
          <div v-if="notices.length === 0" class="notify-empty">暂无通知</div>
          <div v-for="n in notices" :key="n.id" class="notify-row" :class="{ unread: !n.read }">
            <div class="notify-avatar" :style="{ background: n.color }">
              <el-icon :size="14"><component :is="n.icon" /></el-icon>
            </div>
            <div class="notify-info">
              <div class="notify-msg">{{ n.text }}</div>
              <div class="notify-time">{{ n.time }}</div>
            </div>
          </div>
        </div>
      </el-popover>

      <!-- User -->
      <el-dropdown trigger="click" placement="bottom-end" :offset="16" popper-class="user-popper" @command="handleCmd">
        <div class="user-pill">
          <el-avatar :size="30" :icon="UserFilled" class="pill-avatar" />
          <span class="pill-name">{{ username }}</span>
          <el-icon :size="14" class="pill-arrow"><ArrowDown /></el-icon>
        </div>
        <template #dropdown>
          <div class="user-drop-panel">
            <div class="ud-header">
              <el-avatar :size="48" :icon="UserFilled" style="background:#333" />
              <div class="ud-info">
                <div class="ud-name">{{ username }}</div>
                <div class="ud-email">{{ userEmail }}</div>
              </div>
            </div>
            <div class="ud-divider"></div>
            <el-dropdown-menu>
              <el-dropdown-item command="profile"><el-icon><User /></el-icon>个人中心</el-dropdown-item>
              <el-dropdown-item command="settings"><el-icon><Setting /></el-icon>账号设置</el-dropdown-item>
              <el-dropdown-item command="logout" divided><el-icon><SwitchButton /></el-icon>退出登录</el-dropdown-item>
            </el-dropdown-menu>
          </div>
        </template>
      </el-dropdown>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  Fold, Expand, Search, Bell, FullScreen,
  ArrowDown, UserFilled, User, Setting, SwitchButton, DocumentChecked,
} from '@element-plus/icons-vue'
import { useAuthStore } from '@/stores/auth'
import { useFullscreen } from '@/composables/useFullscreen'

defineProps<{ isCollapse: boolean }>()
defineEmits<{ toggleSidebar: [] }>()

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()
const { toggle: toggleFullscreen } = useFullscreen()

const searchText = ref('')
const unreadCount = ref(0)

const username = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}').username || 'User' } catch { return 'User' }
})
const userEmail = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}').email || 'user@nebula.io' } catch { return 'user@nebula.io' }
})

const breadcrumbs = computed(() =>
  route.matched.filter(r => r.meta.title).map(r => ({ title: r.meta.title as string }))
)

const notices = ref<{ id: number; read: boolean; text: string; time: string; icon: any; color: string }[]>([])

function handleCmd(cmd: string) {
  if (cmd === 'logout') authStore.logout().then(() => router.push('/auth'))
  if (cmd === 'profile') router.push('/profile')
  if (cmd === 'settings') router.push('/profile?tab=security')
}
</script>

<style lang="scss" scoped>
.nebula-nav {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 60px;
  padding: 0 20px;
  background: #fff;
  gap: 16px;
}

// ========== Left ==========
.nav-left { display: flex; align-items: center; gap: 14px; flex-shrink: 0; }
.nav-icon-btn {
  width: 34px; height: 34px;
  display: flex; align-items: center; justify-content: center;
  border-radius: 8px;
  cursor: pointer;
  color: #666;
  transition: all 0.15s;
  position: relative;
  &:hover { background: #f0f0f0; color: #1a1a1a; }
}
.nav-breadcrumb {
  font-size: 13px; color: #999;
  .crumb-active { color: #1a1a1a; font-weight: 500; }
  .crumb-sep { margin: 0 6px; color: #ccc; }
}

// ========== Right ==========
.nav-right { display: flex; align-items: center; gap: 6px; flex-shrink: 0; }

// Search
.search-box {
  display: flex; align-items: center; gap: 8px;
  background: #f5f5f5;
  border: 1px solid #e8e8e8;
  border-radius: 20px;
  padding: 6px 14px;
  margin-right: 6px;
  color: #999;
  transition: all 0.15s;
  &:focus-within { border-color: #ccc; background: #fff; }
}
.search-input {
  background: none; border: none; outline: none;
  color: #1a1a1a; font-size: 13px; width: 140px;
  &::placeholder { color: #bbb; }
}
.search-kbd {
  font-size: 10px; color: #bbb;
  border: 1px solid #e0e0e0; border-radius: 4px;
  padding: 1px 5px;
}

// Notify
.notify-btn { position: relative; }
.notify-dot {
  position: absolute; top: 4px; right: 4px;
  background: #1a1a1a; color: #fff;
  font-size: 10px; font-weight: 700;
  min-width: 16px; height: 16px;
  border-radius: 8px;
  display: flex; align-items: center; justify-content: center;
  padding: 0 4px;
}

// User pill
.user-pill {
  display: flex; align-items: center; gap: 8px;
  padding: 4px 10px 4px 4px;
  border-radius: 20px;
  cursor: pointer;
  transition: all 0.15s;
  margin-left: 4px;
  &:hover { background: #f0f0f0; }
}
.pill-avatar { background: #1a1a1a; flex-shrink: 0; }
.pill-name { font-size: 13px; color: #333; font-weight: 500; max-width: 90px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.pill-arrow { color: #999; }

// ========== Notify popover ==========
.notify-panel { padding: 4px 0; }
.notify-head {
  display: flex; justify-content: space-between; align-items: center;
  padding: 10px 16px 12px;
  border-bottom: 1px solid #f0f0f0;
  font-size: 14px; color: #1a1a1a;
}
.notify-mark { font-size: 12px; color: #666; cursor: pointer; font-weight: 400; }
.notify-row {
  display: flex; gap: 10px; padding: 10px 16px; cursor: pointer;
  transition: background 0.15s;
  &:hover { background: #f5f5f5; }
  &.unread { background: #fafafa; }
}
.notify-avatar {
  width: 28px; height: 28px; border-radius: 8px;
  display: flex; align-items: center; justify-content: center;
  color: #fff; flex-shrink: 0;
}
.notify-info { flex: 1; min-width: 0; }
.notify-msg { font-size: 12px; color: #333; line-height: 1.4; }
.notify-time { font-size: 11px; color: #999; margin-top: 3px; }
.notify-empty {
  text-align: center;
  padding: 24px 0;
  color: #999;
  font-size: 13px;
}

// ========== User dropdown ==========
.user-drop-panel { min-width: 220px; }
.ud-header { display: flex; align-items: center; gap: 12px; padding: 14px 16px 10px; }
.ud-info { flex: 1; }
.ud-name { font-size: 14px; font-weight: 600; color: #1a1a1a; }
.ud-email { font-size: 12px; color: #999; margin-top: 2px; }
.ud-divider { height: 1px; background: #f0f0f0; margin: 4px 12px; }
</style>
