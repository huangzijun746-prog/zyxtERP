<template>
  <div class="sys-page">
    <div class="page-header">
      <h2 class="page-title">用户管理</h2>
      <div class="header-info">
        <el-tag v-if="currentUserRole" type="warning" size="small">{{ currentUserRole }}</el-tag>
      </div>
    </div>
    <el-card>
      <el-table :data="users" v-loading="loading" stripe>
        <el-table-column prop="id" label="ID" width="60" />
        <el-table-column prop="username" label="用户名" width="130" />
        <el-table-column prop="email" label="邮箱" min-width="160">
          <template #default="{ row }">{{ row.email || '-' }}</template>
        </el-table-column>
        <el-table-column prop="phone" label="手机号" width="140">
          <template #default="{ row }">{{ row.phone || '-' }}</template>
        </el-table-column>
        <el-table-column prop="roleName" label="角色" width="120">
          <template #default="{ row }">
            <el-tag
              :type="row.roleId === 1 ? '' : row.roleId === 2 ? 'warning' : 'info'"
              size="small"
            >
              {{ row.roleName || '-' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="isActive" label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.isActive ? 'success' : 'danger'" size="small">
              {{ row.isActive ? '正常' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="220">
          <template #default="{ row }">
            <el-dropdown
              v-if="isSuperAdmin && row.roleId !== 1"
              @command="(roleId: number) => handleUpgrade(row, roleId)"
            >
              <el-button type="primary" size="small" text>
                升级角色 <el-icon><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="2" v-if="row.roleId !== 2">升级为管理员</el-dropdown-item>
                  <el-dropdown-item :command="1" v-if="row.roleId !== 1">升级为超级管理员</el-dropdown-item>
                  <el-dropdown-item :command="4" v-if="row.roleId !== 4">降级为普通用户</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
            <span v-else-if="row.roleId === 1" class="text-muted">超级管理员</span>
            <span v-else class="text-muted">无权限</span>
          </template>
        </el-table-column>
      </el-table>
      <div v-if="!users.length && !loading" class="empty-tip">暂无用户数据</div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import { getUsers, upgradeUserRole, type UserListItem } from '@/api/auth'

const users = ref<UserListItem[]>([])
const loading = ref(false)
const currentUserRole = computed(() => {
  try {
    const info = JSON.parse(localStorage.getItem('user_info') || '{}')
    return info.roleName || ''
  } catch { return '' }
})
const isSuperAdmin = computed(() => {
  try {
    const info = JSON.parse(localStorage.getItem('user_info') || '{}')
    return info.roles?.includes('超级管理员') || info.roleName === '超级管理员'
  } catch { return false }
})

async function loadUsers() {
  loading.value = true
  try {
    users.value = await getUsers()
  } catch (err: any) {
    ElMessage.error(err.message || '加载失败')
  } finally {
    loading.value = false
  }
}

async function handleUpgrade(row: UserListItem, roleId: number) {
  try {
    await upgradeUserRole(row.id, roleId)
    ElMessage.success('角色已更新')
    await loadUsers()
  } catch (err: any) {
    ElMessage.error(err.message || '操作失败')
  }
}

onMounted(() => { loadUsers() })
</script>

<style lang="scss" scoped>
.sys-page {
  .page-header {
    display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
}
.text-muted { color: #999; font-size: 12px; }
.empty-tip { text-align: center; padding: 40px; color: #999; }
</style>
