<template>
  <div class="dashboard-bento">
    <!-- Row 1: Hero 欢迎区 (全宽) -->
    <WelcomeHero class="bento-hero" />

    <!-- Row 2: 数据统计卡片 (全宽 5列) -->
    <StatsPanel class="bento-stats" />

    <!-- Row 3: 图表 + 动态 (2/3 + 1/3) -->
    <div class="bento-row">
      <ChartPanel class="bento-chart" />
      <ActivityPanel class="bento-activity" />
    </div>

    <!-- Row 4: 快捷操作 (全宽) -->
    <QuickActions class="bento-actions" />
  </div>
</template>

<script setup lang="ts">
import WelcomeHero from './components/WelcomeHero.vue'
import StatsPanel from './components/StatsPanel.vue'
import ChartPanel from './components/ChartPanel.vue'
import ActivityPanel from './components/ActivityPanel.vue'
import QuickActions from './components/QuickActions.vue'
</script>

<style lang="scss" scoped>
.dashboard-bento {
  max-width: 1440px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  gap: 18px;
}

// === Bento Row (2/3 + 1/3 split) ===
.bento-row {
  display: grid;
  grid-template-columns: 1.6fr 1fr;
  gap: 18px;
}

// === Each bento item gets staggered fade-in ===
.bento-hero {
  animation: bentoIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) both;
}
.bento-stats {
  animation: bentoIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) 0.08s both;
}
.bento-chart {
  animation: bentoIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) 0.14s both;
}
.bento-activity {
  animation: bentoIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) 0.18s both;
}
.bento-actions {
  animation: bentoIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) 0.22s both;
}

@keyframes bentoIn {
  from {
    opacity: 0;
    transform: translateY(20px) scale(0.97);
  }
  to {
    opacity: 1;
    transform: translateY(0) scale(1);
  }
}

// === Responsive ===
@media (max-width: 1024px) {
  .bento-row {
    grid-template-columns: 1fr;
  }
}
</style>
