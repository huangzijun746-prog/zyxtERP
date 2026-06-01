<template>
  <div class="stats-grid" :class="`stats-${role}`">
    <div
      v-for="stat in stats"
      :key="stat.id"
      class="stat-tile"
      @mouseenter="hoveredCard = stat.id"
      @mouseleave="hoveredCard = null"
    >
      <div class="tile-label">{{ stat.label }}</div>
      <div class="tile-value">
        <AnimatedNumber :target="stat.value" :duration="1200" :decimals="stat.decimals" />
        <span class="tile-unit">{{ stat.unit }}</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, onMounted } from 'vue'
import { getProducts } from '@/api/product'
import { getStockList, getWarehouses, getChecks } from '@/api/inventory'
import AnimatedNumber from './AnimatedNumber.vue'

const userInfo = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}') } catch { return {} }
})
const roles = computed<string[]>(() => userInfo.value.roles || [])
const isSuperAdmin = computed(() => roles.value.includes('超级管理员'))
const isAdmin = computed(() => roles.value.includes('管理员') && !isSuperAdmin.value)
const role = computed(() => isSuperAdmin.value ? 'super' : isAdmin.value ? 'admin' : 'user')

const hoveredCard = ref<string | null>(null)
const stats = ref<{ id: string; label: string; value: number; unit: string; decimals: number }[]>([])

onMounted(async () => {
  if (isSuperAdmin.value || isAdmin.value) {
    stats.value = [
      { id: 'products', label: '商品总数', value: 0, unit: '款', decimals: 0 },
      { id: 'stock', label: '库存总量', value: 0, unit: '件', decimals: 0 },
      { id: 'warehouse', label: '仓库数量', value: 0, unit: '个', decimals: 0 },
      { id: 'lowStock', label: '低库存预警', value: 0, unit: '项', decimals: 0 },
      { id: 'checks', label: '盘点任务', value: 0, unit: '项', decimals: 0 },
    ]
    try {
      const [products, allStock, lowStock, warehouses, checks] = await Promise.all([
        getProducts({ page: 1, pageSize: 1 }),
        getStockList({ page: 1, pageSize: 1 }),
        getStockList({ page: 1, pageSize: 1, lowStockOnly: true }),
        getWarehouses({ page: 1, pageSize: 1 }),
        getChecks({ page: 1, pageSize: 1 }),
      ])
      stats.value[0].value = products.total
      stats.value[1].value = allStock.total
      stats.value[2].value = warehouses.total
      stats.value[3].value = lowStock.total
      stats.value[4].value = checks.total
    } catch { /* ignore */ }
  } else {
    stats.value = [
      { id: 'tasks', label: '我的任务', value: 0, unit: '项', decimals: 0 },
      { id: 'pending', label: '待我审批', value: 0, unit: '条', decimals: 0 },
      { id: 'notices', label: '未读通知', value: 0, unit: '条', decimals: 0 },
      { id: 'files', label: '共享文件', value: 0, unit: '个', decimals: 0 },
      { id: 'done', label: '本周完成', value: 0, unit: '项', decimals: 0 },
    ]
  }
})
</script>

<style lang="scss" scoped>
.stats-grid {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 14px;
}

.stat-tile {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 12px;
  padding: 20px;
  transition: all 0.2s;

  &:hover {
    border-color: #ccc;
    box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  }
}

.tile-value {
  font-size: 28px;
  font-weight: 800;
  color: #1a1a1a;
  letter-spacing: -0.5px;
  line-height: 1.2;
  display: flex;
  align-items: baseline;
  gap: 3px;
}
.tile-unit {
  font-size: 13px;
  font-weight: 500;
  color: #999;
}
.tile-label {
  font-size: 12px;
  color: #999;
  margin-bottom: 6px;
}

@media (max-width: 1100px) {
  .stats-grid { grid-template-columns: repeat(3, 1fr); }
}
@media (max-width: 700px) {
  .stats-grid { grid-template-columns: repeat(2, 1fr); }
}
</style>
