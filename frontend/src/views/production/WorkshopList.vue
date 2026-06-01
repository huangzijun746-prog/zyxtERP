<template>
  <div class="page-workshop">
    <div class="page-header">
      <h2 class="page-title">车间管理</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增车间</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="车间名称" clearable @keyup.enter="loadData" style="width:200px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="loadData">搜索</el-button>
          <el-button @click="query.keyword='';loadData()">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" v-loading="loading" stripe>
        <el-table-column prop="name" label="名称" min-width="160" />
        <el-table-column prop="type" label="类型" width="120">
          <template #default="{ row }">{{ row.type || '-' }}</template>
        </el-table-column>
        <el-table-column prop="manager" label="负责人" width="100">
          <template #default="{ row }">{{ row.manager || '-' }}</template>
        </el-table-column>
        <el-table-column prop="address" label="地址" min-width="160">
          <template #default="{ row }">{{ row.address || '-' }}</template>
        </el-table-column>
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除此车间？" @confirm="handleDelete(row.id)">
              <template #reference>
                <el-button text type="danger" size="small">删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="query.page" v-model:page-size="query.pageSize" :total="total" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadData" small />
      </div>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑车间' : '新增车间'" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="form.name" placeholder="车间名称" />
        </el-form-item>
        <el-form-item label="类型">
          <el-input v-model="form.type" placeholder="如：裁剪车间、缝制车间" />
        </el-form-item>
        <el-form-item label="负责人">
          <el-input v-model="form.manager" placeholder="负责人姓名" />
        </el-form-item>
        <el-form-item label="地址">
          <el-input v-model="form.address" type="textarea" :rows="2" placeholder="车间地址" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" placeholder="可选" />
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
import { getWorkshops, createWorkshop, updateWorkshop, deleteWorkshop, type WorkshopItem } from '@/api/production'

const loading = ref(false)
const list = ref<WorkshopItem[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({ page: 1, pageSize: 20, keyword: '' })
const form = ref({ name: '', type: '', manager: '', address: '', remark: '' })
const rules: FormRules = {
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getWorkshops(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

onMounted(loadData)

function openCreate() {
  isEdit.value = false; editingId.value = null
  form.value = { name: '', type: '', manager: '', address: '', remark: '' }
  dialogVisible.value = true
}

function openEdit(row: WorkshopItem) {
  isEdit.value = true; editingId.value = row.id
  form.value = { name: row.name, type: row.type || '', manager: row.manager || '', address: row.address || '', remark: row.remark || '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    if (isEdit.value && editingId.value) { await updateWorkshop(editingId.value, form.value); ElMessage.success('车间更新成功') }
    else { await createWorkshop(form.value); ElMessage.success('车间创建成功') }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleDelete(id: number) {
  try { await deleteWorkshop(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-workshop { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
