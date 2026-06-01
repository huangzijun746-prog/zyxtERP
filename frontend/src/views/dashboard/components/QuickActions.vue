<template>
  <div class="glass-panel quick-panel">
    <div class="panel-head">
      <h3 class="panel-title">快捷操作</h3>
    </div>
    <div class="quick-grid" :class="`quick-${role}`">
      <button
        v-for="act in actions"
        :key="act.label"
        class="quick-btn"
        @click="go(act.route)"
      >
        <div class="qb-icon">
          <el-icon :size="20"><component :is="act.icon" /></el-icon>
        </div>
        <span class="qb-label">{{ act.label }}</span>
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import {
  Plus, Top, Bottom, DocumentAdd, TrendCharts, User,
  List, Bell, FolderAdd, Upload, DataAnalysis,
} from '@element-plus/icons-vue'

const router = useRouter()

const userInfo = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}') } catch { return {} }
})
const roles = computed<string[]>(() => userInfo.value.roles || [])
const isSuperAdmin = computed(() => roles.value.includes('超级管理员'))
const isAdmin = computed(() => roles.value.includes('管理员') && !isSuperAdmin.value)
const role = computed(() => isSuperAdmin.value ? 'super' : isAdmin.value ? 'admin' : 'user')

interface Action { label: string; icon: any; route: string }

const superActions: Action[] = [
  { label: '新增商品', icon: Plus, route: '/product/list' },
  { label: '入库操作', icon: Top, route: '/inventory/stock-in' },
  { label: '出库操作', icon: Bottom, route: '/inventory/stock-out' },
  { label: '发起审批', icon: DocumentAdd, route: '/approval/list' },
  { label: '添加员工', icon: User, route: '/organization/employees' },
  { label: '数据报表', icon: TrendCharts, route: '/statistics/overview' },
]

const adminActions: Action[] = [
  { label: '新增商品', icon: Plus, route: '/product/list' },
  { label: '入库操作', icon: Top, route: '/inventory/stock-in' },
  { label: '出库操作', icon: Bottom, route: '/inventory/stock-out' },
  { label: '发起审批', icon: DocumentAdd, route: '/approval/list' },
  { label: '添加员工', icon: User, route: '/organization/employees' },
  { label: '数据报表', icon: TrendCharts, route: '/statistics/overview' },
]

const userActions: Action[] = [
  { label: '新建任务', icon: List, route: '/task/list' },
  { label: '发起审批', icon: DocumentAdd, route: '/approval/list' },
  { label: '查看公告', icon: Bell, route: '/notice/list' },
  { label: '上传文件', icon: Upload, route: '/file' },
]

const actions = computed(() => {
  if (isSuperAdmin.value) return superActions
  if (isAdmin.value) return adminActions
  return userActions
})

function go(route: string) {
  if (route) router.push(route)
}
</script>

<style lang="scss" scoped>
.glass-panel {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 12px;
  padding: 22px 24px;
  &:hover { border-color: #ddd; }
}
.panel-head {
  display: flex; justify-content: space-between; align-items: center;
  margin-bottom: 16px;
}
.panel-title { font-size: 15px; font-weight: 700; color: #1a1a1a; margin: 0; }

.quick-grid {
  display: grid;
  gap: 12px;
  &.quick-super,
  &.quick-admin { grid-template-columns: repeat(6, 1fr); }
  &.quick-user  { grid-template-columns: repeat(4, 1fr); }
}
.quick-btn {
  display: flex; flex-direction: column; align-items: center; gap: 10px;
  padding: 18px 10px 14px;
  background: #fafafa;
  border: 1px solid #f0f0f0;
  border-radius: 12px;
  cursor: pointer;
  font-family: inherit;
  transition: all 0.2s;

  &:hover {
    background: #f0f0f0;
    border-color: #ddd;
    transform: translateY(-2px);
  }
  &:active { transform: translateY(0); }
}
.qb-icon {
  width: 44px; height: 44px;
  border-radius: 10px;
  background: #1a1a1a;
  color: #fff;
  display: flex; align-items: center; justify-content: center;
  transition: transform 0.2s;
}
.quick-btn:hover .qb-icon { transform: scale(1.05); }
.qb-label {
  font-size: 12px; font-weight: 500; color: #333;
}

@media (max-width: 900px) {
  .quick-grid {
    &.quick-super,
    &.quick-admin { grid-template-columns: repeat(3, 1fr); }
    &.quick-user  { grid-template-columns: repeat(2, 1fr); }
  }
}
</style>
