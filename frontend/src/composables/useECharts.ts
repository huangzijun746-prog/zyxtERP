import { ref, onMounted, onUnmounted, watch, type Ref } from 'vue'
import * as echarts from 'echarts'

export function makeChart(el: HTMLElement): echarts.ECharts {
  const instance = echarts.init(el)
  const ro = new ResizeObserver(() => instance.resize())
  ro.observe(el)
  return instance
}

export function useECharts(
  containerRef: Ref<HTMLElement | null>,
  options: () => echarts.EChartsOption
) {
  const chartInstance = ref<echarts.ECharts | null>(null)

  function initChart() {
    if (!containerRef.value) return
    chartInstance.value = echarts.init(containerRef.value)
    chartInstance.value.setOption(options())
  }

  function resizeChart() {
    chartInstance.value?.resize()
  }

  function updateChart() {
    chartInstance.value?.setOption(options(), { notMerge: true })
  }

  const resizeObserver = new ResizeObserver(() => {
    chartInstance.value?.resize()
  })

  onMounted(() => {
    initChart()
    window.addEventListener('resize', resizeChart)
    if (containerRef.value) {
      resizeObserver.observe(containerRef.value)
    }
  })

  onUnmounted(() => {
    window.removeEventListener('resize', resizeChart)
    resizeObserver.disconnect()
    chartInstance.value?.dispose()
  })

  // listen for dark mode changes
  watch(
    () => document.documentElement.classList.contains('dark'),
    () => {
      chartInstance.value?.dispose()
      initChart()
    }
  )

  return { chartInstance, updateChart, resizeChart }
}
