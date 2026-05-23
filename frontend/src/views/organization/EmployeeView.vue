<template>
  <div class="emp-page">
    <div class="page-header">
      <h2 class="page-title">员工管理</h2>
      <div class="header-actions">
        <el-button @click="handleExport">
          <el-icon><Download /></el-icon> 导出Excel
        </el-button>
        <el-upload
          :show-file-list="false"
          :before-upload="handleImport"
          accept=".xlsx,.xls"
          style="display: inline-block; margin: 0 8px"
        >
          <el-button>
            <el-icon><Upload /></el-icon> 导入Excel
          </el-button>
        </el-upload>
        <el-button type="primary" @click="openCreate">
          <el-icon><Plus /></el-icon> 添加员工
        </el-button>
      </div>
    </div>

    <!-- Search -->
    <el-card class="search-card" shadow="never">
      <el-form :inline="true" :model="query" size="default">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="姓名/工号/手机号" clearable style="width: 200px" @keyup.enter="search" />
        </el-form-item>
        <el-form-item label="部门">
          <el-tree-select
            v-model="query.departmentId"
            :data="deptTree"
            :props="{ label: 'name', value: 'id', children: 'children' }"
            placeholder="全部部门"
            clearable
            check-strictly
            style="width: 200px"
          />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部" clearable style="width: 120px">
            <el-option label="在职" :value="0" />
            <el-option label="离职" :value="1" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">搜索</el-button>
          <el-button @click="resetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- Table -->
    <el-card style="margin-top: 16px">
      <el-table :data="list" stripe v-loading="loading">
        <el-table-column prop="employeeNo" label="工号" width="130" />
        <el-table-column prop="name" label="姓名" width="100" />
        <el-table-column label="性别" width="60">
          <template #default="{ row }">{{ row.gender === 0 ? '男' : '女' }}</template>
        </el-table-column>
        <el-table-column prop="departmentName" label="所属部门" width="140" />
        <el-table-column prop="position" label="岗位" width="120">
          <template #default="{ row }">{{ row.position || '--' }}</template>
        </el-table-column>
        <el-table-column prop="phone" label="手机号" width="130" />
        <el-table-column prop="email" label="邮箱" min-width="160">
          <template #default="{ row }">{{ row.email || '--' }}</template>
        </el-table-column>
        <el-table-column label="角色" width="160">
          <template #default="{ row }">
            <template v-if="row.roles && row.roles.length > 0">
              <el-tag
                v-for="r in row.roles"
                :key="r.id"
                size="small"
                style="margin-right: 4px"
              >{{ r.name }}</el-tag>
            </template>
            <span v-else style="color: #ccc">未分配</span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'success' : 'info'" size="small">
              {{ row.status === 0 ? '在职' : '离职' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="entryDate" label="入职日期" width="110" />
        <el-table-column label="操作" width="220" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-button text type="warning" size="small" @click="openRoleDialog(row)">角色</el-button>
            <el-popconfirm title="确认删除该员工?" @confirm="handleDelete(row.id)">
              <template #reference>
                <el-button text type="danger" size="small">删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
      <div style="margin-top: 16px; text-align: right">
        <el-pagination
          v-model:current-page="query.page"
          v-model:page-size="query.pageSize"
          :total="total"
          :page-sizes="[10, 15, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @change="loadData"
        />
      </div>
    </el-card>

    <!-- Edit Dialog -->
    <el-dialog
      v-model="dialogVisible"
      :title="isEdit ? '编辑员工' : '添加员工'"
      width="620px"
      @closed="resetForm"
    >
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="姓名" prop="name">
              <el-input v-model="form.name" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="性别" prop="gender">
              <el-select v-model="form.gender" style="width: 100%">
                <el-option label="男" :value="0" />
                <el-option label="女" :value="1" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="手机号">
              <el-input v-model="form.phone" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="邮箱">
              <el-input v-model="form.email" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="所属部门" prop="departmentId">
              <el-tree-select
                v-model="form.departmentId"
                :data="deptTree"
                :props="{ label: 'name', value: 'id', children: 'children' }"
                placeholder="请选择"
                check-strictly
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="岗位">
              <el-input v-model="form.position" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="入职日期" prop="entryDate">
              <el-date-picker v-model="form.entryDate" type="date" style="width: 100%" value-format="YYYY-MM-DD" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="学历">
              <el-input v-model="form.education" placeholder="如：本科" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16" v-if="isEdit">
          <el-col :span="12">
            <el-form-item label="状态">
              <el-select v-model="form.status" style="width: 100%">
                <el-option label="在职" :value="0" />
                <el-option label="离职" :value="1" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="工龄">
              <el-input-number v-model="form.workYears" :min="0" style="width: 100%" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确 定</el-button>
      </template>
    </el-dialog>

    <!-- Role Assignment Dialog -->
    <el-dialog v-model="roleDialogVisible" title="分配角色" width="480px">
      <el-form label-width="80px">
        <el-form-item label="员工">
          <span style="font-weight: 600">{{ roleTarget?.name }}</span>
          <span style="color: #999; margin-left: 8px">{{ roleTarget?.employeeNo }}</span>
        </el-form-item>
        <el-form-item label="选择角色">
          <el-checkbox-group v-model="selectedRoleIds">
            <el-checkbox
              v-for="role in allRoles"
              :key="role.id"
              :label="role.id"
              :value="role.id"
              style="display: block; margin-bottom: 8px"
            >
              {{ role.name }}
              <span style="color: #999; font-size: 12px; margin-left: 4px">{{ role.code }}</span>
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="roleDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="roleSubmitting" @click="handleRoleSave">保 存</el-button>
      </template>
    </el-dialog>

    <!-- Import Result Dialog -->
    <el-dialog v-model="importResultVisible" title="导入结果" width="500px">
      <div style="text-align: center; margin-bottom: 16px">
        <el-statistic title="成功" :value="importResult?.successCount ?? 0" style="margin-right: 40px" />
        <el-statistic title="失败" :value="importResult?.failCount ?? 0" />
      </div>
      <div v-if="importResult?.errors?.length" style="max-height: 200px; overflow-y: auto">
        <p v-for="(err, i) in importResult.errors" :key="i" style="color: #e74c3c; font-size: 13px; margin: 4px 0">
          {{ err }}
        </p>
      </div>
      <template #footer>
        <el-button type="primary" @click="importResultVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, Download, Upload } from '@element-plus/icons-vue'
import type { FormInstance, FormRules, UploadProps } from 'element-plus'
import {
  getEmployeeList, createEmployee, updateEmployee, deleteEmployee,
  getEmployeeRoles, assignEmployeeRoles, importEmployees, exportEmployees,
  type EmployeeItem, type CreateEmployeeParams, type ImportResult,
} from '@/api/employee'
import { getDepartmentTree, type DepartmentItem } from '@/api/department'
import { getRoleList, type RoleItem } from '@/api/role'

const list = ref<EmployeeItem[]>([])
const total = ref(0)
const loading = ref(false)
const deptTree = ref<DepartmentItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({
  page: 1,
  pageSize: 15,
  keyword: '',
  departmentId: undefined as number | undefined,
  status: undefined as number | undefined,
})

const form = ref<CreateEmployeeParams & { status?: number; workYears?: number }>({
  name: '',
  gender: 0,
  departmentId: 0,
  position: '',
  phone: '',
  email: '',
  idCard: '',
  birthday: '',
  entryDate: '',
  education: '',
  emergencyContact: '',
  emergencyPhone: '',
  status: 0,
  workYears: 0,
})

const rules: FormRules = {
  name: [{ required: true, message: '请输入姓名', trigger: 'blur' }],
  departmentId: [{ required: true, message: '请选择部门', trigger: 'change' }],
  entryDate: [{ required: true, message: '请选择入职日期', trigger: 'change' }],
}

// --- Role Assignment ---
const roleDialogVisible = ref(false)
const roleTarget = ref<EmployeeItem | null>(null)
const allRoles = ref<RoleItem[]>([])
const selectedRoleIds = ref<number[]>([])
const roleSubmitting = ref(false)

async function openRoleDialog(row: EmployeeItem) {
  roleTarget.value = row
  selectedRoleIds.value = row.roles?.map(r => r.id) || []
  const res = await getRoleList()
  allRoles.value = res || []
  roleDialogVisible.value = true
}

async function handleRoleSave() {
  if (!roleTarget.value) return
  roleSubmitting.value = true
  try {
    await assignEmployeeRoles(roleTarget.value.id, selectedRoleIds.value)
    ElMessage.success('角色分配成功')
    roleDialogVisible.value = false
    await loadData()
  } catch (err: any) {
    ElMessage.error(err.message || '分配失败')
  } finally {
    roleSubmitting.value = false
  }
}

// --- Import/Export ---
const importResultVisible = ref(false)
const importResult = ref<ImportResult | null>(null)

const handleImport: UploadProps['beforeUpload'] = async (file: File) => {
  try {
    const res = await importEmployees(file)
    importResult.value = res
    importResultVisible.value = true
    await loadData()
  } catch (err: any) {
    ElMessage.error(err.message || '导入失败')
  }
  return false // prevent default upload
}

async function handleExport() {
  try {
    const blob = await exportEmployees({ ...query.value, page: undefined, pageSize: undefined })
    const url = URL.createObjectURL(blob as any)
    const a = document.createElement('a')
    a.href = url
    a.download = '员工列表.xlsx'
    a.click()
    URL.revokeObjectURL(url)
    ElMessage.success('导出成功')
  } catch (err: any) {
    ElMessage.error(err.message || '导出失败')
  }
}

// --- CRUD ---
async function loadData() {
  loading.value = true
  try {
    const res = await getEmployeeList({ ...query.value })
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

async function loadDeptTree() {
  const res = await getDepartmentTree()
  deptTree.value = res || []
}

function search() {
  query.value.page = 1
  loadData()
}

function resetQuery() {
  query.value = { page: 1, pageSize: 15, keyword: '', departmentId: undefined, status: undefined }
  loadData()
}

function openCreate() {
  isEdit.value = false
  editingId.value = null
  form.value = {
    name: '', gender: 0, departmentId: deptTree.value[0]?.id || 1,
    position: '', phone: '', email: '', idCard: '', birthday: '',
    entryDate: '', education: '', emergencyContact: '', emergencyPhone: '',
  }
  dialogVisible.value = true
}

function openEdit(row: EmployeeItem) {
  isEdit.value = true
  editingId.value = row.id
  form.value = {
    name: row.name,
    gender: row.gender,
    departmentId: row.departmentId,
    position: row.position || '',
    phone: row.phone || '',
    email: row.email || '',
    idCard: '',
    birthday: '',
    entryDate: row.entryDate || '',
    education: row.education || '',
    emergencyContact: '',
    emergencyPhone: '',
    status: row.status,
    workYears: row.workYears || 0,
  }
  dialogVisible.value = true
}

function resetForm() {
  formRef.value?.resetFields()
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    const params: any = { ...form.value }
    params.gender = Number(params.gender)
    params.departmentId = Number(params.departmentId)
    if (isEdit.value && editingId.value) {
      await updateEmployee(editingId.value, params)
      ElMessage.success('更新成功')
    } else {
      await createEmployee(params)
      ElMessage.success('添加成功')
    }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) {
    ElMessage.error(err.message || '操作失败')
  } finally {
    submitting.value = false
  }
}

async function handleDelete(id: number) {
  try {
    await deleteEmployee(id)
    ElMessage.success('删除成功')
    await loadData()
  } catch (err: any) {
    ElMessage.error(err.message || '删除失败')
  }
}

onMounted(() => {
  loadDeptTree()
  loadData()
})
</script>

<style lang="scss" scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}
.page-title {
  font-size: 22px;
  font-weight: 600;
  color: #1f2329;
}
.header-actions {
  display: flex;
  align-items: center;
}
.search-card {
  :deep(.el-card__body) { padding-bottom: 0; }
}
</style>
