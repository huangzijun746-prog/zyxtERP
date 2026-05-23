<template>
  <div class="glass-panel quick-panel">
    <div class="panel-head">
      <h3 class="panel-title">快捷操作</h3>
      <span class="panel-hint">hover 发光</span>
    </div>
    <div class="quick-grid">
      <button
        v-for="act in actions"
        :key="act.label"
        class="quick-btn"
        :style="{ '--btn-color': act.color, '--btn-glow': act.glow }"
        @click="go(act.route)"
      >
        <div class="qb-icon">
          <el-icon :size="22"><component :is="act.icon" /></el-icon>
        </div>
        <span class="qb-label">{{ act.label }}</span>
        <span class="qb-key">{{ act.key }}</span>
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import { DocumentAdd, Plus, Upload, Promotion, User, TrendCharts } from '@element-plus/icons-vue'

const router = useRouter()

const actions = [
  { label: '发起审批', icon: DocumentAdd, route: '/approval/list', color: '#6366f1', glow: 'rgba(99,102,241,0.4)', key: 'A' },
  { label: '创建任务', icon: Plus, route: '/task/list', color: '#10b981', glow: 'rgba(16,185,129,0.4)', key: 'T' },
  { label: '上传文件', icon: Upload, route: '/file/manage', color: '#22d3ee', glow: 'rgba(34,211,238,0.4)', key: 'U' },
  { label: '发布公告', icon: Promotion, route: '/notice/publish', color: '#f59e0b', glow: 'rgba(245,158,11,0.4)', key: 'N' },
  { label: '添加成员', icon: User, route: '/organization/employees', color: '#a78bfa', glow: 'rgba(167,139,250,0.4)', key: 'M' },
  { label: '数据报表', icon: TrendCharts, route: '/statistics/overview', color: '#f43f5e', glow: 'rgba(244,63,94,0.4)', key: 'R' },
]

function go(route: string) {
  if (route) router.push(route)
}
</script>

<style lang="scss" scoped>
.glass-panel {
  background: #0f0f22;
  border: 1px solid rgba(255,255,255,0.06);
  border-radius: 18px;
  padding: 22px 24px;
  backdrop-filter: blur(12px);
  &:hover { border-color: rgba(255,255,255,0.1); }
}
.panel-head {
  display: flex; justify-content: space-between; align-items: center;
  margin-bottom: 16px;
}
.panel-title { font-size: 15px; font-weight: 700; color: #fff; margin: 0; letter-spacing: -0.2px; }
.panel-hint { font-size: 11px; color: rgba(255,255,255,0.38); }

.quick-grid {
  display: grid;
  grid-template-columns: repeat(6, 1fr);
  gap: 12px;
}
.quick-btn {
  position: relative;
  display: flex; flex-direction: column; align-items: center; gap: 10px;
  padding: 18px 10px 14px;
  background: #15152d;
  border: 1px solid rgba(255,255,255,0.05);
  border-radius: 16px;
  cursor: pointer;
  font-family: inherit;
  transition: all 0.35s cubic-bezier(0.16, 1, 0.3, 1);
  overflow: hidden;

  &::before {
    content: '';
    position: absolute; inset: 0;
    background: radial-gradient(ellipse at center, var(--btn-glow) 0%, transparent 70%);
    opacity: 0;
    transition: opacity 0.35s ease;
  }

  &:hover {
    transform: translateY(-4px) scale(1.02);
    background: #1a1a38;
    border-color: rgba(255,255,255,0.1);
    box-shadow: 0 12px 40px rgba(0,0,0,0.5), 0 0 30px var(--btn-glow);
    &::before { opacity: 0.5; }
    .qb-icon {
      transform: scale(1.1);
      box-shadow: 0 0 20px var(--btn-glow);
    }
    .qb-key { opacity: 1; }
  }

  &:active {
    transform: translateY(-2px) scale(0.98);
    transition: all 0.1s ease;
  }
}
.qb-icon {
  width: 48px; height: 48px;
  border-radius: 14px;
  background: var(--btn-color);
  color: #fff;
  display: flex; align-items: center; justify-content: center;
  position: relative; z-index: 1;
  transition: all 0.35s cubic-bezier(0.16, 1, 0.3, 1);
}
.qb-label {
  font-size: 12px; font-weight: 600; color: rgba(255,255,255,0.8);
  position: relative; z-index: 1;
  letter-spacing: 0.2px;
}
.qb-key {
  font-size: 10px; color: rgba(255,255,255,0.35);
  border: 1px solid rgba(255,255,255,0.15); border-radius: 4px;
  padding: 1px 4px;
  opacity: 0;
  transition: opacity 0.3s ease;
  position: relative; z-index: 1;
}

@media (max-width: 900px) {
  .quick-grid { grid-template-columns: repeat(3, 1fr); }
}
</style>
