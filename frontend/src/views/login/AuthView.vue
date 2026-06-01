<template>
  <div class="auth-page">
    <div class="auth-card" :class="{ 'is-register': isRegisterMode }">
      <!-- 左侧：登录面板 -->
      <div class="form-panel form-panel--login">
        <div class="form-inner">
          <h2 class="form-heading">欢迎回来</h2>
          <p class="form-desc">登录您的账号以继续</p>

          <el-form
            ref="loginFormRef"
            :model="loginForm"
            :rules="loginRules"
            size="large"
            @keyup.enter="handleLogin"
          >
            <el-form-item prop="username">
              <el-input
                v-model="loginForm.username"
                placeholder="用户名 / 手机号"
                :prefix-icon="User"
                clearable
              />
            </el-form-item>
            <el-form-item prop="password">
              <el-input
                v-model="loginForm.password"
                type="password"
                placeholder="密码"
                :prefix-icon="Lock"
                show-password
              />
            </el-form-item>
            <el-form-item>
              <el-button
                type="primary"
                class="submit-btn"
                :loading="authStore.loading"
                @click="handleLogin"
              >
                登 录
              </el-button>
            </el-form-item>
          </el-form>

          <!-- 快速登录 -->
          <div class="quick-login">
            <p class="quick-login-title">快速登录测试账户</p>
            <div class="quick-login-btns">
              <el-button size="small" @click="quickLogin('admin', 'admin123')" :loading="authStore.loading">
                超级管理员
              </el-button>
              <el-button size="small" @click="quickLogin('manager', 'admin123')" :loading="authStore.loading">
                管理员
              </el-button>
              <el-button size="small" @click="quickLogin('user', 'user123')" :loading="authStore.loading">
                普通用户
              </el-button>
            </div>
          </div>
        </div>
      </div>

      <!-- 右侧：注册面板 -->
      <div class="form-panel form-panel--register">
        <div class="form-inner">
          <h2 class="form-heading">创建账号</h2>
          <p class="form-desc">注册后即可开始使用</p>

          <el-form
            ref="registerFormRef"
            :model="registerForm"
            :rules="registerRules"
            size="large"
          >
            <el-form-item prop="username">
              <el-input
                v-model="registerForm.username"
                placeholder="用户名"
                :prefix-icon="User"
              />
            </el-form-item>
            <el-form-item prop="phone">
              <el-input
                v-model="registerForm.phone"
                placeholder="手机号码"
                :prefix-icon="Phone"
              />
            </el-form-item>
            <el-form-item label="角色" prop="roleId">
              <el-select v-model="registerForm.roleId" style="width:100%" placeholder="选择角色层级">
                <el-option label="普通用户 — 基础功能" :value="4" />
                <el-option label="管理员 — 业务管理" :value="2" />
                <el-option label="超级管理员 — 全部权限" :value="1" />
              </el-select>
            </el-form-item>
            <el-form-item prop="code">
              <div class="code-row">
                <el-input
                  v-model="registerForm.code"
                  placeholder="验证码"
                  :prefix-icon="Key"
                  class="code-input"
                />
                <el-button
                  class="code-btn"
                  :disabled="codeCountdown > 0"
                  @click="sendCode"
                >
                  {{ codeCountdown > 0 ? `${codeCountdown}s` : '获取验证码' }}
                </el-button>
              </div>
            </el-form-item>
            <transition name="code-tip">
              <div v-if="mockCode" class="mock-code-tip">
                模拟验证码：<span class="mock-code-value">{{ mockCode }}</span>
              </div>
            </transition>
            <el-form-item prop="password">
              <el-input
                v-model="registerForm.password"
                type="password"
                placeholder="密码"
                :prefix-icon="Lock"
                show-password
              />
            </el-form-item>
            <el-form-item prop="confirmPassword">
              <el-input
                v-model="registerForm.confirmPassword"
                type="password"
                placeholder="确认密码"
                :prefix-icon="Lock"
                show-password
              />
            </el-form-item>
            <el-form-item>
              <el-button
                type="primary"
                class="submit-btn"
                :loading="registerLoading"
                @click="handleRegister"
              >
                注 册
              </el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>

      <!-- 滑动覆盖层 -->
      <div class="overlay-panel">
        <div class="overlay-inner overlay-inner--login" v-show="!isRegisterMode">
          <h2 class="overlay-title">首次来访？</h2>
          <p class="overlay-text">注册账号，开启高效协同办公体验</p>
          <el-button
            class="overlay-btn"
            size="large"
            @click="switchToRegister"
          >
            去注册
          </el-button>
        </div>
        <div class="overlay-inner overlay-inner--register" v-show="isRegisterMode">
          <h2 class="overlay-title">已有账号？</h2>
          <p class="overlay-text">登录您的账号，回到工作台</p>
          <el-button
            class="overlay-btn"
            size="large"
            @click="switchToLogin"
          >
            去登录
          </el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { User, Lock, Phone, Key } from '@element-plus/icons-vue'
import type { FormInstance, FormRules } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useAuthStore } from '@/stores/auth'
import { register } from '@/api/auth'

const router = useRouter()
const authStore = useAuthStore()

// --- 模式切换 ---
const isRegisterMode = ref(false)

function clearRegisterState() {
  mockCode.value = ''
  codeCountdown.value = 0
  if (countdownTimer) {
    clearInterval(countdownTimer)
    countdownTimer = null
  }
  registerFormRef.value?.resetFields()
}

function switchToRegister() {
  clearRegisterState()
  isRegisterMode.value = true
}

function switchToLogin() {
  isRegisterMode.value = false
  clearRegisterState()
}

// --- 登录表单 ---
const loginFormRef = ref<FormInstance>()
const loginForm = reactive({
  username: '',
  password: '',
})

const loginRules: FormRules = {
  username: [
    { required: true, message: '请输入用户名或手机号', trigger: 'blur' },
    { min: 2, message: '用户名至少 2 个字符', trigger: 'blur' },
  ],
  password: [
    { required: true, message: '请输入密码', trigger: 'blur' },
    { min: 6, message: '密码至少 6 位', trigger: 'blur' },
  ],
}

async function handleLogin() {
  const valid = await loginFormRef.value?.validate().catch(() => false)
  if (!valid) return

  try {
    await authStore.login({
      username: loginForm.username,
      password: loginForm.password,
    })
    router.push('/dashboard')
  } catch (err: any) {
    ElMessage.error(err.message || '登录失败')
  }
}

async function quickLogin(username: string, password: string) {
  try {
    await authStore.login({ username, password })
    router.push('/dashboard')
  } catch (err: any) {
    ElMessage.error(err.message || '登录失败')
  }
}

// --- 注册表单 ---
const registerFormRef = ref<FormInstance>()
const registerLoading = ref(false)
const mockCode = ref('')
const codeCountdown = ref(0)
let countdownTimer: number | null = null

const registerForm = reactive({
  username: '',
  phone: '',
  roleId: 4,
  code: '',
  password: '',
  confirmPassword: '',
})

const validatePhone = (_rule: any, value: string, callback: Function) => {
  if (!value) {
    callback(new Error('请输入手机号码'))
  } else if (!/^1[3-9]\d{9}$/.test(value)) {
    callback(new Error('请输入正确的手机号码'))
  } else {
    callback()
  }
}

const validateCode = (_rule: any, value: string, callback: Function) => {
  if (!mockCode.value) {
    callback(new Error('请先获取验证码'))
  } else if (!value) {
    callback(new Error('请输入验证码'))
  } else if (value !== mockCode.value) {
    callback(new Error('验证码错误'))
  } else {
    callback()
  }
}

function sendCode() {
  // 先校验手机号
  if (!registerForm.phone) {
    ElMessage.warning('请先输入手机号码')
    return
  }
  if (!/^1[3-9]\d{9}$/.test(registerForm.phone)) {
    ElMessage.warning('请输入正确的手机号码')
    return
  }

  // 生成 6 位随机验证码
  mockCode.value = String(Math.floor(100000 + Math.random() * 900000))

  // 倒计时
  codeCountdown.value = 60
  countdownTimer = window.setInterval(() => {
    codeCountdown.value--
    if (codeCountdown.value <= 0) {
      clearInterval(countdownTimer!)
      countdownTimer = null
    }
  }, 1000)
}

function validateConfirm(_rule: any, value: string, callback: Function) {
  if (value !== registerForm.password) {
    callback(new Error('两次输入的密码不一致'))
  } else {
    callback()
  }
}

const registerRules: FormRules = {
  username: [
    { required: true, message: '请设置用户名', trigger: 'blur' },
    { min: 3, max: 20, message: '用户名长度 3-20 个字符', trigger: 'blur' },
    { pattern: /^[a-zA-Z0-9_一-龥]+$/, message: '用户名只能包含中文、字母、数字和下划线', trigger: 'blur' },
  ],
  phone: [
    { required: true, message: '请输入手机号码', trigger: 'blur' },
    { validator: validatePhone, trigger: 'blur' },
  ],
  code: [
    { required: true, message: '请输入验证码', trigger: 'blur' },
    { validator: validateCode, trigger: 'blur' },
  ],
  password: [
    { required: true, message: '请设置密码', trigger: 'blur' },
    { min: 6, max: 20, message: '密码长度 6-20 位', trigger: 'blur' },
  ],
  confirmPassword: [
    { required: true, message: '请确认密码', trigger: 'blur' },
    { validator: validateConfirm, trigger: 'blur' },
  ],
}

async function handleRegister() {
  const valid = await registerFormRef.value?.validate().catch(() => false)
  if (!valid) return

  registerLoading.value = true
  try {
    await register({
      username: registerForm.username,
      phone: registerForm.phone,
      code: registerForm.code,
      password: registerForm.password,
      confirmPassword: registerForm.confirmPassword,
      roleId: registerForm.roleId,
    })
    ElMessage.success('注册成功，请登录')
    switchToLogin()
  } catch (err: any) {
    ElMessage.error(err.message || '注册失败')
  } finally {
    registerLoading.value = false
  }
}
</script>

<style lang="scss" scoped>
// ========== 页面容器 ==========
.auth-page {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  background: linear-gradient(135deg, #e8ecf1 0%, #d5dce6 100%);
  padding: 24px;
}

// ========== 卡片主体 ==========
.auth-card {
  position: relative;
  width: 800px;
  max-width: 100%;
  min-height: 520px;
  background: #fff;
  border-radius: 20px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.12), 0 2px 8px rgba(0, 0, 0, 0.06);
  overflow: hidden;
  display: flex;
}

// ========== 表单面板 ==========
.form-panel {
  width: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: transform 0.6s cubic-bezier(0.4, 0, 0.2, 1),
              opacity 0.4s ease;
}

.form-inner {
  width: 300px;
  max-width: 100%;
  padding: 0 10px;
}

.form-heading {
  font-size: 26px;
  font-weight: 700;
  color: #1f2329;
  margin-bottom: 6px;
}

.form-desc {
  font-size: 13px;
  color: #8e8e93;
  margin-bottom: 28px;
}

.submit-btn {
  width: 100%;
  border-radius: 8px;
  height: 44px;
  font-size: 15px;
  letter-spacing: 4px;
  --el-button-bg-color: #1a1a1a;
  --el-button-border-color: #1a1a1a;
  --el-button-hover-bg-color: #333;
  --el-button-hover-border-color: #333;
}

// ========== 滑动覆盖层 ==========
.overlay-panel {
  position: absolute;
  top: 0;
  left: 50%;
  width: 50%;
  height: 100%;
  background: linear-gradient(135deg, #1a1a1a 0%, #333 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  transition: transform 0.6s cubic-bezier(0.4, 0, 0.2, 1);
  z-index: 10;
}

.is-register .overlay-panel {
  transform: translateX(-100%);
}

.overlay-inner {
  text-align: center;
  color: #fff;
  padding: 40px 30px;
  animation: fadeSlideIn 0.5s ease;
}

.overlay-title {
  font-size: 26px;
  font-weight: 700;
  margin-bottom: 12px;
}

.overlay-text {
  font-size: 14px;
  line-height: 1.7;
  opacity: 0.85;
  margin-bottom: 32px;
}

.overlay-btn {
  --el-button-bg-color: transparent;
  --el-button-border-color: #333;
  --el-button-text-color: #fff;
  --el-button-hover-bg-color: #bbb;
  --el-button-hover-border-color: #fff;
  --el-button-hover-text-color: #fff;
  border-radius: 8px;
  padding: 10px 40px;
  font-size: 14px;
  letter-spacing: 2px;
}

// ========== 验证码 ==========
.code-row {
  display: flex;
  gap: 10px;
}

.code-input {
  flex: 1;
}

.code-btn {
  flex-shrink: 0;
  width: 120px;
  border-radius: 8px;
  font-size: 13px;
}

.mock-code-tip {
  text-align: center;
  background: #f5f5f5;
  border: 1px dashed #1a1a1a;
  border-radius: 6px;
  padding: 8px 12px;
  margin-bottom: 18px;
  font-size: 13px;
  color: #555;
}

.mock-code-value {
  font-weight: 700;
  font-size: 16px;
  color: #1a1a1a;
  letter-spacing: 4px;
  user-select: all;
}

.code-tip-enter-active,
.code-tip-leave-active {
  transition: all 0.3s ease;
}

.code-tip-enter-from,
.code-tip-leave-to {
  opacity: 0;
  transform: translateY(-8px);
}

// ========== 快速登录 ==========
.quick-login {
  margin-top: 12px;
  padding-top: 16px;
  border-top: 1px dashed #e0e0e0;
}

.quick-login-title {
  font-size: 12px;
  color: #999;
  margin-bottom: 10px;
  text-align: center;
}

.quick-login-btns {
  display: flex;
  gap: 8px;
  justify-content: center;
  flex-wrap: wrap;
}

.quick-login-btns .el-button {
  font-size: 12px;
  border-radius: 6px;
}

// ========== 动画 ==========
@keyframes fadeSlideIn {
  from {
    opacity: 0;
    transform: translateY(10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

// ========== 响应式 ==========
@media (max-width: 640px) {
  .auth-card {
    flex-direction: column;
    min-height: auto;
  }

  .form-panel {
    width: 100%;
    padding: 40px 20px;
  }

  .form-panel--register {
    display: none;
  }

  .is-register .form-panel--login {
    display: none;
  }

  .is-register .form-panel--register {
    display: flex;
  }

  .overlay-panel {
    position: relative;
    left: 0;
    width: 100%;
    height: auto;
    padding: 30px 20px;
  }

  .is-register .overlay-panel {
    transform: none;
  }
}
</style>

<!-- 覆盖全局暗色主题：认证页保持白色输入框 -->
<style lang="scss">
.auth-page {
  .el-input__wrapper {
    background: #fff !important;
    border-color: #dcdfe6 !important;
    box-shadow: none !important;
  }

  .el-input__inner {
    color: #1f2329 !important;

    &::placeholder {
      color: #c0c4cc !important;
    }
  }

  .el-input__suffix,
  .el-input__prefix {
    color: #a8abb2 !important;
  }

  .el-form-item__error {
    color: #f56c6c;
  }

  .el-checkbox__label {
    color: #606266 !important;
  }

  .el-checkbox__inner {
    background: #fff !important;
    border-color: #dcdfe6 !important;
  }

  .el-form-item__label {
    color: #1f2329 !important;
  }
}
</style>
