<template>
  <div class="sys-page">
    <div class="page-header">
      <h2 class="page-title">角色管理</h2>
      <el-button type="primary" @click="openCreate">新增角色</el-button>
    </div>

    <el-card>
      <el-table :data="list" stripe v-loading="loading">
        <el-table-column prop="id" label="ID" width="80" />
        <el-table-column prop="name" label="角色名称" width="160" />
        <el-table-column prop="code" label="角色编码" width="140" />
        <el-table-column prop="description" label="描述" min-width="200" show-overflow-tooltip>
          <template #default="{ row }">{{ row.description || '--' }}</template>
        </el-table-column>
        <el-table-column prop="isSystem" label="类型" width="100">
          <template #default="{ row }">
            <el-tag :type="row.isSystem ? 'warning' : 'info'" size="small">
              {{ row.isSystem ? '系统角色' : '自定义' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="userCount" label="用户数" width="80" align="center" />
        <el-table-column prop="createdAt" label="创建时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createdAt) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="280" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openPermission(row)">分配权限</el-button>
            <el-button text type="primary" size="small" @click="openEdit(row)" :disabled="row.isSystem">编辑</el-button>
            <el-popconfirm
              title="确认删除该角色?"
              @confirm="handleDelete(row.id)"
              :disabled="row.isSystem || row.userCount > 0"
            >
              <template #reference>
                <el-button text type="danger" size="small" :disabled="row.isSystem || row.userCount > 0">删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- Create/Edit Dialog -->
    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑角色' : '新增角色'" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="角色名称" prop="name">
          <el-input v-model="form.name" placeholder="请输入角色名称" />
        </el-form-item>
        <el-form-item label="角色编码" prop="code">
          <el-input v-model="form.code" placeholder="请输入编码（如 editor）" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="form.description" type="textarea" placeholder="可选" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确 定</el-button>
      </template>
    </el-dialog>

    <!-- Permission Dialog -->
    <el-dialog v-model="permVisible" title="分配权限" width="650px" @closed="permGroups = []">
      <el-checkbox-group v-model="checkedPermIds" v-if="permGroups.length">
        <div v-for="group in permGroups" :key="group.group" class="perm-group">
          <div class="perm-group-title">{{ group.group }}</div>
          <el-checkbox v-for="perm in group.permissions" :key="perm.id" :value="perm.id" :label="perm.id" class="perm-item">
            {{ perm.name }} <span class="perm-code">({{ perm.code }})</span>
          </el-checkbox>
        </div>
      </el-checkbox-group>
      <el-empty v-else description="加载中..." :image-size="40" />
      <template #footer>
        <el-button @click="permVisible = false">取消</el-button>
        <el-button type="primary" :loading="permSubmitting" @click="handlePermSubmit">保 存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'

interface RoleItem {
  id: number
  name: string
  code: string
  description?: string
  isSystem: boolean
  userCount: number
  createdAt: string
}

interface PermissionItem {
  id: number
  name: string
  code: string
  group: string
}

interface PermissionGroup {
  group: string
  permissions: PermissionItem[]
}

const loading = ref(false)
const list = ref<RoleItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const editId = ref(0)
const submitting = ref(false)
const formRef = ref()
const errorMsg = ref('')

const form = reactive({ name: '', code: '', description: '' })
const rules = {
  name: [{ required: true, message: '请输入角色名称', trigger: 'blur' }],
  code: [{ required: true, message: '请输入角色编码', trigger: 'blur' }],
}

const permVisible = ref(false)
const permRoleId = ref(0)
const permGroups = ref<PermissionGroup[]>([])
const checkedPermIds = ref<number[]>([])
const permSubmitting = ref(false)

function api(path: string, options?: RequestInit) {
  const token = localStorage.getItem('access_token')
  return fetch(`/api/v1${path}`, {
    headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}`, ...options?.headers as any },
    ...options,
  }).then(async res => {
    const body = await res.json()
    if (body.code !== 200) throw new Error(body.message || '请求失败')
    return body.data
  })
}

async function fetchData() {
  loading.value = true
  errorMsg.value = ''
  try {
    list.value = await api('/roles')
  } catch (err: any) {
    errorMsg.value = err.message
  } finally {
    loading.value = false
  }
}

function openCreate() {
  isEdit.value = false; editId.value = 0
  form.name = ''; form.code = ''; form.description = ''
  dialogVisible.value = true
}

function openEdit(row: RoleItem) {
  isEdit.value = true; editId.value = row.id
  form.name = row.name; form.code = row.code; form.description = row.description || ''
  dialogVisible.value = true
}

function resetForm() {
  form.name = ''; form.code = ''; form.description = ''
}

async function handleSubmit() {
  if (!formRef.value) return
  try { await formRef.value.validate() } catch { return }
  submitting.value = true
  try {
    if (isEdit.value) {
      await api(`/roles/${editId.value}`, { method: 'PUT', body: JSON.stringify({ name: form.name, description: form.description }) })
      ElMessage.success('角色更新成功')
    } else {
      await api('/roles', { method: 'POST', body: JSON.stringify({ name: form.name, code: form.code, description: form.description }) })
      ElMessage.success('角色创建成功')
    }
    dialogVisible.value = false
    await fetchData()
  } catch (err: any) {
    ElMessage.error(err.message)
  } finally {
    submitting.value = false
  }
}

async function handleDelete(id: number) {
  try {
    await api(`/roles/${id}`, { method: 'DELETE' })
    ElMessage.success('角色已删除')
    await fetchData()
  } catch (err: any) {
    ElMessage.error(err.message)
  }
}

async function openPermission(row: RoleItem) {
  permRoleId.value = row.id
  permVisible.value = true
  try {
    const [groups, curPerms] = await Promise.all([api('/roles/permissions/all'), api(`/roles/${row.id}/permissions`)])
    permGroups.value = groups
    checkedPermIds.value = (curPerms as PermissionItem[]).map(p => p.id)
  } catch (err: any) {
    ElMessage.error(err.message)
    permVisible.value = false
  }
}

async function handlePermSubmit() {
  permSubmitting.value = true
  try {
    await api(`/roles/${permRoleId.value}/permissions`, { method: 'PUT', body: JSON.stringify(checkedPermIds.value) })
    ElMessage.success('权限分配成功')
    permVisible.value = false
  } catch (err: any) {
    ElMessage.error(err.message)
  } finally {
    permSubmitting.value = false
  }
}

function formatTime(t: string) {
  if (!t) return '--'
  return new Date(t).toLocaleString('zh-CN')
}

onMounted(fetchData)
</script>

<style lang="scss" scoped>
.sys-page {
  .page-header {
    display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
}
.perm-group { margin-bottom: 16px; padding-bottom: 12px; border-bottom: 1px solid #ebeef5; }
.perm-group-title { font-weight: 600; color: #303133; margin-bottom: 10px; font-size: 14px; }
.perm-item { margin-right: 20px; margin-bottom: 6px; }
.perm-code { font-size: 11px; color: #c0c4cc; }
</style>
