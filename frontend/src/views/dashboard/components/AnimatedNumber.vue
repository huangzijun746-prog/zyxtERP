<template>
  <span class="anim-num">{{ display }}</span>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'

const props = defineProps<{ target: number; duration?: number; decimals?: number }>()

const display = ref('0')

function animate() {
  const dur = props.duration ?? 1000
  const dec = props.decimals ?? 0
  const start = performance.now()
  const from = parseFloat(display.value) || 0

  function tick(now: number) {
    const elapsed = now - start
    const progress = Math.min(elapsed / dur, 1)
    const eased = 1 - Math.pow(1 - progress, 3)
    const val = from + (props.target - from) * eased
    display.value = val.toFixed(dec)
    if (progress < 1) requestAnimationFrame(tick)
  }
  requestAnimationFrame(tick)
}

onMounted(animate)
watch(() => props.target, animate)
</script>
