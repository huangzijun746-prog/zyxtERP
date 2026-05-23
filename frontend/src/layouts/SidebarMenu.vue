<template>
  <div class="nebula-sidebar-inner">
    <!-- Logo -->
    <div class="sidebar-brand" :class="{ collapsed: isCollapse }">
      <div class="brand-mark">
        <svg viewBox="0 0 36 36" width="32" height="32" fill="none">
          <defs>
            <linearGradient id="brandGrad" x1="0" y1="0" x2="36" y2="36">
              <stop stop-color="#6366f1" /><stop offset="1" stop-color="#a78bfa" />
            </linearGradient>
          </defs>
          <rect width="36" height="36" rx="10" fill="url(#brandGrad)" />
          <path d="M10 13.5l8-5 8 5v9l-8 5-8-5v-9z" stroke="#fff" stroke-width="1.8" fill="none" stroke-linejoin="round" />
          <circle cx="18" cy="15.5" r="3.5" fill="#fff" opacity="0.9" />
        </svg>
      </div>
      <span v-show="!isCollapse" class="brand-name">Nebula</span>
    </div>

    <!-- 菜单 -->
    <el-menu
      :default-active="route.path"
      :collapse="isCollapse"
      :collapse-transition="false"
      background-color="transparent"
      text-color="rgba(255,255,255,0.58)"
      active-text-color="#fff"
      class="nav-menu"
    >
      <template v-for="item in menuList" :key="item.key">
        <el-sub-menu
          v-if="item.children?.length"
          :index="item.key"
          :popper-class="isCollapse ? 'nav-popper' : ''"
        >
          <template #title>
            <div class="menu-item">
              <el-icon class="menu-item-icon"><component :is="item.icon" /></el-icon>
              <span class="menu-item-label">{{ item.label }}</span>
              <span v-if="item.badge" class="menu-badge">{{ item.badge }}</span>
            </div>
          </template>
          <el-menu-item
            v-for="child in item.children"
            :key="child.key"
            :index="child.route || child.key"
            @click="go(child.route)"
          >
            {{ child.label }}
          </el-menu-item>
        </el-sub-menu>

        <el-menu-item v-else :index="item.route || item.key" @click="go(item.route)">
          <div class="menu-item">
            <el-icon class="menu-item-icon"><component :is="item.icon" /></el-icon>
            <span class="menu-item-label">{{ item.label }}</span>
            <span v-if="item.badge" class="menu-badge">{{ item.badge }}</span>
          </div>
        </el-menu-item>
      </template>
    </el-menu>

    <!-- 底部用户信息 -->
    <div class="sidebar-user" :class="{ collapsed: isCollapse }" @click="go('/profile')">
      <el-avatar :size="34" :icon="UserFilled" class="user-avatar-mini" />
      <div v-show="!isCollapse" class="user-meta">
        <div class="user-name-text">{{ username }}</div>
        <div class="user-status">在线</div>
      </div>
      <div v-show="!isCollapse" class="user-status-dot"></div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  HomeFilled, UserFilled, List, DocumentChecked,
  Bell, FolderOpened, DataAnalysis, Setting, Grid, ChatDotRound,
} from '@element-plus/icons-vue'

defineProps<{ isCollapse: boolean }>()
defineEmits<{ toggle: [] }>()

const router = useRouter()
const route = useRoute()

const username = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}').username || 'User' } catch { return 'User' }
})

interface MenuItem {
  key: string
  label: string
  icon: any
  route?: string
  badge?: string
  children?: MenuItem[]
}

const menuList: MenuItem[] = [
  { key: '/dashboard', label: '工作台', icon: HomeFilled, route: '/dashboard' },
  {
    key: 'org', label: '组织架构', icon: Grid,
    children: [
      { key: 'dept', label: '部门管理', icon: Grid, route: '/organization/departments' },
      { key: 'emp', label: '员工管理', icon: UserFilled, route: '/organization/employees' },
      { key: 'contacts', label: '通讯录', icon: ChatDotRound, route: '/organization/contacts' },
    ],
  },
  { key: '/task/list', label: '任务协同', icon: List, route: '/task/list' },
  { key: '/approval/list', label: '审批中心', icon: DocumentChecked, route: '/approval/list' },
  { key: '/notice/list', label: '消息通知', icon: Bell, route: '/notice/list' },
  { key: '/file/manage', label: '文件中心', icon: FolderOpened, route: '/file/manage' },
  { key: '/statistics/overview', label: '数据统计', icon: DataAnalysis, route: '/statistics/overview' },
  {
    key: 'settings', label: '系统设置', icon: Setting,
    children: [
      { key: 'roles', label: '角色权限', icon: Setting, route: '/system/roles' },
      { key: 'logs', label: '操作日志', icon: Setting, route: '/log/operation' },
    ],
  },
]

function go(path?: string) {
  if (path) router.push(path)
}
</script>

<style lang="scss" scoped>
.nebula-sidebar-inner {
  height: 100%;
  display: flex;
  flex-direction: column;
  background: rgba(13, 13, 28, 0.85);
  backdrop-filter: blur(32px);
  -webkit-backdrop-filter: blur(32px);
  border: 1px solid rgba(255, 255, 255, 0.06);
  border-radius: 18px;
  overflow: hidden;
}

// ========== Brand ==========
.sidebar-brand {
  height: 60px;
  display: flex;
  align-items: center;
  padding: 0 18px;
  gap: 10px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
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
    border-radius: 10px;
    font-size: 13px;
    transition: all 0.2s cubic-bezier(0.16, 1, 0.3, 1);

    &:hover {
      color: rgba(255, 255, 255, 0.9) !important;
      background: rgba(255, 255, 255, 0.05) !important;
    }
  }

  :deep(.el-menu-item.is-active) {
    color: #fff !important;
    background: rgba(99, 102, 241, 0.2) !important;
    font-weight: 600;
    box-shadow: 0 0 20px rgba(99, 102, 241, 0.1);
  }

  :deep(.el-sub-menu__icon-arrow) {
    color: rgba(255, 255, 255, 0.3) !important;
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
.menu-badge {
  margin-left: auto;
  background: #f43f5e;
  color: #fff;
  font-size: 10px;
  font-weight: 700;
  padding: 1px 6px;
  border-radius: 8px;
  line-height: 1.4;
  min-width: 18px;
  text-align: center;
}

// ========== User footer ==========
.sidebar-user {
  padding: 12px 14px;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
  display: flex;
  align-items: center;
  gap: 10px;
  cursor: pointer;
  flex-shrink: 0;
  transition: background 0.2s;
  &:hover { background: rgba(255, 255, 255, 0.03); }
  &.collapsed { justify-content: center; padding: 12px; }
}
.user-avatar-mini {
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  flex-shrink: 0;
}
.user-meta { flex: 1; min-width: 0; }
.user-name-text { font-size: 13px; color: #fff; font-weight: 500; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.user-status { font-size: 11px; color: rgba(255,255,255,0.55); margin-top: 1px; }
.user-status-dot {
  width: 8px; height: 8px;
  border-radius: 50%;
  background: #10b981;
  box-shadow: 0 0 8px rgba(16, 185, 129, 0.5);
}

// ========== Popper ==========
:deep(.nav-popper) {
  background: rgba(18, 18, 34, 0.96) !important;
  backdrop-filter: blur(40px) !important;
  border: 1px solid rgba(255, 255, 255, 0.08) !important;
  border-radius: 14px !important;
  padding: 6px !important;

  .el-menu--popup {
    background: transparent !important;
  }
  .el-menu-item {
    color: rgba(255,255,255,0.7) !important;
    border-radius: 8px;
    margin: 2px 4px;
    &:hover {
      color: #fff !important;
      background: rgba(255,255,255,0.08) !important;
    }
  }
}
</style>
