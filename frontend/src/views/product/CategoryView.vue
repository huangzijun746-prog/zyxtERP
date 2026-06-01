<template>
  <div class="page-categories">
    <div class="page-header">
      <h2 class="page-title">商品分类管理</h2>
      <el-button type="primary" @click="openCreate(null)">
        <el-icon><Plus /></el-icon>新增分类
      </el-button>
    </div>

    <el-card class="table-card">
      <el-table :data="treeData" row-key="id" default-expand-all :tree-props="{ children: 'children' }" v-loading="loading" stripe>
        <el-table-column prop="name" label="分类名称" min-width="150" />
        <el-table-column prop="code" label="编码" width="120" />
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column prop="productCount" label="商品数" width="80" />
        <el-table-column prop="description" label="描述" min-width="150" />
        <el-table-column label="操作" width="240" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openCreate(row)">添加子分类</el-button>
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除此分类？" @confirm="handleDelete(row.id)">
              <template #reference>
                <el-button text type="danger" size="small">删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑分类' : '新增分类'" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="form.name" placeholder="请输入分类名称" />
        </el-form-item>
        <el-form-item label="编码" prop="code">
          <el-input v-model="form.code" placeholder="请输入编码" />
        </el-form-item>
        <el-form-item label="上级分类">
          <el-tree-select v-model="form.parentId" :data="treeData" :props="{ label: 'name', value: 'id' }" check-strictly placeholder="不选则为顶级" clearable style="width:100%" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="form.sort" :min="0" :max="9999" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="form.description" type="textarea" :rows="2" placeholder="请输入描述" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getCategories, createCategory, updateCategory, deleteCategory, type CategoryItem } from '@/api/product'

const loading = ref(false)
const treeData = ref<CategoryItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

interface FormData {
  name: string
  code?: string
  parentId?: number | null
  sort: number
  description?: string
}

const form = ref<FormData>({
  name: '',
  code: '',
  parentId: null,
  sort: 0,
  description: '',
})

const rules: FormRules = {
  name: [{ required: true, message: '请输入分类名称', trigger: 'blur' }],
}

async function loadData() {
  loading.value = true
  try {
    const res = await getCategories()
    treeData.value = res
  } catch (err: any) {
    ElMessage.error(err.message || '加载失败')
  } finally {
    loading.value = false
  }
}

function openCreate(parent: CategoryItem | null) {
  isEdit.value = false
  editingId.value = null
  form.value = { name: '', code: '', parentId: parent?.id ?? null, sort: 0, description: '' }
  dialogVisible.value = true
}

function openEdit(row: CategoryItem) {
  isEdit.value = true
  editingId.value = row.id
  form.value = { name: row.name, code: row.code, parentId: row.parentId, sort: row.sort, description: row.description }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return

  submitting.value = true
  try {
    if (isEdit.value && editingId.value) {
      await updateCategory(editingId.value, form.value as any)
      ElMessage.success('分类更新成功')
    } else {
      await createCategory(form.value as any)
      ElMessage.success('分类创建成功')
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
    await deleteCategory(id)
    ElMessage.success('分类已删除')
    await loadData()
  } catch (err: any) {
    ElMessage.error(err.message || '删除失败')
  }
}

function resetForm() {
  formRef.value?.resetFields()
}

onMounted(() => loadData())
</script>

<style lang="scss" scoped>
.page-categories { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
</style>
