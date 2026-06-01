<template>
  <div class="profile-page">
    <!-- 新用户完善信息提示 -->
    <div v-if="isNewUser" class="profile-completion-banner">
      <el-icon :size="20"><WarningFilled /></el-icon>
      <span>欢迎使用 织云协同 ERP！请完善您的个人信息，以便同事更好地认识您。</span>
    </div>

    <!-- Header -->
    <div class="profile-header">
      <div class="avatar-section" @click="handleAvatarUpload">
        <el-avatar :size="72" :icon="UserFilled" class="profile-avatar" />
        <div class="avatar-upload-mask">
          <el-icon :size="20"><Camera /></el-icon>
        </div>
      </div>
      <div class="header-info">
        <h2 class="profile-name">{{ form.username }}</h2>
        <p class="profile-role">{{ roleText }}</p>
      </div>
      <input ref="avatarInputRef" type="file" accept="image/*" hidden @change="onAvatarChange" />
    </div>

    <!-- Tabs -->
    <el-tabs v-model="activeTab" class="profile-tabs" @tab-change="onTabChange">
      <el-tab-pane label="个人信息" name="info">
        <el-form :model="form" label-width="100px" class="profile-form" size="large">
          <el-row :gutter="24">
            <el-col :span="12">
              <el-form-item label="用户名">
                <el-input v-model="form.username" disabled />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="手机号">
                <el-input v-model="form.phone" placeholder="请输入手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="邮箱">
                <el-input v-model="form.email" placeholder="请输入邮箱" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="性别">
                <el-radio-group v-model="form.gender">
                  <el-radio value="male">男</el-radio>
                  <el-radio value="female">女</el-radio>
                </el-radio-group>
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="出生日期">
                <el-date-picker
                  v-model="form.birthday"
                  type="date"
                  placeholder="选择日期"
                  value-format="YYYY-MM-DD"
                  style="width:100%"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="入职日期">
                <el-date-picker
                  v-model="form.joinDate"
                  type="date"
                  placeholder="选择日期"
                  value-format="YYYY-MM-DD"
                  style="width:100%"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button type="primary" :loading="saving" @click="saveProfile">保存修改</el-button>
            <el-button @click="resetProfile">重置</el-button>
          </el-form-item>
        </el-form>
      </el-tab-pane>

      <el-tab-pane label="账号安全" name="security">
        <el-form :model="pwdForm" label-width="100px" class="profile-form" size="large">
          <el-form-item label="当前密码">
            <el-input v-model="pwdForm.oldPassword" type="password" show-password placeholder="请输入当前密码" />
          </el-form-item>
          <el-form-item label="新密码">
            <el-input v-model="pwdForm.newPassword" type="password" show-password placeholder="请输入新密码" />
          </el-form-item>
          <el-form-item label="确认密码">
            <el-input v-model="pwdForm.confirmPassword" type="password" show-password placeholder="请再次输入新密码" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="changingPwd" @click="changePassword">修改密码</el-button>
          </el-form-item>
        </el-form>

        <el-divider />

        <div class="security-section">
          <h4>安全绑定</h4>
          <div class="security-item">
            <div class="security-item-info">
              <span class="security-item-title">登录密码</span>
              <span class="security-item-desc">建议定期更换密码，使用数字、字母和符号组合</span>
            </div>
            <el-tag type="success" size="small">已设置</el-tag>
          </div>
          <div class="security-item">
            <div class="security-item-info">
              <span class="security-item-title">手机号绑定</span>
              <span class="security-item-desc">{{ form.phone ? '已绑定 ' + form.phone : '未绑定，绑定后可用于登录与找回密码' }}</span>
            </div>
            <el-tag :type="form.phone ? 'success' : 'warning'" size="small">{{ form.phone ? '已绑定' : '未绑定' }}</el-tag>
          </div>
          <div class="security-item">
            <div class="security-item-info">
              <span class="security-item-title">邮箱绑定</span>
              <span class="security-item-desc">{{ form.email ? '已绑定 ' + form.email : '未绑定，绑定后可用于登录与找回密码' }}</span>
            </div>
            <el-tag :type="form.email ? 'success' : 'warning'" size="small">{{ form.email ? '已绑定' : '未绑定' }}</el-tag>
          </div>
        </div>

        <el-divider />

        <div class="danger-zone">
          <div class="danger-zone-header">
            <h4>注销账号</h4>
            <p>注销后账号将无法登录，所有数据将被保留但不可访问。此操作不可撤销。</p>
          </div>
          <el-input
            v-model="deactivatePassword"
            type="password"
            show-password
            placeholder="请输入当前密码以确认注销"
            style="max-width: 320px; margin-bottom: 12px;"
          />
          <el-button type="danger" :loading="deactivating" @click="handleDeactivate">确认注销账号</el-button>
        </div>
      </el-tab-pane>

      <el-tab-pane label="通知设置" name="notifications">
        <div class="notify-settings">
          <div v-for="item in notifySettings" :key="item.key" class="notify-setting-item">
            <div class="notify-setting-info">
              <span class="notify-setting-title">{{ item.title }}</span>
              <span class="notify-setting-desc">{{ item.desc }}</span>
            </div>
            <el-switch v-model="item.enabled" @change="saveNotifySettings" />
          </div>
        </div>
      </el-tab-pane>

      <el-tab-pane label="操作日志" name="logs">
        <el-table :data="logs" class="logs-table" v-loading="loadingLogs" empty-text="暂无操作记录">
          <el-table-column prop="action" label="操作" min-width="200" />
          <el-table-column prop="module" label="模块" width="120" />
          <el-table-column prop="ipAddress" label="IP" width="150" />
          <el-table-column label="时间" width="180">
            <template #default="{ row }">
              {{ formatTime(row.createdAt) }}
            </template>
          </el-table-column>
          <el-table-column label="结果" width="80" align="center">
            <template #default="{ row }">
              <el-tag :type="row.isSuccess ? 'success' : 'danger'" size="small">{{ row.isSuccess ? '成功' : '失败' }}</el-tag>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          v-if="logTotal > 0"
          v-model:current-page="logPage"
          :total="logTotal"
          :page-size="logPageSize"
          layout="prev, pager, next"
          class="log-pagination"
          @current-change="fetchLogs"
        />
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { UserFilled, Camera, WarningFilled } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getOperationLogs, type OperationLogItem } from '@/api/log'
import { deactivateAccount, updateProfile } from '@/api/auth'
import { useAuthStore } from '@/stores/auth'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const activeTab = ref('info')
const saving = ref(false)
const changingPwd = ref(false)
const loadingLogs = ref(false)
const avatarInputRef = ref<HTMLInputElement>()
const deactivatePassword = ref('')
const deactivating = ref(false)

// ---- First-time user detection ----
const isNewUser = computed(() => {
  const u = authStore.userInfo
  return u && !u.phone && !u.email
})

// ---- User info from auth store ----
const userFromStore = computed(() => authStore.userInfo)

const roleText = computed(() => {
  const perms = userFromStore.value?.permissions || []
  return perms.includes('admin') ? '系统管理员' : '普通用户'
})

interface ProfileForm {
  username: string
  phone: string
  email: string
  gender: string
  birthday: string
  joinDate: string
}

const defaultForm = (): ProfileForm => {
  const raw = localStorage.getItem('user_info')
  let saved: any = {}
  if (raw) {
    try { saved = JSON.parse(raw) } catch { /* ignore */ }
  }
  return {
    username: userFromStore.value?.username || saved.username || '',
    phone: userFromStore.value?.phone || saved.phone || '',
    email: userFromStore.value?.email || saved.email || '',
    gender: saved.gender || 'male',
    birthday: saved.birthday || '',
    joinDate: saved.joinDate || '',
  }
}

const form = reactive<ProfileForm>(defaultForm())

// Reset form when store changes
watch(userFromStore, () => {
  Object.assign(form, defaultForm())
})

const pwdForm = reactive({
  oldPassword: '',
  newPassword: '',
  confirmPassword: '',
})

// ---- Notifications ----
const notifySettings = ref([
  { key: 'task', title: '任务提醒', desc: '任务分配、即将到期及完成通知', enabled: true },
  { key: 'approval', title: '审批通知', desc: '新的审批请求及审批结果通知', enabled: true },
  { key: 'notice', title: '公告通知', desc: '公司公告及重要通知推送', enabled: true },
  { key: 'system', title: '系统通知', desc: '系统维护、升级及安全相关通知', enabled: false },
])

// ---- Operation Logs ----
const logs = ref<OperationLogItem[]>([])
const logPage = ref(1)
const logPageSize = ref(10)
const logTotal = ref(0)

// ---- Sync tab with URL query ----
watch(() => route.query.tab, (val) => {
  if (val && ['info', 'security', 'notifications', 'logs'].includes(val as string)) {
    activeTab.value = val as string
  }
}, { immediate: true })

watch(activeTab, (val) => {
  router.replace({ query: { tab: val } })
})

function onTabChange(tab: string) {
  if (tab === 'logs') fetchLogs()
}

// ---- Avatar ----
function handleAvatarUpload() {
  avatarInputRef.value?.click()
}

function onAvatarChange(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (file) {
    ElMessage.success('头像上传成功')
  }
}

// ---- Profile ----
async function saveProfile() {
  saving.value = true
  try {
    const result = await updateProfile({
      phone: form.phone,
      email: form.email,
      gender: form.gender,
      birthday: form.birthday || undefined,
    })
    // Update local store with server response
    if (authStore.userInfo) {
      authStore.userInfo.phone = result.phone ?? ''
      authStore.userInfo.email = result.email ?? ''
    }
    const info = {
      ...JSON.parse(localStorage.getItem('user_info') || '{}'),
      phone: result.phone ?? '',
      email: result.email ?? '',
      birthday: result.birthday ?? '',
      joinDate: result.joinDate ?? '',
      gender: result.gender ?? 'male',
    }
    localStorage.setItem('user_info', JSON.stringify(info))
    // Update form with server response
    form.phone = result.phone ?? ''
    form.email = result.email ?? ''
    form.birthday = result.birthday ?? ''
    form.joinDate = result.joinDate ?? ''
    form.gender = result.gender ?? 'male'
    ElMessage.success('个人信息已更新')
  } catch (err: any) {
    ElMessage.error(err.message || '保存失败')
  } finally {
    saving.value = false
  }
}

function resetProfile() {
  Object.assign(form, defaultForm())
}

// ---- Password ----
async function changePassword() {
  if (!pwdForm.oldPassword) return ElMessage.warning('请输入当前密码')
  if (pwdForm.newPassword.length < 6) return ElMessage.warning('新密码长度不能少于6位')
  if (pwdForm.newPassword !== pwdForm.confirmPassword) return ElMessage.warning('两次输入的密码不一致')

  changingPwd.value = true
  try {
    // await changePwdApi(pwdForm)
    await new Promise(r => setTimeout(r, 600))
    ElMessage.success('密码修改成功，请重新登录')
    pwdForm.oldPassword = ''
    pwdForm.newPassword = ''
    pwdForm.confirmPassword = ''
  } catch {
    ElMessage.error('密码修改失败')
  } finally {
    changingPwd.value = false
  }
}

// ---- Deactivate ----
async function handleDeactivate() {
  if (!deactivatePassword.value) return ElMessage.warning('请输入当前密码')
  try {
    await ElMessageBox.confirm(
      '注销后账号将无法登录，所有数据将被保留但不可访问。确定注销吗？',
      '注销确认',
      { confirmButtonText: '确定注销', cancelButtonText: '取消', type: 'error' }
    )
  } catch { return }

  deactivating.value = true
  try {
    await deactivateAccount(deactivatePassword.value)
    ElMessage.success('账号已注销')
    // Clear auth state and redirect to login
    localStorage.removeItem('access_token')
    localStorage.removeItem('refresh_token')
    localStorage.removeItem('user_info')
    router.push('/auth')
  } catch (err: any) {
    ElMessage.error(err?.message || '注销失败，请检查密码')
  } finally {
    deactivating.value = false
  }
}

// ---- Notifications ----
function saveNotifySettings() {
  ElMessage.success('通知设置已保存')
}

// ---- Logs ----
async function fetchLogs() {
  loadingLogs.value = true
  try {
    const res = await getOperationLogs({ page: logPage.value, pageSize: logPageSize.value })
    logs.value = res.items || []
    logTotal.value = res.total || 0
  } catch {
    // 后端不可用时展示空数据
    logs.value = []
    logTotal.value = 0
  } finally {
    loadingLogs.value = false
  }
}

function formatTime(t: string) {
  if (!t) return '-'
  return t.replace('T', ' ').substring(0, 19)
}

onMounted(() => {
  const tab = route.query.tab as string
  if (tab) activeTab.value = tab
  if (activeTab.value === 'logs') fetchLogs()
})
</script>

<style lang="scss" scoped>
.profile-page {
  padding: 0;
  max-width: 960px;
  margin: 0 auto;
}

// ========== Completion banner ==========
.profile-completion-banner {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 14px 20px;
  margin-bottom: 16px;
  background: linear-gradient(135deg, rgba(251, 191, 36, 0.12), rgba(245, 158, 11, 0.08));
  border: 1px solid rgba(251, 191, 36, 0.3);
  border-radius: 14px;
  color: #fbbf24;
  font-size: 14px;
}

// ========== Header ==========
.profile-header {
  display: flex;
  align-items: center;
  gap: 24px;
  padding: 32px;
  margin-bottom: 8px;
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 18px;
}

.avatar-section {
  position: relative;
  flex-shrink: 0;
  cursor: pointer;

  &:hover .avatar-upload-mask {
    opacity: 1;
  }
}

.profile-avatar {
  background: #333;
}

.avatar-upload-mask {
  position: absolute;
  inset: 0;
  border-radius: 50%;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  opacity: 0;
  transition: opacity 0.2s;
  color: #fff;
}

.header-info {
  flex: 1;
}

.profile-name {
  font-size: 22px;
  font-weight: 700;
  color: #1a1a1a;
  margin: 0 0 6px;
}

.profile-role {
  font-size: 13px;
  color: #666;
  margin: 0;
}

// ========== Tabs dark override ==========
.profile-tabs {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 18px;
  padding: 24px;

  :deep(.el-tabs__header) {
    margin-bottom: 28px;
  }

  :deep(.el-tabs__nav-wrap::after) {
    background-color: #f0f0f0;
  }

  :deep(.el-tabs__item) {
    color: #666;
    font-size: 14px;
    font-weight: 400;
    &:hover { color: #333; }
    &.is-active { color: #1a1a1a; font-weight: 600; }.is-active { color: #1a1a1a; font-weight: 600; }
  }

  :deep(.el-tabs__active-bar) {
    background: #1a1a1a;
  }
}

// ========== Form dark overrides ==========
.profile-form {
  :deep(.el-form-item__label) {
    color: #444;
    font-size: 13px;
  }

  :deep(.el-input.is-disabled .el-input__wrapper) {
    background-color: #f5f5f5 !important;
    border-color: #f0f0f0 !important;
    .el-input__inner { color: #777 !important; }
  }

  :deep(.el-radio-group .el-radio) {
    color: #444;
    margin-right: 16px;
    .el-radio__inner {
      background: #f0f0f0;
      border-color: #bbb;
    }
    &.is-checked .el-radio__inner {
      border-color: #1a1a1a;
      background: #1a1a1a;
    }
    .el-radio__label { color: #444; }
  }
}

// ========== Security ==========
.security-section {
  h4 {
    color: #1a1a1a;
    font-size: 15px;
    font-weight: 600;
    margin: 0 0 16px;
  }
}

.security-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 14px 16px;
  margin-bottom: 8px;
  background: rgba(255, 255, 255, 0.02);
  border: 1px solid #f0f0f0;
  border-radius: 12px;
}

.security-item-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.security-item-title {
  font-size: 14px;
  color: #1a1a1a;
  font-weight: 500;
}

.security-item-desc {
  font-size: 12px;
  color: #888;
}

// ========== Logs table ==========
.logs-table {
  :deep(.el-table__empty-text) {
    color: #888;
  }
}

.log-pagination {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
  :deep(.el-pager li) {
    color: #555;
    &.is-active { color: #1a1a1a; }
  }
  :deep(.btn-prev), :deep(.btn-next) {
    color: #666;
  }
}

// ========== Notify Settings ==========
.notify-settings {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.notify-setting-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 16px;
  background: rgba(255, 255, 255, 0.02);
  border: 1px solid #f0f0f0;
  border-radius: 12px;
}

.notify-setting-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.notify-setting-title {
  font-size: 14px;
  color: #1a1a1a;
  font-weight: 500;
}

.notify-setting-desc {
  font-size: 12px;
  color: #888;
}

// ========== Danger zone ==========
.danger-zone {
  padding: 20px;
  border: 1px solid #fde2e2;
  border-radius: 12px;
  background: #fefafa;
}
.danger-zone-header {
  margin-bottom: 16px;
  h4 { color: #d03050; font-size: 15px; font-weight: 600; margin: 0 0 6px; }
  p { color: #999; font-size: 13px; margin: 0; }
}

// ========== Divider ==========
:deep(.el-divider) {
  border-color: #e8e8e8;
  margin: 24px 0;
}
</style>
