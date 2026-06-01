<template>
  <div class="glass-panel activity-panel">
    <div class="panel-head">
      <h3 class="panel-title">{{ panelTitle }}</h3>
      <span class="panel-link" @click="$router.push(moreRoute)">查看全部 &rarr;</span>
    </div>
    <div class="activity-list">
      <div v-if="items.length === 0" class="activity-empty">{{ emptyText }}</div>
      <div v-for="(item, i) in items" :key="item.id" class="activity-row" :style="{ animationDelay: `${i * 0.06}s` }">
        <div class="act-dot" :class="item.dotClass"></div>
        <div class="act-body">
          <div class="act-title">
            <strong>{{ item.title }}</strong>
            {{ item.action }}
          </div>
          <div class="act-time">{{ item.time }}</div>
        </div>
        <span class="act-tag" :class="item.tagClass">{{ item.tag }}</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, onMounted } from 'vue'
import { getTransactions } from '@/api/inventory'

const userInfo = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}') } catch { return {} }
})
const roles = computed<string[]>(() => userInfo.value.roles || [])
const isSuperAdmin = computed(() => roles.value.includes('超级管理员'))
const isAdmin = computed(() => roles.value.includes('管理员') && !isSuperAdmin.value)

const panelTitle = computed(() => {
  if (isSuperAdmin.value || isAdmin.value) return '最近库存动态'
  return '最近动态'
})
const moreRoute = computed(() => {
  if (isSuperAdmin.value || isAdmin.value) return '/inventory/stock-in'
  return '/task/list'
})
const emptyText = computed(() => {
  if (isSuperAdmin.value || isAdmin.value) return '暂无库存动态'
  return '暂无最近动态'
})

const items = ref<any[]>([])

onMounted(async () => {
  if (isSuperAdmin.value || isAdmin.value) {
    try {
      const res = await getTransactions({ page: 1, pageSize: 8 })
      items.value = res.items.map((t: any) => {
        const isIn = t.type === 0 || t.typeName === '入库'
        const isOut = t.type === 1 || t.typeName === '出库'
        const time = t.createdAt ? new Date(t.createdAt).toLocaleString('zh-CN') : ''
        return {
          id: t.id,
          title: t.skuCode || t.productName || `SKU#${t.productSKUId}`,
          action: `${t.typeName || '变动'} ${t.quantity} 件`,
          time,
          dotClass: isIn ? 'dot-in' : isOut ? 'dot-out' : 'dot-transfer',
          tag: isIn ? '入库' : isOut ? '出库' : '调拨',
          tagClass: isIn ? 'tag-in' : isOut ? 'tag-out' : 'tag-transfer',
        }
      })
    } catch { /* ignore */ }
  } else {
    // Regular user: show placeholder activity items
    items.value = [
      { id: 1, title: '日报提交', action: '待审批', time: '今天 10:30', dotClass: 'dot-in', tag: '审批', tagClass: 'tag-in' },
      { id: 2, title: '请假申请', action: '已通过', time: '昨天 16:20', dotClass: 'dot-out', tag: '已办', tagClass: 'tag-out' },
      { id: 3, title: '系统公告', action: '新版上线通知', time: '前天 09:00', dotClass: 'dot-transfer', tag: '通知', tagClass: 'tag-transfer' },
    ]
  }
})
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
  margin-bottom: 14px;
}
.panel-title { font-size: 15px; font-weight: 700; color: #1a1a1a; margin: 0; }
.panel-link { font-size: 12px; color: #666; cursor: pointer; &:hover { color: #1a1a1a; } }

.activity-list { display: flex; flex-direction: column; }
.activity-row {
  display: flex; align-items: center; gap: 12px;
  padding: 10px 0;
  border-bottom: 1px solid #f5f5f5;
  animation: fadeSlideIn 0.4s ease both;
  &:last-child { border-bottom: none; }
}
@keyframes fadeSlideIn {
  from { opacity: 0; transform: translateY(6px); }
  to { opacity: 1; transform: translateY(0); }
}

.act-dot {
  width: 8px; height: 8px; border-radius: 50%; flex-shrink: 0;
  &.dot-in { background: #333; }
  &.dot-out { background: #999; }
  &.dot-transfer { background: #ccc; }
}
.act-body { flex: 1; min-width: 0; }
.act-title {
  font-size: 13px; color: #333; line-height: 1.4;
  strong { color: #1a1a1a; font-weight: 600; }
}
.act-time { font-size: 11px; color: #bbb; margin-top: 2px; }
.act-tag {
  font-size: 11px; padding: 2px 8px; border-radius: 10px; flex-shrink: 0;
  &.tag-in { background: #f0f0f0; color: #333; }
  &.tag-out { background: #f5f5f5; color: #999; }
  &.tag-transfer { background: #fafafa; color: #666; }
}
.activity-empty { text-align: center; padding: 32px 0; color: #ccc; font-size: 13px; }
</style>
