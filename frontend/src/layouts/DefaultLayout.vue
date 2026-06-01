<template>
  <div class="nebula-shell">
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

    <!-- 新用户完善信息弹窗 -->
    <el-dialog
      v-model="showCompletionDialog"
      title="欢迎加入！请完善您的个人信息"
      width="520px"
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      :show-close="false"
      class="completion-dialog"
    >
      <el-form :model="completionForm" label-width="80px" size="large" class="completion-form">
        <el-form-item label="手机号">
          <el-input v-model="completionForm.phone" placeholder="请输入手机号" />
        </el-form-item>
        <el-form-item label="邮箱">
          <el-input v-model="completionForm.email" placeholder="请输入邮箱" />
        </el-form-item>
        <el-form-item label="性别">
          <el-radio-group v-model="completionForm.gender">
            <el-radio value="male">男</el-radio>
            <el-radio value="female">女</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="出生日期">
          <el-date-picker
            v-model="completionForm.birthday"
            type="date"
            placeholder="选择日期"
            style="width:100%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="skipCompletion">稍后完善</el-button>
        <el-button type="primary" :loading="completing" @click="submitCompletion">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import SidebarMenu from './SidebarMenu.vue'
import TopNavbar from './TopNavbar.vue'
import { useAppStore } from '@/stores/app'
import { useAuthStore } from '@/stores/auth'
import { ElMessage } from 'element-plus'

const appStore = useAppStore()
const authStore = useAuthStore()

const showCompletionDialog = ref(false)
const completing = ref(false)

const completionForm = reactive({
  phone: '',
  email: '',
  gender: 'male',
  birthday: '',
})

// Watch for first-login flag
watch(() => authStore.showProfileCompletion, (val) => {
  if (val) showCompletionDialog.value = true
}, { immediate: true })

async function submitCompletion() {
  completing.value = true
  try {
    // await updateProfileApi(completionForm)
    await new Promise(r => setTimeout(r, 600))
    if (authStore.userInfo) {
      authStore.userInfo.phone = completionForm.phone
      authStore.userInfo.email = completionForm.email
    }
    const raw = localStorage.getItem('user_info')
    if (raw) {
      const info = JSON.parse(raw)
      info.phone = completionForm.phone
      info.email = completionForm.email
      localStorage.setItem('user_info', JSON.stringify(info))
    }
    authStore.showProfileCompletion = false
    showCompletionDialog.value = false
    ElMessage.success('个人信息已保存')
  } catch {
    ElMessage.error('保存失败，请重试')
  } finally {
    completing.value = false
  }
}

function skipCompletion() {
  authStore.showProfileCompletion = false
  showCompletionDialog.value = false
}
</script>

<style lang="scss" scoped>
.nebula-shell {
  display: flex;
  height: 100vh;
  overflow: hidden;
  position: relative;
  background: #f5f5f5;
}

// ========== 侧边栏 ==========
.nebula-sidebar {
  position: relative;
  z-index: 10;
  width: 248px;
  min-width: 248px;
  margin: 0;
  transition: width 0.3s ease, min-width 0.3s ease;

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
  margin: 0;
  z-index: 20;
  border-bottom: 1px solid #e8e8e8;
  background: #fff;
}

.nebula-content {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 24px;
  position: relative;
  z-index: 1;
}

// ========== 视图过渡 ==========
.view-trans-enter-active {
  transition: all 0.25s ease;
}
.view-trans-leave-active {
  transition: all 0.15s ease-in;
}
.view-trans-enter-from {
  opacity: 0;
  transform: translateY(12px);
}
.view-trans-leave-to {
  opacity: 0;
  transform: translateY(-6px);
}

// ========== 弹窗 ==========
.completion-dialog {
  :deep(.el-dialog) {
    background: #fff !important;
    border: 1px solid #e8e8e8 !important;
    border-radius: 12px !important;
  }
  :deep(.el-dialog__header) {
    padding: 20px 20px 14px;
    border-bottom: 1px solid #f0f0f0;
  }
  :deep(.el-dialog__title) {
    color: #1a1a1a;
    font-size: 16px;
    font-weight: 600;
  }
  :deep(.el-dialog__body) { padding: 20px; }
  :deep(.el-dialog__footer) { padding: 0 20px 20px; }
}

.completion-form {
  :deep(.el-form-item__label) {
    color: #333;
    font-size: 13px;
  }
  :deep(.el-input__wrapper) {
    background: #fff;
    border: 1px solid #e0e0e0;
    box-shadow: none;
    border-radius: 8px;
    &:hover { border-color: #ccc; }
  }
  :deep(.el-input__inner) {
    color: #1a1a1a;
    &::placeholder { color: #aaa; }
  }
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
    transition: transform 0.3s ease;

    &.collapsed {
      transform: translateX(-100%);
    }
  }
  .nebula-content {
    padding: 16px;
  }
}
</style>
