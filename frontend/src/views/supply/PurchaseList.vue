<template>
  <div class="page-purchase">
    <div class="page-header">
      <h2 class="page-title">采购订单</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增订单</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="订单号" clearable @keyup.enter="loadData" style="width:180px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部状态" clearable style="width:140px" @change="loadData">
            <el-option label="草稿" :value="0" /><el-option label="审批中" :value="1" />
            <el-option label="已下单" :value="2" /><el-option label="部分到货" :value="3" />
            <el-option label="已完成" :value="4" /><el-option label="已取消" :value="5" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="loadData">搜索</el-button>
          <el-button @click="query.keyword='';query.status=undefined;loadData()">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" v-loading="loading" stripe @row-click="goDetail" style="cursor:pointer">
        <el-table-column prop="orderNo" label="订单号" width="180" />
        <el-table-column prop="supplierName" label="供应商" min-width="160" />
        <el-table-column prop="typeName" label="采购类型" width="90" />
        <el-table-column label="总额" width="120">
          <template #default="{ row }">¥{{ row.totalAmount?.toFixed(2) }}</template>
        </el-table-column>
        <el-table-column prop="statusName" label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="statusTagType(row.status)" size="small">{{ row.statusName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="交货日期" width="120">
          <template #default="{ row }">{{ row.deliveryDate?.split('T')[0] || '-' }}</template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间" width="170">
          <template #default="{ row }">{{ row.createdAt?.replace('T',' ') }}</template>
        </el-table-column>
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click.stop="goDetail(row)">详情</el-button>
            <el-popconfirm title="确认删除此订单？" @confirm="handleDelete(row.id)">
              <template #reference>
                <el-button text type="danger" size="small" @click.stop>删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="query.page" v-model:page-size="query.pageSize" :total="total" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadData" small />
      </div>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑订单' : '新增订单'" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="供应商" prop="supplierId">
          <el-select v-model="form.supplierId" style="width:100%" placeholder="请选择供应商">
            <el-option v-for="s in suppliers" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="采购类型" prop="type">
          <el-select v-model="form.type" style="width:100%">
            <el-option label="物料采购" :value="0" /><el-option label="成衣采购" :value="1" />
          </el-select>
        </el-form-item>
        <el-form-item label="交货日期">
          <el-date-picker v-model="form.deliveryDate" type="date" placeholder="选择日期" style="width:100%" value-format="YYYY-MM-DD" />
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
import { useRouter } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getPurchaseOrders, createPurchaseOrder, updatePurchaseOrder, deletePurchaseOrder, getSuppliers, type PurchaseOrderRecord, type SupplierItem } from '@/api/supply'

const router = useRouter()
const loading = ref(false)
const list = ref<PurchaseOrderRecord[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()
const suppliers = ref<SupplierItem[]>([])

const query = ref({ page: 1, pageSize: 20, keyword: '', status: undefined as number | undefined })
const form = ref({ supplierId: 0, type: 0, deliveryDate: '' as string | undefined, remark: '' })
const rules: FormRules = {
  supplierId: [{ required: true, message: '请选择供应商', trigger: 'change' }],
  type: [{ required: true, message: '请选择采购类型', trigger: 'change' }],
}

function statusTagType(status: number) {
  const map: Record<number, string> = { 0: 'info', 1: 'warning', 2: '', 3: '', 4: 'success', 5: 'danger' }
  return map[status] || 'info'
}

async function loadData() {
  loading.value = true
  try { const res = await getPurchaseOrders(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

async function loadSuppliers() {
  try { const res = await getSuppliers({ pageSize: 200 }); suppliers.value = res.items } catch { /* ignore */ }
}

onMounted(() => { loadData(); loadSuppliers() })

function goDetail(row: PurchaseOrderRecord) { router.push(`/supply/purchase/${row.id}`) }

function openCreate() {
  isEdit.value = false; editingId.value = null
  form.value = { supplierId: 0, type: 0, deliveryDate: undefined, remark: '' }
  dialogVisible.value = true
}

function openEdit(row: PurchaseOrderRecord) {
  isEdit.value = true; editingId.value = row.id
  form.value = { supplierId: row.supplierId, type: row.type, deliveryDate: row.deliveryDate?.split('T')[0], remark: row.remark || '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    if (isEdit.value && editingId.value) { await updatePurchaseOrder(editingId.value, form.value); ElMessage.success('订单更新成功') }
    else { await createPurchaseOrder(form.value); ElMessage.success('订单创建成功') }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleDelete(id: number) {
  try { await deletePurchaseOrder(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-purchase { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
