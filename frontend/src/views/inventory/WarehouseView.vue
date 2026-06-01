<template>
  <div class="page-wh">
    <div class="page-header">
      <h2 class="page-title">仓库管理</h2>
      <el-button type="primary" @click="openCreate">
        <el-icon><Plus /></el-icon>新增仓库
      </el-button>
    </div>

    <el-card class="table-card">
      <el-table :data="list" v-loading="loading" stripe>
        <el-table-column prop="name" label="仓库名称" min-width="150" />
        <el-table-column prop="code" label="编码" width="100" />
        <el-table-column prop="address" label="地址" min-width="200" />
        <el-table-column prop="typeName" label="类型" width="100" />
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除？" @confirm="handleDelete(row.id)">
              <template #reference><el-button text type="danger" size="small">删除</el-button></template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="query.page" v-model:page-size="query.pageSize" :total="total" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadData" small />
      </div>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑仓库' : '新增仓库'" width="450px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="form.name" placeholder="仓库名称" />
        </el-form-item>
        <el-form-item label="编码">
          <el-input v-model="form.code" placeholder="编码" />
        </el-form-item>
        <el-form-item label="地址">
          <el-input v-model="form.address" placeholder="仓库地址" />
        </el-form-item>
        <el-form-item label="类型" prop="type">
          <el-select v-model="form.type" style="width:100%">
            <el-option label="成品仓" :value="0" />
            <el-option label="面料仓" :value="1" />
            <el-option label="辅料仓" :value="2" />
            <el-option label="退货仓" :value="3" />
          </el-select>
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
import { getWarehouses, createWarehouse, updateWarehouse, deleteWarehouse, type WarehouseItem } from '@/api/inventory'

const loading = ref(false)
const list = ref<WarehouseItem[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({ page: 1, pageSize: 20 })

const form = ref({ name: '', code: '', address: '', type: 0 })
const rules: FormRules = {
  name: [{ required: true, message: '请输入仓库名称', trigger: 'blur' }],
  type: [{ required: true, message: '请选择仓库类型', trigger: 'change' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getWarehouses(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

onMounted(() => loadData())

function openCreate() { isEdit.value = false; editingId.value = null; form.value = { name: '', code: '', address: '', type: 0 }; dialogVisible.value = true }
function openEdit(row: WarehouseItem) { isEdit.value = true; editingId.value = row.id; form.value = { name: row.name, code: row.code || '', address: row.address || '', type: row.type }; dialogVisible.value = true }

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    if (isEdit.value && editingId.value) { await updateWarehouse(editingId.value, form.value); ElMessage.success('仓库更新成功') }
    else { await createWarehouse(form.value); ElMessage.success('仓库创建成功') }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleDelete(id: number) {
  try { await deleteWarehouse(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-wh { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
