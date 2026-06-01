<template>
  <div class="hero-card">
    <div class="hero-content">
      <div class="hero-text">
        <div class="hero-greeting">
          <span>{{ greeting }}</span>
          <span class="hero-name">{{ username }}</span>
          <span class="hero-role-tag" :class="roleClass">{{ roleLabel }}</span>
        </div>
        <h1 class="hero-headline">织云协同 ERP</h1>
        <p class="hero-meta">
          {{ dateStr }}
          <template v-if="isAdmin">
            · 商品 <strong>{{ stats.productCount }}</strong> 款
            · 库存预警 <strong class="text-rose">{{ stats.lowStockCount }}</strong> 项
            · 仓库 <strong>{{ stats.warehouseCount }}</strong> 个
          </template>
          <template v-else-if="isUser">
            · 待办任务 <strong>{{ stats.taskCount }}</strong> 项
            · 待审批 <strong class="text-warn">{{ stats.pendingCount }}</strong> 条
          </template>
        </p>
      </div>
      <div class="hero-stats-row">
        <div class="hero-stat" v-for="s in quickStats" :key="s.label">
          <div class="hero-stat-num">{{ s.value }}</div>
          <div class="hero-stat-label">{{ s.label }}</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, onMounted } from 'vue'
import { getProducts } from '@/api/product'
import { getStockList, getWarehouses } from '@/api/inventory'

const userInfo = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}') } catch { return {} }
})
const username = computed(() => userInfo.value.username || 'User')
const roles = computed<string[]>(() => userInfo.value.roles || [])
const isSuperAdmin = computed(() => roles.value.includes('超级管理员'))
const isAdmin = computed(() => roles.value.includes('管理员') && !isSuperAdmin.value)
const isUser = computed(() => !isSuperAdmin.value && !isAdmin.value)

const roleLabel = computed(() => {
  if (isSuperAdmin.value) return '超级管理员'
  if (isAdmin.value) return '管理员'
  return '普通用户'
})
const roleClass = computed(() => {
  if (isSuperAdmin.value) return 'role-super'
  if (isAdmin.value) return 'role-admin'
  return 'role-user'
})

const now = new Date()
const hours = now.getHours()
const greeting = hours < 6 ? '夜深了，' : hours < 9 ? '早上好，' : hours < 12 ? '上午好，' : hours < 14 ? '中午好，' : hours < 18 ? '下午好，' : '晚上好，'
const dateStr = `${now.getFullYear()}年${now.getMonth() + 1}月${now.getDate()}日 星期${['日','一','二','三','四','五','六'][now.getDay()]}`

const stats = ref({ productCount: 0, lowStockCount: 0, warehouseCount: 0, taskCount: 0, pendingCount: 0 })

onMounted(async () => {
  try {
    if (isAdmin.value || isSuperAdmin.value) {
      const [products, lowStock, warehouses] = await Promise.all([
        getProducts({ page: 1, pageSize: 1 }),
        getStockList({ page: 1, pageSize: 1, lowStockOnly: true }),
        getWarehouses({ page: 1, pageSize: 1 }),
      ])
      stats.value.productCount = products.total
      stats.value.lowStockCount = lowStock.total
      stats.value.warehouseCount = warehouses.total
    }
    // User stats are set to placeholder for now (backend APIs not wired)
    stats.value.taskCount = 0
    stats.value.pendingCount = 0
  } catch { /* ignore */ }
})

const quickStats = computed(() => {
  if (isSuperAdmin.value) {
    return [
      { label: '用户总数', value: '-' },
      { label: '商品总数', value: `${stats.value.productCount}` },
      { label: '库存预警', value: `${stats.value.lowStockCount}` },
      { label: '仓库数量', value: `${stats.value.warehouseCount}` },
    ]
  }
  if (isAdmin.value) {
    return [
      { label: '商品总数', value: `${stats.value.productCount}` },
      { label: '库存预警', value: `${stats.value.lowStockCount}` },
      { label: '仓库数量', value: `${stats.value.warehouseCount}` },
      { label: '待审批', value: '-' },
    ]
  }
  return [
    { label: '我的任务', value: `${stats.value.taskCount}` },
    { label: '待审批', value: `${stats.value.pendingCount}` },
    { label: '未读通知', value: '-' },
    { label: '文件数量', value: '-' },
  ]
})
</script>

<style lang="scss" scoped>
.hero-card {
  border-radius: 12px;
  padding: 32px 36px;
  background: #fff;
  border: 1px solid #e8e8e8;
}

.hero-content {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 24px;
}

.hero-text { flex: 1; }

.hero-greeting {
  font-size: 14px;
  color: #666;
  margin-bottom: 6px;
  display: flex;
  align-items: center;
  gap: 8px;
}
.hero-name {
  color: #1a1a1a;
  font-weight: 700;
}
.hero-role-tag {
  font-size: 11px;
  padding: 2px 8px;
  border-radius: 10px;
  font-weight: 500;
  &.role-super { background: #1a1a1a; color: #fff; }
  &.role-admin { background: #f0f0f0; color: #333; }
  &.role-user  { background: #f5f5f5; color: #999; }
}

.hero-headline {
  font-size: 28px;
  font-weight: 800;
  color: #1a1a1a;
  letter-spacing: -0.5px;
  line-height: 1.3;
}

.hero-meta {
  margin-top: 8px;
  font-size: 13px;
  color: #999;
  strong { color: #333; }
}
.text-rose { color: #e53e3e; font-weight: 700; }
.text-warn { color: #e67e22; font-weight: 700; }

.hero-stats-row {
  display: flex;
  gap: 12px;
  flex-shrink: 0;
}
.hero-stat {
  text-align: center;
  min-width: 80px;
  padding: 12px 16px;
  border: 1px solid #f0f0f0;
  border-radius: 10px;
  transition: all 0.2s;
  &:hover { background: #fafafa; }
}
.hero-stat-num {
  font-size: 22px;
  font-weight: 700;
  color: #1a1a1a;
  line-height: 1.2;
}
.hero-stat-label {
  font-size: 11px;
  color: #999;
  margin-top: 2px;
}

@media (max-width: 900px) {
  .hero-content { flex-direction: column; }
  .hero-stats-row { flex-wrap: wrap; }
  .hero-stat { flex: 1; min-width: 70px; }
  .hero-headline { font-size: 22px; }
}
</style>
