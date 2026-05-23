<template>
  <div class="nebula-shell">
    <!-- 环境光晕装饰 -->
    <div class="ambient-glow glow-1"></div>
    <div class="ambient-glow glow-2"></div>
    <div class="ambient-glow glow-3"></div>

    <!-- 浮动侧边栏 -->
    <aside class="nebula-sidebar" :class="{ collapsed: appStore.sidebarCollapsed }">
      <SidebarMenu
        :is-collapse="appStore.sidebarCollapsed"
        @toggle="appStore.toggleSidebar()"
      />
    </aside>

    <!-- 右侧主区域 -->
    <div class="nebula-main">
      <!-- 浮动 Header -->
      <header class="nebula-header">
        <TopNavbar
          :is-collapse="appStore.sidebarCollapsed"
          @toggle-sidebar="appStore.toggleSidebar()"
        />
      </header>

      <!-- 内容区 -->
      <main class="nebula-content">
        <router-view v-slot="{ Component }">
          <transition name="view-trans" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import SidebarMenu from './SidebarMenu.vue'
import TopNavbar from './TopNavbar.vue'
import { useAppStore } from '@/stores/app'

const appStore = useAppStore()
</script>

<style lang="scss" scoped>
.nebula-shell {
  display: flex;
  height: 100vh;
  overflow: hidden;
  position: relative;
  background: #0a0a15;
}

// ========== 环境光 ==========
.ambient-glow {
  position: fixed;
  border-radius: 50%;
  pointer-events: none;
  z-index: 0;
  filter: blur(120px);
  opacity: 0.3;
  animation: drift 20s ease-in-out infinite;
}
.glow-1 {
  width: 600px;
  height: 600px;
  background: radial-gradient(circle, rgba(99, 102, 241, 0.18) 0%, transparent 70%);
  top: -200px;
  right: -100px;
  animation-delay: 0s;
}
.glow-2 {
  width: 500px;
  height: 500px;
  background: radial-gradient(circle, rgba(6, 182, 212, 0.1) 0%, transparent 70%);
  bottom: -150px;
  left: 20%;
  animation-delay: -7s;
}
.glow-3 {
  width: 400px;
  height: 400px;
  background: radial-gradient(circle, rgba(139, 92, 246, 0.12) 0%, transparent 70%);
  top: 50%;
  left: -100px;
  animation-delay: -13s;
}

@keyframes drift {
  0%, 100% { transform: translate(0, 0) scale(1); }
  25% { transform: translate(30px, -20px) scale(1.05); }
  50% { transform: translate(-15px, 25px) scale(0.95); }
  75% { transform: translate(-25px, -10px) scale(1.02); }
}

// ========== 侧边栏 ==========
.nebula-sidebar {
  position: relative;
  z-index: 10;
  width: 248px;
  min-width: 248px;
  margin: 12px 0 12px 12px;
  transition: width 0.35s cubic-bezier(0.16, 1, 0.3, 1),
              min-width 0.35s cubic-bezier(0.16, 1, 0.3, 1);

  &.collapsed {
    width: 68px;
    min-width: 68px;
  }
}

// ========== 主区域 ==========
.nebula-main {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-width: 0;
  position: relative;
  z-index: 1;
}

.nebula-header {
  flex-shrink: 0;
  height: 60px;
  margin: 12px 16px 0 12px;
  z-index: 20;
}

.nebula-content {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 28px 28px 32px 20px;
  position: relative;
  z-index: 1;
}

// ========== 视图过渡 ==========
.view-trans-enter-active {
  transition: all 0.35s cubic-bezier(0.16, 1, 0.3, 1);
}
.view-trans-leave-active {
  transition: all 0.2s ease-in;
}
.view-trans-enter-from {
  opacity: 0;
  transform: translateY(16px) scale(0.98);
}
.view-trans-leave-to {
  opacity: 0;
  transform: translateY(-8px) scale(0.99);
}

// ========== 响应式 ==========
@media (max-width: 1024px) {
  .nebula-sidebar {
    position: fixed;
    left: 0;
    top: 0;
    bottom: 0;
    margin: 0;
    z-index: 100;
    transform: translateX(0);
    transition: transform 0.35s cubic-bezier(0.16, 1, 0.3, 1);

    &.collapsed {
      transform: translateX(-100%);
    }
  }
  .nebula-header {
    margin: 8px 12px 0 12px;
  }
  .nebula-content {
    padding: 20px 16px 24px 16px;
  }
}
</style>
