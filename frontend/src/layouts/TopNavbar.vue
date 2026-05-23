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
              <el-avatar :size="48" :icon="UserFilled" style="background:linear-gradient(135deg,#6366f1,#8b5cf6)" />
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
  if (cmd === 'settings') router.push('/profile')
}
</script>

<style lang="scss" scoped>
.nebula-nav {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 60px;
  padding: 0 20px;
  background: rgba(13, 13, 28, 0.85);
  backdrop-filter: blur(32px);
  -webkit-backdrop-filter: blur(32px);
  border: 1px solid rgba(255, 255, 255, 0.06);
  border-radius: 18px;
  gap: 16px;
}

// ========== Left ==========
.nav-left { display: flex; align-items: center; gap: 14px; flex-shrink: 0; }
.nav-icon-btn {
  width: 34px; height: 34px;
  display: flex; align-items: center; justify-content: center;
  border-radius: 10px;
  cursor: pointer;
  color: rgba(255,255,255,0.55);
  transition: all 0.2s;
  position: relative;
  &:hover { background: rgba(255,255,255,0.04); color: rgba(255,255,255,0.9); }
}
.nav-breadcrumb {
  font-size: 13px; color: rgba(255,255,255,0.35);
  .crumb-active { color: rgba(255,255,255,0.8); font-weight: 500; }
  .crumb-sep { margin: 0 6px; color: rgba(255,255,255,0.15); }
}

// ========== Right ==========
.nav-right { display: flex; align-items: center; gap: 6px; flex-shrink: 0; }

// Search
.search-box {
  display: flex; align-items: center; gap: 8px;
  background: rgba(255,255,255,0.04);
  border: 1px solid rgba(255,255,255,0.06);
  border-radius: 22px;
  padding: 6px 14px;
  margin-right: 6px;
  color: rgba(255,255,255,0.4);
  transition: all 0.2s;
  &:focus-within { border-color: rgba(255,255,255,0.12); background: rgba(255,255,255,0.06); }
}
.search-input {
  background: none; border: none; outline: none;
  color: #fff; font-size: 13px; width: 140px;
  &::placeholder { color: rgba(255,255,255,0.25); }
}
.search-kbd {
  font-size: 10px; color: rgba(255,255,255,0.2);
  border: 1px solid rgba(255,255,255,0.1); border-radius: 4px;
  padding: 1px 5px; letter-spacing: 0.5px;
}

// Notify
.notify-btn { position: relative; }
.notify-dot {
  position: absolute; top: 4px; right: 4px;
  background: #f43f5e; color: #fff;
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
  border-radius: 22px;
  cursor: pointer;
  transition: all 0.2s;
  margin-left: 4px;
  &:hover { background: rgba(255,255,255,0.04); }
}
.pill-avatar { background: linear-gradient(135deg, #6366f1, #8b5cf6); flex-shrink: 0; }
.pill-name { font-size: 13px; color: rgba(255,255,255,0.75); font-weight: 500; max-width: 90px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.pill-arrow { color: rgba(255,255,255,0.3); }

// ========== Notify popover ==========
.notify-panel { padding: 4px 0; }
.notify-head {
  display: flex; justify-content: space-between; align-items: center;
  padding: 10px 16px 12px;
  border-bottom: 1px solid rgba(255,255,255,0.06);
  font-size: 14px; color: #fff;
}
.notify-mark { font-size: 12px; color: #6366f1; cursor: pointer; font-weight: 400; }
.notify-row {
  display: flex; gap: 10px; padding: 10px 16px; cursor: pointer;
  transition: background 0.15s;
  &:hover { background: rgba(255,255,255,0.03); }
  &.unread { background: rgba(99,102,241,0.06); }
}
.notify-avatar {
  width: 28px; height: 28px; border-radius: 8px;
  display: flex; align-items: center; justify-content: center;
  color: #fff; flex-shrink: 0;
}
.notify-info { flex: 1; min-width: 0; }
.notify-msg { font-size: 12px; color: rgba(255,255,255,0.8); line-height: 1.4; }
.notify-time { font-size: 11px; color: rgba(255,255,255,0.3); margin-top: 3px; }
.notify-empty {
  text-align: center;
  padding: 24px 0;
  color: rgba(255,255,255,0.3);
  font-size: 13px;
}

// ========== User dropdown ==========
.user-drop-panel { min-width: 220px; }
.ud-header { display: flex; align-items: center; gap: 12px; padding: 14px 16px 10px; }
.ud-info { flex: 1; }
.ud-name { font-size: 14px; font-weight: 600; color: #fff; }
.ud-email { font-size: 12px; color: rgba(255,255,255,0.35); margin-top: 2px; }
.ud-divider { height: 1px; background: rgba(255,255,255,0.06); margin: 4px 12px; }
</style>
