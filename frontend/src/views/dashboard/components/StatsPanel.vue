<template>
  <div class="stats-grid">
    <div
      v-for="stat in stats"
      :key="stat.id"
      class="stat-tile"
      :style="{ '--tile-accent': stat.color, '--tile-glow': stat.glow }"
      @mouseenter="hoveredCard = stat.id"
      @mouseleave="hoveredCard = null"
    >
      <div class="tile-icon-wrap">
        <div class="tile-icon">
          <el-icon :size="20"><component :is="stat.icon" /></el-icon>
        </div>
      </div>
      <div class="tile-content">
        <div class="tile-value">
          <AnimatedNumber :target="stat.value" :duration="1200" :decimals="stat.decimals" />
          <span class="tile-unit">{{ stat.unit }}</span>
        </div>
        <div class="tile-label">{{ stat.label }}</div>
        <div class="tile-trend" :class="stat.up ? 'up' : 'down'">
          <el-icon :size="12"><component :is="stat.up ? 'CaretTop' : 'CaretBottom'" /></el-icon>
          {{ stat.change }}%
          <span class="tile-vs">vs 上周</span>
        </div>
      </div>
      <div class="tile-glow" v-if="hoveredCard === stat.id"></div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import {
  User, DocumentChecked, TrendCharts, ChatDotRound, Clock, CaretTop, CaretBottom,
} from '@element-plus/icons-vue'
import AnimatedNumber from './AnimatedNumber.vue'

const hoveredCard = ref<string | null>(null)

const stats = [
  { id: 'users', label: '在线用户', value: 0, unit: '', decimals: 0, color: '#6366f1', glow: 'rgba(99,102,241,0.3)', icon: User, up: true, change: 0 },
  { id: 'approval', label: '今日审批', value: 0, unit: '', decimals: 0, color: '#f59e0b', glow: 'rgba(245,158,11,0.3)', icon: DocumentChecked, up: true, change: 0 },
  { id: 'progress', label: '项目完成率', value: 0, unit: '%', decimals: 1, color: '#10b981', glow: 'rgba(16,185,129,0.3)', icon: TrendCharts, up: true, change: 0 },
  { id: 'messages', label: '消息数量', value: 0, unit: '', decimals: 0, color: '#22d3ee', glow: 'rgba(34,211,238,0.3)', icon: ChatDotRound, up: false, change: 0 },
  { id: 'active', label: '系统活跃度', value: 0, unit: '%', decimals: 1, color: '#a78bfa', glow: 'rgba(167,139,250,0.3)', icon: Clock, up: true, change: 0 },
]
</script>

<style lang="scss" scoped>
.stats-grid {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 14px;
}

.stat-tile {
  position: relative;
  background: #0f0f22;
  border: 1px solid rgba(255,255,255,0.06);
  border-radius: 16px;
  padding: 18px 20px;
  cursor: default;
  overflow: hidden;
  transition: all 0.3s cubic-bezier(0.16, 1, 0.3, 1);

  &:hover {
    transform: translateY(-3px);
    background: #15152d;
    border-color: rgba(255,255,255,0.1);
    box-shadow: 0 8px 32px rgba(0,0,0,0.5);
  }
}

.tile-glow {
  position: absolute;
  width: 120px; height: 120px;
  background: radial-gradient(circle, var(--tile-glow) 0%, transparent 70%);
  top: -40px; right: -40px;
  pointer-events: none;
  animation: glowPulse 2s ease-in-out infinite;
}
@keyframes glowPulse {
  0%, 100% { opacity: 0.5; transform: scale(1); }
  50% { opacity: 1; transform: scale(1.15); }
}

.tile-icon-wrap {
  margin-bottom: 14px;
}
.tile-icon {
  width: 38px; height: 38px;
  border-radius: 11px;
  background: var(--tile-accent);
  display: flex; align-items: center; justify-content: center;
  color: #fff;
  opacity: 0.9;
}

.tile-value {
  font-size: 26px;
  font-weight: 800;
  color: #fff;
  letter-spacing: -0.5px;
  line-height: 1.2;
  display: flex;
  align-items: baseline;
  gap: 3px;
}
.tile-unit {
  font-size: 13px;
  font-weight: 500;
  color: rgba(255,255,255,0.5);
}
.tile-label {
  font-size: 12px;
  color: rgba(255,255,255,0.5);
  margin-top: 4px;
}
.tile-trend {
  margin-top: 8px;
  font-size: 11px;
  font-weight: 600;
  display: flex;
  align-items: center;
  gap: 2px;
  &.up { color: #34d399; }
  &.down { color: #f87171; }
}
.tile-vs {
  font-weight: 400;
  color: rgba(255,255,255,0.38);
  margin-left: 3px;
}

@media (max-width: 1100px) {
  .stats-grid { grid-template-columns: repeat(3, 1fr); }
}
@media (max-width: 700px) {
  .stats-grid { grid-template-columns: repeat(2, 1fr); }
}
</style>
