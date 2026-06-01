<template>
  <div class="page-material">
    <div class="page-header">
      <h2 class="page-title">物料管理</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增物料</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="名称/编码" clearable @keyup.enter="loadData" style="width:180px" />
        </el-form-item>
        <el-form-item label="分类">
          <el-select v-model="query.category" placeholder="全部分类" clearable style="width:140px" @change="loadData">
            <el-option label="面料" :value="0" /><el-option label="里料" :value="1" />
            <el-option label="纽扣" :value="2" /><el-option label="拉链" :value="3" />
            <el-option label="线" :value="4" /><el-option label="标签" :value="5" />
            <el-option label="包装" :value="6" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="loadData">搜索</el-button>
          <el-button @click="query.keyword='';query.category=undefined;loadData()">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" v-loading="loading" stripe>
        <el-table-column prop="code" label="编码" width="120" />
        <el-table-column prop="name" label="名称" min-width="160" />
        <el-table-column prop="categoryName" label="分类" width="80" />
        <el-table-column prop="spec" label="规格" width="120">
          <template #default="{ row }">{{ row.spec || '--' }}</template>
        </el-table-column>
        <el-table-column prop="unit" label="单位" width="60">
          <template #default="{ row }">{{ row.unit || '--' }}</template>
        </el-table-column>
        <el-table-column prop="referencePrice" label="参考价" width="100">
          <template #default="{ row }">{{ row.referencePrice ? '¥' + row.referencePrice.toFixed(2) : '--' }}</template>
        </el-table-column>
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除此物料？" @confirm="handleDelete(row.id)">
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑物料' : '新增物料'" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="form.code" placeholder="物料编码" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="form.name" placeholder="物料名称" />
        </el-form-item>
        <el-form-item label="分类" prop="category">
          <el-select v-model="form.category" style="width:100%">
            <el-option label="面料" :value="0" /><el-option label="里料" :value="1" />
            <el-option label="纽扣" :value="2" /><el-option label="拉链" :value="3" />
            <el-option label="线" :value="4" /><el-option label="标签" :value="5" />
            <el-option label="包装" :value="6" />
          </el-select>
        </el-form-item>
        <el-form-item label="规格">
          <el-input v-model="form.spec" placeholder="规格说明" />
        </el-form-item>
        <el-form-item label="单位">
          <el-input v-model="form.unit" placeholder="如：米、个、卷" />
        </el-form-item>
        <el-form-item label="参考价">
          <el-input-number v-model="form.referencePrice" :min="0" :precision="2" style="width:100%" />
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
import { getMaterials, createMaterial, updateMaterial, deleteMaterial, type MaterialItem } from '@/api/supply'

const loading = ref(false)
const list = ref<MaterialItem[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({ page: 1, pageSize: 20, keyword: '', category: undefined as number | undefined })
const form = ref({ code: '', name: '', category: 0, spec: '', unit: '', referencePrice: undefined as number | undefined, remark: '' })
const rules: FormRules = {
  code: [{ required: true, message: '请输入编码', trigger: 'blur' }],
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  category: [{ required: true, message: '请选择分类', trigger: 'change' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getMaterials(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

onMounted(loadData)

function openCreate() {
  isEdit.value = false; editingId.value = null
  form.value = { code: '', name: '', category: 0, spec: '', unit: '', referencePrice: undefined, remark: '' }
  dialogVisible.value = true
}

function openEdit(row: MaterialItem) {
  isEdit.value = true; editingId.value = row.id
  form.value = { code: row.code, name: row.name, category: row.category, spec: row.spec || '', unit: row.unit || '', referencePrice: row.referencePrice, remark: row.remark || '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    if (isEdit.value && editingId.value) { await updateMaterial(editingId.value, form.value); ElMessage.success('物料更新成功') }
    else { await createMaterial(form.value); ElMessage.success('物料创建成功') }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleDelete(id: number) {
  try { await deleteMaterial(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-material { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
