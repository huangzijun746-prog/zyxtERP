<template>
  <div class="dept-page">
    <div class="page-header">
      <h2 class="page-title">部门管理</h2>
      <el-button type="primary" @click="openCreate(null)">新建部门</el-button>
    </div>

    <el-card>
      <el-table
        :data="treeList"
        row-key="id"
        default-expand-all
        :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
        stripe
      >
        <el-table-column prop="name" label="部门名称" min-width="200" />
        <el-table-column prop="code" label="部门编码" width="120" />
        <el-table-column prop="managerName" label="负责人" width="100">
          <template #default="{ row }">{{ row.managerName || '--' }}</template>
        </el-table-column>
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column prop="employeeCount" label="人数" width="80" />
        <el-table-column prop="description" label="描述" min-width="150">
          <template #default="{ row }">{{ row.description || '--' }}</template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openCreate(row)">添加子部门</el-button>
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除该部门?" @confirm="handleDelete(row.id)">
              <template #reference>
                <el-button text type="danger" size="small">删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog
      v-model="dialogVisible"
      :title="isEdit ? '编辑部门' : '新建部门'"
      width="500px"
      @closed="resetForm"
    >
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="部门名称" prop="name">
          <el-input v-model="form.name" placeholder="请输入部门名称" />
        </el-form-item>
        <el-form-item label="部门编码" prop="code">
          <el-input v-model="form.code" placeholder="请输入编码" />
        </el-form-item>
        <el-form-item label="上级部门" prop="parentId">
          <el-tree-select
            v-model="form.parentId"
            :data="treeList"
            :props="{ label: 'name', value: 'id', children: 'children' }"
            placeholder="请选择（留空为顶级）"
            clearable
            check-strictly
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="排序" prop="sort">
          <el-input-number v-model="form.sort" :min="0" :max="999" />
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
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import {
  getDepartmentTree,
  createDepartment,
  updateDepartment,
  deleteDepartment,
  type DepartmentItem,
  type CreateDepartmentParams,
} from '@/api/department'

const treeList = ref<DepartmentItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const form = ref<CreateDepartmentParams>({
  name: '',
  code: '',
  parentId: undefined,
  companyId: 1,
  managerId: undefined,
  sort: 0,
  description: '',
})

const rules: FormRules = {
  name: [{ required: true, message: '请输入部门名称', trigger: 'blur' }],
}

async function loadTree() {
  const res = await getDepartmentTree()
  treeList.value = res || []
}

function openCreate(parent: DepartmentItem | null) {
  isEdit.value = false
  editingId.value = null
  form.value = {
    name: '',
    code: '',
    parentId: parent?.id,
    companyId: 1,
    managerId: undefined,
    sort: 0,
    description: '',
  }
  dialogVisible.value = true
}

function openEdit(row: DepartmentItem) {
  isEdit.value = true
  editingId.value = row.id
  form.value = {
    name: row.name,
    code: row.code || '',
    parentId: row.parentId,
    companyId: row.companyId,
    managerId: row.managerId,
    sort: row.sort,
    description: row.description || '',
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
    if (isEdit.value && editingId.value) {
      await updateDepartment(editingId.value, { ...form.value, name: form.value.name })
      ElMessage.success('更新成功')
    } else {
      await createDepartment({ ...form.value, name: form.value.name })
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    await loadTree()
  } catch (err: any) {
    ElMessage.error(err.message || '操作失败')
  } finally {
    submitting.value = false
  }
}

async function handleDelete(id: number) {
  try {
    await deleteDepartment(id)
    ElMessage.success('删除成功')
    await loadTree()
  } catch (err: any) {
    ElMessage.error(err.message || '删除失败')
  }
}

onMounted(loadTree)
</script>

<style lang="scss" scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20px;
}
.page-title {
  font-size: 22px;
  font-weight: 600;
  color: #1f2329;
}
</style>
