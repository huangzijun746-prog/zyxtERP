<template>
  <div class="nebula-sidebar-inner">
    <!-- Logo -->
    <div class="sidebar-brand" :class="{ collapsed: isCollapse }">
      <div class="brand-mark">
        <svg viewBox="0 0 36 36" width="32" height="32" fill="none">
          <defs>
            <linearGradient id="brandGrad" x1="0" y1="0" x2="36" y2="36">
              <stop stop-color="#444" /><stop offset="1" stop-color="#666" />
            </linearGradient>
          </defs>
          <rect width="36" height="36" rx="10" fill="url(#brandGrad)" />
          <path d="M10 13.5l8-5 8 5v9l-8 5-8-5v-9z" stroke="#fff" stroke-width="1.8" fill="none" stroke-linejoin="round" />
          <circle cx="18" cy="15.5" r="3.5" fill="#fff" opacity="0.9" />
        </svg>
      </div>
      <span v-show="!isCollapse" class="brand-name">织云</span>
    </div>

    <!-- 动态菜单（根据角色权限渲染） -->
    <el-menu
      :default-active="route.path"
      :collapse="isCollapse"
      :collapse-transition="false"
      background-color="transparent"
      text-color="#aaa"
      active-text-color="#fff"
      class="nav-menu"
    >
      <template v-for="item in permissionStore.menus" :key="item.id">
        <!-- 目录：有子菜单 -->
        <el-sub-menu
          v-if="item.type === 'Directory' && item.children?.length"
          :index="String(item.id)"
          :popper-class="isCollapse ? 'nav-popper' : ''"
        >
          <template #title>
            <div class="menu-item">
              <el-icon class="menu-item-icon"><component :is="iconMap[item.icon ?? ''] || MenuIcon" /></el-icon>
              <span class="menu-item-label">{{ item.name }}</span>
            </div>
          </template>
          <el-menu-item
            v-for="child in item.children"
            :key="child.id"
            :index="'/' + resolveMenuPath(item, child)"
            @click="go('/' + resolveMenuPath(item, child))"
          >
            {{ child.name }}
          </el-menu-item>
        </el-sub-menu>

        <!-- 顶级菜单项 -->
        <el-menu-item
          v-else-if="item.type !== 'Button'"
          :index="normalizePath(item.path)"
          @click="go(normalizePath(item.path))"
        >
          <div class="menu-item">
            <el-icon class="menu-item-icon"><component :is="iconMap[item.icon ?? ''] || MenuIcon" /></el-icon>
            <span class="menu-item-label">{{ item.name }}</span>
          </div>
        </el-menu-item>
      </template>
    </el-menu>

    <!-- 底部用户信息 -->
    <div class="sidebar-user" :class="{ collapsed: isCollapse }" @click="go('/profile')">
      <el-avatar :size="34" :icon="UserFilled" class="user-avatar-mini" />
      <div v-show="!isCollapse" class="user-meta">
        <div class="user-name-text">{{ username }}</div>
        <div class="user-status">{{ userRole }}</div>
      </div>
      <div v-show="!isCollapse" class="user-status-dot"></div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  HomeFilled, UserFilled, DocumentChecked,
  DataAnalysis, Setting, Grid,
  Goods, Box, Shop, Monitor, Sell, Brush,
  OfficeBuilding, List, Bell, Folder, Document,
  Menu as MenuIcon,
} from '@element-plus/icons-vue'
import { usePermissionStore } from '@/stores/permission'
import type { MenuInfo } from '@/api/auth'

defineProps<{ isCollapse: boolean }>()
defineEmits<{ toggle: [] }>()

const router = useRouter()
const route = useRoute()
const permissionStore = usePermissionStore()

const iconMap: Record<string, any> = {
  HomeFilled, OfficeBuilding, List, DocumentChecked,
  Bell, Folder, Setting, Document, DataAnalysis,
  Goods, Box, Shop, Monitor, Sell, Brush,
  Grid, UserFilled,
}

const username = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}').username || 'User' } catch { return 'User' }
})

const userRole = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}').roleName || '' } catch { return '' }
})

// Ensure path starts with exactly one "/"
function normalizePath(path?: string): string {
  return '/' + (path || '').replace(/^\/+|\/+$/g, '')
}

// Resolve full path: parent path + child path
function resolveMenuPath(parent: MenuInfo, child: MenuInfo): string {
  const parentPath = (parent.path || '').replace(/^\/+|\/+$/g, '')
  const childPath = (child.path || '').replace(/^\/+|\/+$/g, '')
  return parentPath ? `${parentPath}/${childPath}` : childPath
}

function go(path: string) {
  if (path) router.push(path)
}
</script>

<style lang="scss" scoped>
.nebula-sidebar-inner {
  height: 100%;
  display: flex;
  flex-direction: column;
  background: #1a1a1a;
  overflow: hidden;
}

// ========== Brand ==========
.sidebar-brand {
  height: 60px;
  display: flex;
  align-items: center;
  padding: 0 18px;
  gap: 10px;
  border-bottom: 1px solid #2a2a2a;
  flex-shrink: 0;
  &.collapsed { justify-content: center; padding: 0; }
}
.brand-mark { display: flex; align-items: center; flex-shrink: 0; }
.brand-name {
  font-size: 17px;
  font-weight: 700;
  color: #fff;
  letter-spacing: -0.3px;
  white-space: nowrap;
}

// ========== Menu ==========
.nav-menu {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  border-right: none !important;
  background: transparent !important;
  padding: 10px 8px;

  :deep(.el-menu-item),
  :deep(.el-sub-menu__title) {
    height: 40px;
    line-height: 40px;
    margin: 2px 0;
    border-radius: 8px;
    font-size: 13px;
    color: #aaa !important;
    transition: all 0.15s;

    &:hover {
      color: #fff !important;
      background: #2a2a2a !important;
    }
  }

  :deep(.el-menu-item.is-active) {
    color: #fff !important;
    background: #333 !important;
    font-weight: 600;
  }

  :deep(.el-sub-menu__icon-arrow) {
    color: #999 !important;
  }

  :deep(.el-menu--inline) {
    background: transparent !important;
    .el-menu-item {
      padding-left: 54px !important;
      height: 36px;
      line-height: 36px;
      font-size: 12px;
    }
  }
}

.menu-item {
  display: flex;
  align-items: center;
  gap: 10px;
  position: relative;
}
.menu-item-icon { font-size: 18px; flex-shrink: 0; }
.menu-item-label { white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }

// ========== User footer ==========
.sidebar-user {
  padding: 12px 14px;
  border-top: 1px solid #2a2a2a;
  display: flex;
  align-items: center;
  gap: 10px;
  cursor: pointer;
  flex-shrink: 0;
  transition: background 0.15s;
  &:hover { background: #222; }
  &.collapsed { justify-content: center; padding: 12px; }
}
.user-avatar-mini {
  background: #444;
  flex-shrink: 0;
}
.user-meta { flex: 1; min-width: 0; }
.user-name-text { font-size: 13px; color: #eee; font-weight: 500; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.user-status { font-size: 11px; color: #999; margin-top: 1px; }
.user-status-dot {
  width: 8px; height: 8px;
  border-radius: 50%;
  background: #4CAF50;
}

// ========== Popper ==========
:deep(.nav-popper) {
  background: #1a1a1a !important;
  border: 1px solid #333 !important;
  border-radius: 10px !important;
  padding: 6px !important;

  .el-menu--popup {
    background: transparent !important;
  }
  .el-menu-item {
    color: #aaa !important;
    border-radius: 6px;
    margin: 2px 4px;
    &:hover {
      color: #fff !important;
      background: #2a2a2a !important;
    }
  }
}
</style>
