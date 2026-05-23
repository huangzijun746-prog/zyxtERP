<template>
  <div class="glass-panel chart-panel">
    <div class="panel-head">
      <div>
        <h3 class="panel-title">系统活跃趋势</h3>
        <p class="panel-sub">近 7 日访问数据</p>
      </div>
      <div class="panel-tabs">
        <button v-for="t in tabs" :key="t" :class="{ active: activeTab === t }" @click="activeTab = t">{{ t }}</button>
      </div>
    </div>
    <div ref="chartRef" class="chart-stage"></div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, nextTick } from 'vue'
import * as echarts from 'echarts'

const activeTab = ref('7天')
const tabs = ['24h', '7天', '30天']
const chartRef = ref<HTMLDivElement | null>(null)
let chart: echarts.ECharts | null = null

const xData = ['5/16', '5/17', '5/18', '5/19', '5/20', '5/21', '5/22']

function buildOption(): echarts.EChartsOption {
  return {
    tooltip: {
      trigger: 'axis',
      backgroundColor: 'rgba(18,18,34,0.96)',
      borderColor: 'rgba(255,255,255,0.08)',
      textStyle: { color: '#fff', fontSize: 12, fontFamily: 'inherit' },
      axisPointer: {
        type: 'cross',
        crossStyle: { color: 'rgba(255,255,255,0.3)' },
        label: {
          backgroundColor: '#6366f1',
          color: '#fff',
        },
      },
    },
    legend: {
      bottom: 0,
      textStyle: { color: 'rgba(255,255,255,0.45)', fontSize: 11, fontFamily: 'inherit' },
      itemWidth: 12,
      itemHeight: 8,
      itemGap: 20,
    },
    grid: { top: 16, right: 24, bottom: 36, left: 16 },
    xAxis: {
      type: 'category',
      data: xData,
      axisLine: { lineStyle: { color: 'rgba(255,255,255,0.08)' } },
      axisTick: { show: false },
      axisLabel: { color: 'rgba(255,255,255,0.35)', fontSize: 11, fontFamily: 'inherit' },
    },
    yAxis: [
      {
        type: 'value',
        splitLine: { lineStyle: { color: 'rgba(255,255,255,0.04)', type: 'dashed' } },
        axisLabel: { color: 'rgba(255,255,255,0.35)', fontSize: 11, fontFamily: 'inherit' },
      },
    ],
    series: [
      {
        name: '页面浏览',
        type: 'line',
        smooth: true,
        symbol: 'circle',
        symbolSize: 5,
        data: [580, 720, 650, 810, 770, 920, 980],
        lineStyle: {
          width: 2.5,
          color: new echarts.graphic.LinearGradient(0, 0, 1, 0, [
            { offset: 0, color: '#6366f1' },
            { offset: 1, color: '#a78bfa' },
          ]),
        },
        itemStyle: { color: '#6366f1', borderColor: '#0c0c18', borderWidth: 2 },
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(99,102,241,0.2)' },
            { offset: 1, color: 'rgba(99,102,241,0)' },
          ]),
        },
      },
      {
        name: '活跃用户',
        type: 'line',
        smooth: true,
        symbol: 'circle',
        symbolSize: 5,
        data: [210, 260, 240, 290, 310, 350, 380],
        lineStyle: {
          width: 2.5,
          color: new echarts.graphic.LinearGradient(0, 0, 1, 0, [
            { offset: 0, color: '#22d3ee' },
            { offset: 1, color: '#10b981' },
          ]),
        },
        itemStyle: { color: '#22d3ee', borderColor: '#0c0c18', borderWidth: 2 },
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(34,211,238,0.12)' },
            { offset: 1, color: 'rgba(34,211,238,0)' },
          ]),
        },
      },
    ],
  }
}

function initChart() {
  if (!chartRef.value) return
  chart = echarts.init(chartRef.value, undefined, { devicePixelRatio: 2 })
  chart.setOption(buildOption())
}

let observer: ResizeObserver
onMounted(() => {
  nextTick(initChart)
  observer = new ResizeObserver(() => chart?.resize())
  if (chartRef.value) observer.observe(chartRef.value)
})

onUnmounted(() => {
  observer?.disconnect()
  chart?.dispose()
})
</script>

<style lang="scss" scoped>
.glass-panel {
  background: #0f0f22;
  border: 1px solid rgba(255,255,255,0.06);
  border-radius: 18px;
  padding: 22px 24px;
  backdrop-filter: blur(12px);
  transition: border-color 0.3s ease;
  &:hover { border-color: rgba(255,255,255,0.1); }
}
.panel-head {
  display: flex; justify-content: space-between; align-items: flex-start;
  margin-bottom: 8px;
}
.panel-title { font-size: 15px; font-weight: 700; color: #fff; margin: 0; letter-spacing: -0.2px; }
.panel-sub { font-size: 11px; color: rgba(255,255,255,0.5); margin: 3px 0 0; }
.panel-tabs {
  display: flex; gap: 2px;
  background: #0d0d1c; border-radius: 10px; padding: 3px;
  button {
    background: none; border: none; color: rgba(255,255,255,0.5);
    font-size: 12px; padding: 5px 12px; border-radius: 8px; cursor: pointer;
    transition: all 0.2s; font-family: inherit;
    &.active { background: #1a1a38; color: #fff; font-weight: 600; }
    &:hover:not(.active) { color: rgba(255,255,255,0.75); }
  }
}
.chart-stage { width: 100%; height: 280px; }
</style>
