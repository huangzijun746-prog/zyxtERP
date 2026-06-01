<template>
  <div class="page-tx">
    <div class="page-header">
      <h2 class="page-title">{{ mode === 'in' ? '入库管理' : mode === 'out' ? '出库管理' : '库存流水' }}</h2>
    </div>

    <!-- Actions -->
    <el-card v-if="mode !== 'flow'" class="action-card">
      <el-form ref="actionFormRef" :model="actionForm" :rules="actionRules" inline>
        <el-form-item label="仓库" prop="warehouseId">
          <el-select v-model="actionForm.warehouseId" placeholder="选择仓库" style="width:160px">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="SKU" prop="productSKUId">
          <el-input-number v-model="actionForm.productSKUId" :min="1" placeholder="SKU ID" style="width:140px" />
        </el-form-item>
        <el-form-item label="数量" prop="quantity">
          <el-input-number v-model="actionForm.quantity" :min="1" style="width:120px" />
        </el-form-item>
        <el-form-item label="单据号">
          <el-input v-model="actionForm.referenceNo" placeholder="关联单据号" style="width:150px" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="actionForm.remark" placeholder="备注" style="width:150px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="actionSubmitting" @click="handleAction">
            {{ mode === 'in' ? '确认入库' : '确认出库' }}
          </el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- Transfer -->
    <el-card v-if="mode === 'transfer'" class="action-card">
      <el-form :model="transferForm" inline>
        <el-form-item label="源仓库">
          <el-select v-model="transferForm.fromWarehouseId" placeholder="选择" style="width:160px">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="目标仓库">
          <el-select v-model="transferForm.toWarehouseId" placeholder="选择" style="width:160px">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="SKU">
          <el-input-number v-model="transferForm.productSKUId" :min="1" style="width:130px" />
        </el-form-item>
        <el-form-item label="数量">
          <el-input-number v-model="transferForm.quantity" :min="1" style="width:120px" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="transferForm.remark" style="width:140px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="actionSubmitting" @click="handleTransfer">确认调拨</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- Transaction Records -->
    <el-card class="table-card">
      <el-form :model="flowQuery" inline>
        <el-form-item label="仓库">
          <el-select v-model="flowQuery.warehouseId" placeholder="全部" clearable style="width:150px">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="日期">
          <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始" end-placeholder="结束" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width:240px" />
        </el-form-item>
        <el-form-item><el-button type="primary" @click="loadFlow">查询</el-button></el-form-item>
      </el-form>

      <el-table :data="transactions" v-loading="flowLoading" stripe size="small">
        <el-table-column prop="warehouseName" label="仓库" width="100" />
        <el-table-column label="类型" width="80">
          <template #default="{ row }">
            <el-tag :type="row.type === 0 ? 'success' : row.type === 1 ? 'danger' : row.type === 2 ? 'warning' : 'info'" size="small">{{ row.typeName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="productName" label="商品" min-width="130" />
        <el-table-column prop="colorName" label="颜色" width="70" />
        <el-table-column prop="sizeName" label="尺码" width="70" />
        <el-table-column prop="quantity" label="数量" width="80" />
        <el-table-column prop="beforeQuantity" label="变动前" width="80" />
        <el-table-column prop="afterQuantity" label="变动后" width="80" />
        <el-table-column prop="referenceNo" label="单据号" width="120" />
        <el-table-column prop="createdAt" label="时间" width="160" />
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="flowQuery.page" v-model:page-size="flowQuery.pageSize" :total="flowTotal" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadFlow" small />
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { getTransactions, stockIn, stockOut, transfer, getWarehouses, type TransactionItem, type WarehouseItem } from '@/api/inventory'

const route = useRoute()
const mode = computed(() => {
  const path = route.path
  if (path.includes('stock-in')) return 'in'
  if (path.includes('stock-out')) return 'out'
  if (path.includes('transfer')) return 'transfer'
  return 'flow'
})

const warehouses = ref<WarehouseItem[]>([])
const actionSubmitting = ref(false)
const actionFormRef = ref<FormInstance>()

const actionForm = ref({
  warehouseId: 0, productSKUId: 0, quantity: 0, referenceNo: '', remark: '',
})
const actionRules: FormRules = {
  warehouseId: [{ required: true, message: '请选择仓库', trigger: 'change' }],
  productSKUId: [{ required: true, message: '请输入SKU', trigger: 'blur' }],
  quantity: [{ required: true, message: '请输入数量', trigger: 'blur' }],
}

const transferForm = ref({
  fromWarehouseId: 0, toWarehouseId: 0, productSKUId: 0, quantity: 0, remark: '',
})

// Flow
const transactions = ref<TransactionItem[]>([])
const flowTotal = ref(0)
const flowLoading = ref(false)
const dateRange = ref<[string, string] | null>(null)

const flowQuery = ref({
  page: 1, pageSize: 20,
  warehouseId: undefined as number | undefined,
})

async function loadWarehouses() {
  try { const res = await getWarehouses({ pageSize: 100 }); warehouses.value = res.items }
  catch { /* ignore */ }
}

async function loadFlow() {
  flowLoading.value = true
  try {
    const params: any = { ...flowQuery.value }
    if (dateRange.value) { params.startDate = dateRange.value[0]; params.endDate = dateRange.value[1] }
    const res = await getTransactions(params)
    transactions.value = res.items
    flowTotal.value = res.total
  } catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { flowLoading.value = false }
}

async function handleAction() {
  const valid = await actionFormRef.value?.validate().catch(() => false)
  if (!valid) return
  actionSubmitting.value = true
  try {
    if (mode.value === 'in') {
      await stockIn(actionForm.value)
      ElMessage.success('入库成功')
    } else {
      await stockOut(actionForm.value)
      ElMessage.success('出库成功')
    }
    actionForm.value = { warehouseId: 0, productSKUId: 0, quantity: 0, referenceNo: '', remark: '' }
    await loadFlow()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { actionSubmitting.value = false }
}

async function handleTransfer() {
  if (!transferForm.value.fromWarehouseId || !transferForm.value.toWarehouseId || !transferForm.value.quantity) {
    ElMessage.warning('请填写完整信息')
    return
  }
  actionSubmitting.value = true
  try {
    await transfer(transferForm.value)
    ElMessage.success('调拨成功')
    transferForm.value = { fromWarehouseId: 0, toWarehouseId: 0, productSKUId: 0, quantity: 0, remark: '' }
    await loadFlow()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { actionSubmitting.value = false }
}

onMounted(() => { loadWarehouses(); loadFlow() })
</script>

<style lang="scss" scoped>
.page-tx { padding: 20px; }
.page-header { margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.action-card { margin-bottom: 16px; background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
