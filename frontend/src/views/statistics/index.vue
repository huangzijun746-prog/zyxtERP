<template>
  <div class="stats-page">
    <h2 class="page-title">数据统计</h2>

    <!-- KPI Cards -->
    <el-row :gutter="16" class="kpi-row">
      <el-col :span="6">
        <el-card shadow="hover" class="kpi-card">
          <div class="kpi-label">总员工数</div>
          <div class="kpi-value">{{ dashboard?.totalEmployees ?? 0 }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="hover" class="kpi-card">
          <div class="kpi-label">进行中任务</div>
          <div class="kpi-value accent-blue">{{ dashboard?.activeTasks ?? 0 }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="hover" class="kpi-card">
          <div class="kpi-label">待审批</div>
          <div class="kpi-value accent-orange">{{ dashboard?.pendingApprovals ?? 0 }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="hover" class="kpi-card">
          <div class="kpi-label">未读通知</div>
          <div class="kpi-value accent-red">{{ dashboard?.unreadNotices ?? 0 }}</div>
        </el-card>
      </el-col>
    </el-row>

    <!-- Task statistics detail -->
    <el-card class="section-card">
      <template #header>
        <div class="card-header">
          <span>任务统计</span>
          <el-radio-group v-model="taskPeriod" size="small" @change="loadTaskStats">
            <el-radio-button value="7d">近7天</el-radio-button>
            <el-radio-button value="30d">近30天</el-radio-button>
            <el-radio-button value="90d">近90天</el-radio-button>
          </el-radio-group>
        </div>
      </template>
      <el-row :gutter="16">
        <el-col :span="16">
          <div ref="taskChartRef" class="chart-box"></div>
        </el-col>
        <el-col :span="8">
          <div class="stat-meta">
            <div class="meta-item">
              <span class="meta-label">总任务</span>
              <span class="meta-value">{{ taskStats?.total ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">已完成</span>
              <span class="meta-value success">{{ taskStats?.completed ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">逾期</span>
              <span class="meta-value danger">{{ taskStats?.overdue ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">完成率</span>
              <span class="meta-value">{{ taskStats?.completionRate ?? 0 }}%</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">平均完成天数</span>
              <span class="meta-value">{{ taskStats?.avgCompletionDays ?? 0 }} 天</span>
            </div>
          </div>
        </el-col>
      </el-row>
    </el-card>

    <!-- Approval statistics detail -->
    <el-card class="section-card">
      <template #header>
        <div class="card-header">
          <span>审批统计</span>
          <el-radio-group v-model="approvalPeriod" size="small" @change="loadApprovalStats">
            <el-radio-button value="7d">近7天</el-radio-button>
            <el-radio-button value="30d">近30天</el-radio-button>
            <el-radio-button value="90d">近90天</el-radio-button>
          </el-radio-group>
        </div>
      </template>
      <el-row :gutter="16">
        <el-col :span="16">
          <div ref="approvalChartRef" class="chart-box"></div>
        </el-col>
        <el-col :span="8">
          <div class="stat-meta">
            <div class="meta-item">
              <span class="meta-label">总审批</span>
              <span class="meta-value">{{ approvalStats?.total ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">已通过</span>
              <span class="meta-value success">{{ approvalStats?.approved ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">已驳回</span>
              <span class="meta-value danger">{{ approvalStats?.rejected ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">待审批</span>
              <span class="meta-value warning">{{ approvalStats?.pending ?? 0 }}</span>
            </div>
            <div class="meta-item">
              <span class="meta-label">通过率</span>
              <span class="meta-value">{{ approvalStats?.approvalRate ?? 0 }}%</span>
            </div>
          </div>
        </el-col>
      </el-row>
    </el-card>

    <!-- Organization Overview -->
    <el-card class="section-card">
      <template #header><span>组织概览</span></template>
      <el-row :gutter="16">
        <el-col :span="8">
          <h4>部门分布</h4>
          <div ref="deptChartRef" class="chart-box-small"></div>
        </el-col>
        <el-col :span="8">
          <h4>岗位分布</h4>
          <div ref="positionChartRef" class="chart-box-small"></div>
        </el-col>
        <el-col :span="8">
          <h4>员工状态</h4>
          <div ref="statusChartRef" class="chart-box-small"></div>
        </el-col>
      </el-row>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, nextTick, shallowRef } from 'vue'
import * as echarts from 'echarts'
import { getDashboard, getTaskStatistics, getApprovalStatistics, getOrgOverview, type DashboardData, type TaskStatistics, type ApprovalStatistics, type OrgOverview } from '@/api/statistics'

const dashboard = ref<DashboardData | null>(null)
const taskStats = ref<TaskStatistics | null>(null)
const approvalStats = ref<ApprovalStatistics | null>(null)
const orgOverview = ref<OrgOverview | null>(null)

const taskPeriod = ref('30d')
const approvalPeriod = ref('30d')

const taskChartRef = ref<HTMLDivElement>()
const approvalChartRef = ref<HTMLDivElement>()
const deptChartRef = ref<HTMLDivElement>()
const positionChartRef = ref<HTMLDivElement>()
const statusChartRef = ref<HTMLDivElement>()

// Track all chart instances + resize observers for cleanup
const charts: { inst: echarts.ECharts; ro: ResizeObserver }[] = []

function initChart(el: HTMLElement): echarts.ECharts {
  const inst = echarts.init(el)
  const ro = new ResizeObserver(() => inst.resize())
  ro.observe(el)
  charts.push({ inst, ro })
  return inst
}

function disposeAllCharts() {
  for (const { inst, ro } of charts) {
    ro.disconnect()
    inst.dispose()
  }
  charts.length = 0
}

function disposeChartAt(el: HTMLElement) {
  const idx = charts.findIndex(c => c.inst.getDom() === el)
  if (idx !== -1) {
    const [{ inst, ro }] = charts.splice(idx, 1)
    ro.disconnect()
    inst.dispose()
  }
}

onMounted(async () => {
  const [d, t, a, o] = await Promise.all([
    getDashboard(),
    getTaskStatistics('30d'),
    getApprovalStatistics('30d'),
    getOrgOverview(),
  ])
  dashboard.value = d
  taskStats.value = t
  approvalStats.value = a
  orgOverview.value = o
  await nextTick()
  renderCharts()
})

onUnmounted(() => {
  disposeAllCharts()
})

async function loadTaskStats() {
  taskStats.value = await getTaskStatistics(taskPeriod.value)
  await nextTick()
  renderTaskChart()
}

async function loadApprovalStats() {
  approvalStats.value = await getApprovalStatistics(approvalPeriod.value)
  await nextTick()
  renderApprovalChart()
}

function renderCharts() {
  renderTaskChart()
  renderApprovalChart()
  renderOrgCharts()
}

function renderTaskChart() {
  if (!taskChartRef.value || !taskStats.value) return
  disposeChartAt(taskChartRef.value)
  const data = taskStats.value.monthlyTrend
  if (!data.length) return
  const chart = initChart(taskChartRef.value)
  chart.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 40, right: 20, top: 20, bottom: 30 },
    xAxis: { type: 'category', data: data.map(d => d.date.slice(5)) },
    yAxis: { type: 'value' },
    series: [{
      name: '完成任务', type: 'line', smooth: true,
      data: data.map(d => d.count),
      areaStyle: { color: 'rgba(64,158,255,0.15)' },
      itemStyle: { color: '#409EFF' }
    }]
  })
}

function renderApprovalChart() {
  if (!approvalChartRef.value || !approvalStats.value) return
  disposeChartAt(approvalChartRef.value)
  const data = approvalStats.value.monthlyTrend
  if (!data.length) return
  const chart = initChart(approvalChartRef.value)
  chart.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 40, right: 20, top: 20, bottom: 30 },
    xAxis: { type: 'category', data: data.map(d => d.date.slice(5)) },
    yAxis: { type: 'value' },
    series: [{
      name: '审批量', type: 'bar',
      data: data.map(d => d.count),
      itemStyle: { color: '#67C23A' }
    }]
  })
}

function renderOrgCharts() {
  if (!orgOverview.value) return

  if (deptChartRef.value) {
    disposeChartAt(deptChartRef.value)
    const c = initChart(deptChartRef.value)
    c.setOption({
      tooltip: { trigger: 'item' },
      series: [{
        type: 'pie', radius: ['40%', '70%'],
        data: orgOverview.value.deptDistribution.map(d => ({ name: d.departmentName, value: d.count })),
        label: { formatter: '{b}\n{d}%' }
      }]
    })
  }

  if (positionChartRef.value) {
    disposeChartAt(positionChartRef.value)
    const c = initChart(positionChartRef.value)
    c.setOption({
      tooltip: { trigger: 'axis' },
      grid: { left: 80, right: 20, top: 10, bottom: 20 },
      xAxis: { type: 'value' },
      yAxis: { type: 'category', data: orgOverview.value.positionDistribution.map(d => d.position) },
      series: [{
        type: 'bar',
        data: orgOverview.value.positionDistribution.map(d => d.count),
        itemStyle: { color: '#E6A23C' }
      }]
    })
  }

  if (statusChartRef.value) {
    disposeChartAt(statusChartRef.value)
    const c = initChart(statusChartRef.value)
    c.setOption({
      tooltip: { trigger: 'item' },
      series: [{
        type: 'pie', radius: '70%',
        data: orgOverview.value.statusDistribution.map(d => ({ name: d.status, value: d.count })),
        label: { formatter: '{b}\n{d}%' }
      }]
    })
  }
}
</script>

<style lang="scss" scoped>
.stats-page {
  .page-title { font-size: 20px; font-weight: 600; margin-bottom: 16px; }
}

.kpi-row { margin-bottom: 16px; }
.kpi-card { text-align: center; cursor: default; }
.kpi-label { font-size: 14px; color: #909399; margin-bottom: 8px; }
.kpi-value { font-size: 32px; font-weight: 700; color: #303133; }
.accent-blue { color: #409EFF; }
.accent-orange { color: #E6A23C; }
.accent-red { color: #F56C6C; }

.section-card { margin-bottom: 16px; }
.card-header { display: flex; justify-content: space-between; align-items: center; }

.chart-box { width: 100%; height: 280px; }
.chart-box-small { width: 100%; height: 260px; }

.stat-meta {
  .meta-item {
    display: flex; justify-content: space-between; align-items: center;
    padding: 12px 0; border-bottom: 1px solid #ebeef5;
    .meta-label { color: #909399; }
    .meta-value { font-size: 18px; font-weight: 600; }
    .success { color: #67C23A; }
    .danger { color: #F56C6C; }
    .warning { color: #E6A23C; }
  }
}
</style>
