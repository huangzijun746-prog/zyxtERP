<template>
  <div class="page-sales">
    <div class="page-header">
      <h2 class="page-title">销售订单</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增订单</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="订单号/客户" clearable @keyup.enter="loadData" style="width:180px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部状态" clearable style="width:120px" @change="loadData">
            <el-option label="待确认" :value="0" /><el-option label="已确认" :value="1" />
            <el-option label="配货中" :value="2" /><el-option label="已发货" :value="3" />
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
        <el-table-column prop="customerName" label="客户" min-width="160" />
        <el-table-column label="总额" width="120">
          <template #default="{ row }">¥{{ row.totalAmount?.toFixed(2) }}</template>
        </el-table-column>
        <el-table-column prop="statusName" label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'warning' : row.status === 3 ? '' : row.status === 4 ? 'success' : row.status === 5 ? 'danger' : 'info'" size="small">{{ row.statusName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="交货日期" width="120">
          <template #default="{ row }">{{ row.deliveryDate?.split('T')[0] || '-' }}</template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间" width="170">
          <template #default="{ row }">{{ row.createdAt?.replace('T',' ') }}</template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click.stop="goDetail(row)">详情</el-button>
            <el-button v-if="row.status === 0" text type="success" size="small" @click.stop="handleConfirm(row.id)">确认</el-button>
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

    <el-dialog v-model="dialogVisible" title="新增销售订单" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="客户" prop="customerId">
          <el-select v-model="form.customerId" style="width:100%" placeholder="请选择客户">
            <el-option v-for="c in customers" :key="c.id" :label="c.name" :value="c.id" />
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
import { getSalesOrders, createSalesOrder, deleteSalesOrder, confirmSalesOrder, type SalesOrderRecord } from '@/api/sales'
import { getCustomers, type CustomerItem } from '@/api/sales'

const router = useRouter()
const loading = ref(false)
const list = ref<SalesOrderRecord[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const submitting = ref(false)
const formRef = ref<FormInstance>()
const customers = ref<CustomerItem[]>([])

const query = ref({ page: 1, pageSize: 20, keyword: '', status: undefined as number | undefined })
const form = ref({ customerId: 0, deliveryDate: '' as string | undefined, remark: '' })
const rules: FormRules = {
  customerId: [{ required: true, message: '请选择客户', trigger: 'change' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getSalesOrders(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

async function loadCustomers() {
  try { const res = await getCustomers({ pageSize: 200 }); customers.value = res.items } catch { /* ignore */ }
}

onMounted(() => { loadData(); loadCustomers() })

function goDetail(row: SalesOrderRecord) { router.push(`/sales/order/${row.id}`) }

function openCreate() {
  form.value = { customerId: 0, deliveryDate: undefined, remark: '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    await createSalesOrder(form.value)
    ElMessage.success('订单创建成功')
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleConfirm(id: number) {
  try { await confirmSalesOrder(id); ElMessage.success('订单已确认'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleDelete(id: number) {
  try { await deleteSalesOrder(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-sales { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
