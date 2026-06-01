<template>
  <!-- Admin / Super Admin: Inventory distribution pie chart -->
  <div v-if="isAdmin || isSuperAdmin" class="glass-panel chart-panel">
    <div class="panel-head">
      <h3 class="panel-title">库存分布概览</h3>
      <p class="panel-sub">各仓库库存占比</p>
    </div>
    <div ref="chartRef" class="chart-stage"></div>
    <div v-if="isEmpty" class="chart-empty-overlay">暂无库存数据</div>
  </div>

  <!-- Regular User: Quick task guide card -->
  <div v-else class="glass-panel guide-panel">
    <div class="panel-head">
      <h3 class="panel-title">快速入门</h3>
      <p class="panel-sub">常用功能入口</p>
    </div>
    <div class="guide-grid">
      <div class="guide-card" v-for="g in guides" :key="g.title" @click="$router.push(g.route)">
        <div class="guide-icon" :style="{ background: g.bg }">
          <el-icon :size="22"><component :is="g.icon" /></el-icon>
        </div>
        <div class="guide-info">
          <div class="guide-title">{{ g.title }}</div>
          <div class="guide-desc">{{ g.desc }}</div>
        </div>
        <el-icon class="guide-arrow"><ArrowRight /></el-icon>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, onMounted, onUnmounted, nextTick } from 'vue'
import { ArrowRight } from '@element-plus/icons-vue'
import { List, DocumentChecked, Bell, Folder } from '@element-plus/icons-vue'
import * as echarts from 'echarts'
import { getStockList } from '@/api/inventory'

const userInfo = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}') } catch { return {} }
})
const roles = computed<string[]>(() => userInfo.value.roles || [])
const isSuperAdmin = computed(() => roles.value.includes('超级管理员'))
const isAdmin = computed(() => roles.value.includes('管理员') && !isSuperAdmin.value)

// === Inventory chart (admin roles) ===
const chartRef = ref<HTMLDivElement | null>(null)
let chart: echarts.ECharts | null = null
const isEmpty = ref(false)

async function fetchData() {
  try {
    const stock = await getStockList({ page: 1, pageSize: 200 })
    if (stock.items.length === 0) {
      isEmpty.value = true
      return { names: [] as string[], values: [] as number[] }
    }
    const stockByWh = new Map<string, number>()
    stock.items.forEach(s => {
      const name = s.warehouseName || `仓库#${s.warehouseId}`
      stockByWh.set(name, (stockByWh.get(name) || 0) + s.quantity)
    })
    return {
      names: Array.from(stockByWh.keys()),
      values: Array.from(stockByWh.values()),
    }
  } catch {
    isEmpty.value = true
    return { names: [], values: [] }
  }
}

function buildOption(names: string[], values: number[]): echarts.EChartsOption {
  const total = values.reduce((a, b) => a + b, 0)
  return {
    tooltip: {
      trigger: 'item',
      backgroundColor: '#fff',
      borderColor: '#e8e8e8',
      textStyle: { color: '#1a1a1a', fontSize: 12, fontFamily: 'inherit' },
      formatter: (p: any) => `${p.name}: ${p.value} 件 (${total > 0 ? ((p.value / total) * 100).toFixed(1) : 0}%)`,
    },
    series: [{
      type: 'pie',
      radius: ['55%', '80%'],
      center: ['50%', '48%'],
      avoidLabelOverlap: false,
      itemStyle: { borderRadius: 4, borderColor: '#fff', borderWidth: 2 },
      label: {
        show: true,
        position: 'outside',
        color: '#666',
        fontSize: 12,
        fontFamily: 'inherit',
      },
      emphasis: {
        label: { show: true, fontSize: 14, fontWeight: 'bold' },
        scaleSize: 6,
      },
      data: names.map((n, i) => ({ name: n, value: values[i] })),
      color: ['#1a1a1a', '#555', '#888', '#aaa', '#ccc', '#e0e0e0', '#f0f0f0', '#f5f5f5'],
    }],
  }
}

async function initChart() {
  if (!chartRef.value) return
  const { names, values } = await fetchData()
  if (names.length === 0) return
  chart = echarts.init(chartRef.value, undefined, { devicePixelRatio: 2 })
  chart.setOption(buildOption(names, values))
}

let observer: ResizeObserver
onMounted(() => {
  if (isAdmin.value || isSuperAdmin.value) {
    nextTick(initChart)
    observer = new ResizeObserver(() => chart?.resize())
    if (chartRef.value) observer.observe(chartRef.value)
  }
})
onUnmounted(() => { observer?.disconnect(); chart?.dispose() })

// === User guide cards ===
const guides = [
  { title: '任务协同', desc: '查看和创建任务', icon: List, route: '/task/list', bg: '#1a1a1a' },
  { title: '审批中心', desc: '发起和审批流程', icon: DocumentChecked, route: '/approval/list', bg: '#444' },
  { title: '公告通知', desc: '查看最新通知', icon: Bell, route: '/notice/list', bg: '#888' },
  { title: '文件共享', desc: '上传和查看文件', icon: Folder, route: '/file', bg: '#aaa' },
]
</script>

<style lang="scss" scoped>
.glass-panel {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 12px;
  padding: 22px 24px;
  &:hover { border-color: #ddd; }
}
.panel-head { margin-bottom: 8px; }
.panel-title { font-size: 15px; font-weight: 700; color: #1a1a1a; margin: 0; }
.panel-sub { font-size: 11px; color: #999; margin: 3px 0 0; }

// Chart
.chart-stage { width: 100%; height: 300px; position: relative; }
.chart-empty-overlay {
  position: absolute; top: 50%; left: 50%;
  transform: translate(-50%, -50%);
  color: #bbb; font-size: 14px; pointer-events: none; z-index: 2;
}

// Guide cards
.guide-panel {
  .panel-head { margin-bottom: 14px; }
}
.guide-grid {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.guide-card {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 14px 16px;
  border: 1px solid #f0f0f0;
  border-radius: 10px;
  cursor: pointer;
  transition: all 0.2s;
  &:hover { background: #fafafa; border-color: #e0e0e0; }
}
.guide-icon {
  width: 40px; height: 40px;
  border-radius: 8px;
  color: #fff;
  display: flex; align-items: center; justify-content: center;
  flex-shrink: 0;
}
.guide-info { flex: 1; min-width: 0; }
.guide-title { font-size: 14px; font-weight: 600; color: #1a1a1a; }
.guide-desc { font-size: 12px; color: #999; margin-top: 2px; }
.guide-arrow { color: #ccc; font-size: 14px; flex-shrink: 0; }
</style>
