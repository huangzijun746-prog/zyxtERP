<template>
  <div class="hero-card">
    <div class="hero-bg"></div>
    <div class="hero-glow"></div>
    <div class="hero-grid-pattern"></div>

    <div class="hero-content">
      <div class="hero-text">
        <div class="hero-greeting">
          <span class="greeting-emoji">{{ greetingEmoji }}</span>
          <span>{{ greeting }}</span>
          <span class="hero-name">{{ username }}</span>
        </div>
        <h1 class="hero-headline">
          今日工作准备就绪
          <span class="hero-dot">·</span>
        </h1>
        <p class="hero-meta">
          {{ dateStr }} · 待办 <strong>{{ pendingCount }}</strong> 项 ·
          团队效率 <strong class="text-emerald">{{ efficiency }}%</strong>
        </p>
      </div>

      <div class="hero-stats-row">
        <div class="hero-stat" v-for="s in quickStats" :key="s.label">
          <div class="hero-stat-icon" :style="{ background: s.gradient }">
            <el-icon :size="18"><component :is="s.icon" /></el-icon>
          </div>
          <div class="hero-stat-info">
            <div class="hero-stat-num">{{ s.value }}</div>
            <div class="hero-stat-label">{{ s.label }}</div>
          </div>
        </div>
      </div>
    </div>

    <!-- Decorative rings -->
    <div class="deco-ring ring-1"></div>
    <div class="deco-ring ring-2"></div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { List, DocumentChecked, ChatDotRound, Timer } from '@element-plus/icons-vue'

const username = computed(() => {
  try { return JSON.parse(localStorage.getItem('user_info') || '{}').username || 'User' } catch { return 'User' }
})

const now = new Date()
const hours = now.getHours()
const greeting = hours < 6 ? '夜深了，' : hours < 9 ? '早上好，' : hours < 12 ? '上午好，' : hours < 14 ? '中午好，' : hours < 18 ? '下午好，' : '晚上好，'
const greetingEmoji = hours < 6 ? '🌙' : hours < 9 ? '☀️' : hours < 12 ? '🌤️' : hours < 14 ? '☀️' : hours < 18 ? '🌅' : '🌙'
const dateStr = `${now.getFullYear()}年${now.getMonth() + 1}月${now.getDate()}日 星期${['日','一','二','三','四','五','六'][now.getDay()]}`
const pendingCount = 0
const efficiency = 0

const quickStats = [
  { label: '进行中任务', value: '0', icon: List, gradient: 'linear-gradient(135deg, #6366f1, #8b5cf6)' },
  { label: '待审批', value: '0', icon: DocumentChecked, gradient: 'linear-gradient(135deg, #f59e0b, #f97316)' },
  { label: '未读消息', value: '0', icon: ChatDotRound, gradient: 'linear-gradient(135deg, #22d3ee, #06b6d4)' },
  { label: '本周工时', value: '0h', icon: Timer, gradient: 'linear-gradient(135deg, #10b981, #34d399)' },
]
</script>

<style lang="scss" scoped>
.hero-card {
  position: relative;
  border-radius: 20px;
  overflow: hidden;
  padding: 36px 40px;
  background: linear-gradient(160deg, rgba(99,102,241,0.08) 0%, rgba(139,92,246,0.05) 40%, rgba(6,182,212,0.03) 100%);
  background-color: #0f0f22;
  border: 1px solid rgba(255,255,255,0.07);
  backdrop-filter: blur(12px);
}

.hero-bg {
  position: absolute; inset: 0;
  background:
    radial-gradient(ellipse 80% 60% at 80% 20%, rgba(99,102,241,0.1) 0%, transparent 60%),
    radial-gradient(ellipse 60% 50% at 20% 80%, rgba(6,182,212,0.06) 0%, transparent 60%);
}
.hero-glow {
  position: absolute; top: -60px; right: 80px;
  width: 240px; height: 240px;
  background: radial-gradient(circle, rgba(99,102,241,0.2) 0%, transparent 70%);
  filter: blur(40px);
}
.hero-grid-pattern {
  position: absolute; inset: 0; opacity: 0.03;
  background-image:
    linear-gradient(rgba(255,255,255,0.3) 1px, transparent 1px),
    linear-gradient(90deg, rgba(255,255,255,0.3) 1px, transparent 1px);
  background-size: 40px 40px;
}

.hero-content {
  position: relative;
  z-index: 1;
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 24px;
}

.hero-text {
  flex: 1;
}

.hero-greeting {
  font-size: 15px;
  color: rgba(255,255,255,0.7);
  margin-bottom: 8px;
  display: flex;
  align-items: center;
  gap: 6px;
}
.greeting-emoji { font-size: 20px; }
.hero-name {
  color: #fff;
  font-weight: 700;
  background: linear-gradient(135deg, #a78bfa, #6366f1);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.hero-headline {
  font-size: 30px;
  font-weight: 800;
  color: #fff;
  letter-spacing: -0.5px;
  line-height: 1.3;
}
.hero-dot {
  color: #6366f1;
}

.hero-meta {
  margin-top: 10px;
  font-size: 13px;
  color: rgba(255,255,255,0.55);
  strong { color: rgba(255,255,255,0.85); }
}
.text-emerald { color: #34d399; font-weight: 700; }

// Quick stats in hero
.hero-stats-row {
  display: flex;
  gap: 12px;
  flex-shrink: 0;
}
.hero-stat {
  background: #15152d;
  border: 1px solid rgba(255,255,255,0.06);
  border-radius: 14px;
  padding: 14px 16px;
  text-align: center;
  min-width: 90px;
  backdrop-filter: blur(8px);
  transition: all 0.25s ease;
  &:hover {
    background: #1a1a38;
    border-color: rgba(255,255,255,0.1);
    transform: translateY(-2px);
  }
}
.hero-stat-icon {
  width: 34px; height: 34px;
  border-radius: 10px;
  display: flex; align-items: center; justify-content: center;
  color: #fff;
  margin: 0 auto 8px;
}
.hero-stat-num {
  font-size: 20px;
  font-weight: 700;
  color: #fff;
  line-height: 1.2;
}
.hero-stat-label {
  font-size: 11px;
  color: rgba(255,255,255,0.55);
  margin-top: 2px;
}

// Decorative
.deco-ring {
  position: absolute;
  border-radius: 50%;
  border: 1px solid rgba(255,255,255,0.04);
  pointer-events: none;
}
.ring-1 {
  width: 300px; height: 300px;
  top: -100px; right: -60px;
}
.ring-2 {
  width: 180px; height: 180px;
  bottom: -60px; right: 160px;
  border-color: rgba(99,102,241,0.08);
}

@media (max-width: 900px) {
  .hero-content { flex-direction: column; }
  .hero-stats-row { flex-wrap: wrap; }
  .hero-stat { flex: 1; min-width: 80px; }
  .hero-headline { font-size: 24px; }
}
</style>
