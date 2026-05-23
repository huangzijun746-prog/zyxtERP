<template>
  <div class="glass-panel activity-panel">
    <div class="panel-head">
      <h3 class="panel-title">协同动态</h3>
      <span class="panel-link">查看全部 &rarr;</span>
    </div>

    <div class="activity-list">
      <div v-if="items.length === 0" class="activity-empty">暂无协同动态</div>
      <div
        v-for="(item, i) in items"
        :key="item.id"
        class="activity-row"
        :style="{ animationDelay: `${i * 0.06}s` }"
      >
        <div class="act-icon" :style="{ background: item.color }">
          <el-icon :size="14"><component :is="item.icon" /></el-icon>
        </div>
        <div class="act-body">
          <div class="act-title">
            <strong>{{ item.user }}</strong>
            {{ item.action }}
          </div>
          <div class="act-time">{{ item.time }}</div>
        </div>
        <el-tag
          v-if="item.tag"
          :color="item.tagColor"
          size="small"
          class="act-tag"
          effect="dark"
          round
        >
          {{ item.tag }}
        </el-tag>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
const items: { id: number; user: string; action: string; time: string; icon: any; color: string; tag?: string; tagColor?: string }[] = []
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
  display: flex; justify-content: space-between; align-items: center;
  margin-bottom: 14px;
}
.panel-title { font-size: 15px; font-weight: 700; color: #fff; margin: 0; letter-spacing: -0.2px; }
.panel-link { font-size: 12px; color: #6366f1; cursor: pointer; transition: opacity 0.2s; &:hover { opacity: 0.8; } }

.activity-list { display: flex; flex-direction: column; }
.activity-row {
  display: flex; align-items: center; gap: 12px;
  padding: 11px 0;
  border-bottom: 1px solid rgba(255,255,255,0.03);
  animation: fadeSlideIn 0.4s cubic-bezier(0.16,1,0.3,1) both;
  &:last-child { border-bottom: none; }
  &:hover { .act-title strong { color: #a78bfa; } }
}
@keyframes fadeSlideIn {
  from { opacity: 0; transform: translateY(8px); }
  to { opacity: 1; transform: translateY(0); }
}

.act-icon {
  width: 32px; height: 32px;
  border-radius: 9px;
  display: flex; align-items: center; justify-content: center;
  color: #fff; flex-shrink: 0;
}
.act-body { flex: 1; min-width: 0; }
.act-title {
  font-size: 13px; color: rgba(255,255,255,0.8); line-height: 1.4;
  strong { color: rgba(255,255,255,0.95); font-weight: 600; transition: color 0.2s; }
}
.act-time { font-size: 11px; color: rgba(255,255,255,0.45); margin-top: 2px; }
.act-tag {
  flex-shrink: 0;
  font-size: 11px;
  border: none !important;
}
.activity-empty {
  text-align: center;
  padding: 32px 0;
  color: rgba(255,255,255,0.3);
  font-size: 13px;
}
</style>
