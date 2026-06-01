<template>
  <div class="page-production">
    <div class="page-header">
      <h2 class="page-title">生产工单</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增工单</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="工单号/SKU" clearable @keyup.enter="loadData" style="width:180px" />
        </el-form-item>
        <el-form-item label="车间">
          <el-select v-model="query.workshopId" placeholder="全部车间" clearable style="width:160px" @change="loadData">
            <el-option v-for="w in workshops" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部状态" clearable style="width:120px" @change="loadData">
            <el-option label="待排产" :value="0" /><el-option label="生产中" :value="1" />
            <el-option label="已完成" :value="2" /><el-option label="已取消" :value="3" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="loadData">搜索</el-button>
          <el-button @click="query.keyword='';query.workshopId=undefined;query.status=undefined;loadData()">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" v-loading="loading" stripe @row-click="goDetail" style="cursor:pointer">
        <el-table-column prop="orderNo" label="工单号" width="170" />
        <el-table-column prop="skuName" label="SKU" min-width="160">
          <template #default="{ row }">{{ row.skuName || '-' }}</template>
        </el-table-column>
        <el-table-column prop="workshopName" label="车间" width="120" />
        <el-table-column label="计划/已产" width="130">
          <template #default="{ row }">{{ row.producedQty }} / {{ row.quantity }}</template>
        </el-table-column>
        <el-table-column prop="statusName" label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'warning' : row.status === 1 ? '' : row.status === 2 ? 'success' : 'info'" size="small">{{ row.statusName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="计划日期" width="120">
          <template #default="{ row }">{{ row.planDate?.split('T')[0] || '-' }}</template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click.stop="goDetail(row)">详情</el-button>
            <el-button v-if="row.status === 0" text type="success" size="small" @click.stop="handleStart(row.id)">开始</el-button>
            <el-popconfirm title="确认删除此工单？" @confirm="handleDelete(row.id)">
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

    <el-dialog v-model="dialogVisible" title="新增工单" width="500px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="SKU" prop="productSKUId">
          <el-select v-model="form.productSKUId" style="width:100%" placeholder="请选择商品SKU" filterable>
            <el-option v-for="s in skus" :key="s.id" :label="`${s.colorName} ${s.sizeName} [${s.skuCode || s.barcode}]`" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="车间" prop="workshopId">
          <el-select v-model="form.workshopId" style="width:100%" placeholder="请选择车间">
            <el-option v-for="w in workshops" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="数量" prop="quantity">
          <el-input-number v-model="form.quantity" :min="1" style="width:100%" />
        </el-form-item>
        <el-form-item label="计划日期">
          <el-date-picker v-model="form.planDate" type="date" placeholder="选择日期" style="width:100%" value-format="YYYY-MM-DD" />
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
import { getProductionOrders, createProductionOrder, deleteProductionOrder, startProductionOrder, type ProductionOrderItem } from '@/api/production'
import { getWorkshops, type WorkshopItem } from '@/api/production'
import { getSKUs } from '@/api/product'

const router = useRouter()
const loading = ref(false)
const list = ref<ProductionOrderItem[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const submitting = ref(false)
const formRef = ref<FormInstance>()
const workshops = ref<WorkshopItem[]>([])
const skus = ref<any[]>([])

const query = ref({ page: 1, pageSize: 20, keyword: '', workshopId: undefined as number | undefined, status: undefined as number | undefined })
const form = ref({ productSKUId: 0, workshopId: 0, quantity: 1, planDate: '' as string | undefined, remark: '' })
const rules: FormRules = {
  productSKUId: [{ required: true, message: '请选择SKU', trigger: 'change' }],
  workshopId: [{ required: true, message: '请选择车间', trigger: 'change' }],
  quantity: [{ required: true, message: '请输入数量', trigger: 'blur' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getProductionOrders(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

async function loadOptions() {
  try {
    const [w, s] = await Promise.all([getWorkshops({ pageSize: 200 }), getSKUs({ pageSize: 500 })])
    workshops.value = w.items
    skus.value = s.items
  } catch { /* ignore */ }
}

onMounted(() => { loadData(); loadOptions() })

function goDetail(row: ProductionOrderItem) { router.push(`/production/order/${row.id}`) }

function openCreate() {
  form.value = { productSKUId: 0, workshopId: 0, quantity: 1, planDate: undefined, remark: '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    await createProductionOrder(form.value)
    ElMessage.success('工单创建成功')
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleStart(id: number) {
  try { await startProductionOrder(id); ElMessage.success('工单已开始生产'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleDelete(id: number) {
  try { await deleteProductionOrder(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-production { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
