<template>
  <div class="page-detail">
    <div class="page-header">
      <h2 class="page-title">{{ order?.orderNo || '订单详情' }}</h2>
      <div class="header-actions">
        <el-button v-if="order?.status === 0" type="success" @click="handleConfirm">确认订单</el-button>
        <el-button v-if="order?.status === 1 || order?.status === 2" type="warning" @click="handleShip">发货</el-button>
        <el-button v-if="order?.status === 3" type="success" @click="handleComplete">完成</el-button>
        <el-button @click="$router.back()">返回</el-button>
      </div>
    </div>

    <div v-if="order" class="detail-body">
      <el-card class="info-card">
        <template #header><span class="card-title">订单信息</span></template>
        <el-descriptions :column="3" border>
          <el-descriptions-item label="订单号">{{ order.orderNo }}</el-descriptions-item>
          <el-descriptions-item label="客户">{{ order.customerName }}</el-descriptions-item>
          <el-descriptions-item label="总额">¥{{ order.totalAmount?.toFixed(2) }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="order.status === 0 ? 'warning' : order.status === 3 ? '' : order.status === 4 ? 'success' : order.status === 5 ? 'danger' : 'info'" size="small">{{ order.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="交货日期">{{ order.deliveryDate?.split('T')[0] || '-' }}</el-descriptions-item>
          <el-descriptions-item label="备注">{{ order.remark || '-' }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <el-card class="items-card">
        <template #header>
          <div class="card-header">
            <span class="card-title">订单明细</span>
            <el-button v-if="order.status === 0" type="primary" size="small" @click="openItemCreate">
              <el-icon><Plus /></el-icon>新增明细
            </el-button>
          </div>
        </template>
        <el-table :data="order.items" stripe>
          <el-table-column prop="skuName" label="SKU" min-width="180">
            <template #default="{ row }">{{ row.skuName || '-' }}</template>
          </el-table-column>
          <el-table-column prop="quantity" label="数量" width="100" align="center" />
          <el-table-column label="单价" width="120">
            <template #default="{ row }">¥{{ row.unitPrice?.toFixed(2) }}</template>
          </el-table-column>
          <el-table-column label="金额" width="120">
            <template #default="{ row }">¥{{ row.amount?.toFixed(2) }}</template>
          </el-table-column>
          <el-table-column v-if="order.status === 0" label="操作" width="80" fixed="right">
            <template #default="{ row }">
              <el-popconfirm title="确认删除此明细？" @confirm="handleDeleteItem(row.id)">
                <template #reference>
                  <el-button text type="danger" size="small">删除</el-button>
                </template>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
        <div v-if="!order.items?.length" class="empty-hint">暂无订单明细</div>
      </el-card>
    </div>

    <!-- Add Item Dialog -->
    <el-dialog v-model="itemDialogVisible" title="新增订单明细" width="450px" @closed="resetItemForm">
      <el-form ref="itemFormRef" :model="itemForm" :rules="itemRules" label-width="80px">
        <el-form-item label="SKU" prop="productSKUId">
          <el-select v-model="itemForm.productSKUId" style="width:100%" placeholder="请选择商品SKU" filterable>
            <el-option v-for="s in skus" :key="s.id" :label="`${s.colorName} ${s.sizeName} [${s.skuCode || s.barcode}]`" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="数量" prop="quantity">
          <el-input-number v-model="itemForm.quantity" :min="1" style="width:100%" />
        </el-form-item>
        <el-form-item label="单价" prop="unitPrice">
          <el-input-number v-model="itemForm.unitPrice" :min="0" :precision="2" style="width:100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="itemDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="itemSubmitting" @click="handleCreateItem">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getSalesOrder, createSalesItem, deleteSalesItem, confirmSalesOrder, shipSalesOrder, completeSalesOrder, type SalesOrderRecord } from '@/api/sales'
import { getSKUs } from '@/api/product'

const route = useRoute()
const order = ref<SalesOrderRecord | null>(null)
const skus = ref<any[]>([])

const itemDialogVisible = ref(false)
const itemSubmitting = ref(false)
const itemFormRef = ref<FormInstance>()
const itemForm = ref({ productSKUId: 0, quantity: 1, unitPrice: 0 })
const itemRules: FormRules = {
  productSKUId: [{ required: true, message: '请选择SKU', trigger: 'change' }],
  quantity: [{ required: true, message: '请输入数量', trigger: 'blur' }],
  unitPrice: [{ required: true, message: '请输入单价', trigger: 'blur' }],
}

async function loadOrder() {
  try {
    const id = Number(route.params.id)
    order.value = await getSalesOrder(id)
  } catch (err: any) { ElMessage.error(err.message || '加载失败') }
}

async function loadSKUs() {
  try { const res = await getSKUs({ pageSize: 500 }); skus.value = res.items } catch { /* ignore */ }
}

onMounted(() => { loadOrder(); loadSKUs() })

// ---- Items ----
function openItemCreate() {
  itemForm.value = { productSKUId: 0, quantity: 1, unitPrice: 0 }
  itemDialogVisible.value = true
}

async function handleCreateItem() {
  const valid = await itemFormRef.value?.validate().catch(() => false)
  if (!valid) return
  itemSubmitting.value = true
  try {
    await createSalesItem(order.value!.id, itemForm.value)
    ElMessage.success('明细添加成功')
    itemDialogVisible.value = false
    await loadOrder()
  } catch (err: any) { ElMessage.error(err.message || '添加失败') }
  finally { itemSubmitting.value = false }
}

async function handleDeleteItem(itemId: number) {
  try {
    await deleteSalesItem(itemId)
    ElMessage.success('明细已删除')
    await loadOrder()
  } catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetItemForm() { itemFormRef.value?.resetFields() }

// ---- Actions ----
async function handleConfirm() {
  try { await confirmSalesOrder(order.value!.id); ElMessage.success('订单已确认'); await loadOrder() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleShip() {
  try { await shipSalesOrder(order.value!.id); ElMessage.success('订单已发货'); await loadOrder() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleComplete() {
  try { await completeSalesOrder(order.value!.id); ElMessage.success('订单已完成'); await loadOrder() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}
</script>

<style lang="scss" scoped>
.page-detail { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.header-actions { display: flex; gap: 8px; }
.detail-body { display: flex; flex-direction: column; gap: 16px; }
.info-card, .items-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.card-title { font-weight: 600; }
.card-header { display: flex; justify-content: space-between; align-items: center; }
.empty-hint { text-align: center; color: #999; padding: 24px 0; font-size: 13px; }
</style>
