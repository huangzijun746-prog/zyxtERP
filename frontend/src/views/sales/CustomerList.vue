<template>
  <div class="page-customer">
    <div class="page-header">
      <h2 class="page-title">客户管理</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增客户</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="名称/编码" clearable @keyup.enter="loadData" style="width:180px" />
        </el-form-item>
        <el-form-item label="等级">
          <el-select v-model="query.level" placeholder="全部等级" clearable style="width:120px" @change="loadData">
            <el-option label="VIP" :value="0" /><el-option label="批发" :value="1" /><el-option label="零售" :value="2" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="loadData">搜索</el-button>
          <el-button @click="query.keyword='';query.level=undefined;loadData()">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" v-loading="loading" stripe>
        <el-table-column prop="code" label="编码" width="120" />
        <el-table-column prop="name" label="名称" min-width="180" />
        <el-table-column prop="contactPerson" label="联系人" width="100">
          <template #default="{ row }">{{ row.contactPerson || '-' }}</template>
        </el-table-column>
        <el-table-column prop="phone" label="电话" width="130">
          <template #default="{ row }">{{ row.phone || '-' }}</template>
        </el-table-column>
        <el-table-column prop="levelName" label="等级" width="80" />
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除此客户？" @confirm="handleDelete(row.id)">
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑客户' : '新增客户'" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="编码" prop="code">
          <el-input v-model="form.code" placeholder="客户编码" />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="form.name" placeholder="客户名称" />
        </el-form-item>
        <el-form-item label="等级" prop="level">
          <el-select v-model="form.level" style="width:100%">
            <el-option label="VIP" :value="0" /><el-option label="批发" :value="1" /><el-option label="零售" :value="2" />
          </el-select>
        </el-form-item>
        <el-form-item label="联系人">
          <el-input v-model="form.contactPerson" placeholder="联系人姓名" />
        </el-form-item>
        <el-form-item label="电话">
          <el-input v-model="form.phone" placeholder="联系电话" />
        </el-form-item>
        <el-form-item label="地址">
          <el-input v-model="form.address" type="textarea" :rows="2" placeholder="客户地址" />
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
import { getCustomers, createCustomer, updateCustomer, deleteCustomer, type CustomerItem } from '@/api/sales'

const loading = ref(false)
const list = ref<CustomerItem[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({ page: 1, pageSize: 20, keyword: '', level: undefined as number | undefined })
const form = ref({ code: '', name: '', level: 2, contactPerson: '', phone: '', address: '', remark: '' })
const rules: FormRules = {
  code: [{ required: true, message: '请输入编码', trigger: 'blur' }],
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  level: [{ required: true, message: '请选择等级', trigger: 'change' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getCustomers(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

onMounted(loadData)

function openCreate() {
  isEdit.value = false; editingId.value = null
  form.value = { code: '', name: '', level: 2, contactPerson: '', phone: '', address: '', remark: '' }
  dialogVisible.value = true
}

function openEdit(row: CustomerItem) {
  isEdit.value = true; editingId.value = row.id
  form.value = { code: row.code, name: row.name, level: row.level, contactPerson: row.contactPerson || '', phone: row.phone || '', address: row.address || '', remark: row.remark || '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    if (isEdit.value && editingId.value) { await updateCustomer(editingId.value, form.value); ElMessage.success('客户更新成功') }
    else { await createCustomer(form.value); ElMessage.success('客户创建成功') }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleDelete(id: number) {
  try { await deleteCustomer(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-customer { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
