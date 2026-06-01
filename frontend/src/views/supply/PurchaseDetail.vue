<template>
  <div class="page-detail">
    <div class="page-header">
      <h2 class="page-title">{{ order?.orderNo || '订单详情' }}</h2>
      <div class="header-actions">
        <el-button v-if="order?.status === 0" type="success" @click="handleSubmit">提交订单</el-button>
        <el-button v-if="order?.status === 2 || order?.status === 3" type="warning" @click="openReceive">到货确认</el-button>
        <el-button @click="$router.back()">返回</el-button>
      </div>
    </div>

    <div v-if="order" class="detail-body">
      <el-card class="info-card">
        <template #header><span class="card-title">订单信息</span></template>
        <el-descriptions :column="3" border>
          <el-descriptions-item label="订单号">{{ order.orderNo }}</el-descriptions-item>
          <el-descriptions-item label="供应商">{{ order.supplierName }}</el-descriptions-item>
          <el-descriptions-item label="采购类型">{{ order.typeName }}</el-descriptions-item>
          <el-descriptions-item label="总额">¥{{ order.totalAmount?.toFixed(2) }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="statusTagType(order.status)" size="small">{{ order.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="交货日期">{{ order.deliveryDate?.split('T')[0] || '-' }}</el-descriptions-item>
          <el-descriptions-item label="备注" :span="3">{{ order.remark || '-' }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <el-card class="items-card">
        <template #header>
          <div class="card-header">
            <span class="card-title">采购明细</span>
            <el-button v-if="order.status === 0" type="primary" size="small" @click="openItemCreate">
              <el-icon><Plus /></el-icon>新增明细
            </el-button>
          </div>
        </template>
        <el-table :data="order.items" stripe>
          <el-table-column label="物料/SKU" min-width="160">
            <template #default="{ row }">{{ row.skuName || row.materialName || '-' }}</template>
          </el-table-column>
          <el-table-column prop="quantity" label="数量" width="100" align="center" />
          <el-table-column label="单价" width="120">
            <template #default="{ row }">¥{{ row.unitPrice?.toFixed(2) }}</template>
          </el-table-column>
          <el-table-column label="金额" width="120">
            <template #default="{ row }">¥{{ row.amount?.toFixed(2) }}</template>
          </el-table-column>
          <el-table-column label="已到货" width="100" align="center">
            <template #default="{ row }">
              <span :class="{ 'received-full': row.receivedQuantity >= row.quantity }">{{ row.receivedQuantity }}</span>
            </template>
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
        <div v-if="!order.items?.length" class="empty-hint">暂无采购明细</div>
      </el-card>
    </div>

    <!-- Add Item Dialog -->
    <el-dialog v-model="itemDialogVisible" title="新增采购明细" width="450px" @closed="resetItemForm">
      <el-form ref="itemFormRef" :model="itemForm" :rules="itemRules" label-width="80px">
        <el-form-item label="物料" prop="materialId">
          <el-select v-model="itemForm.materialId" style="width:100%" placeholder="请选择物料" clearable>
            <el-option v-for="m in materials" :key="m.id" :label="`${m.name} (${m.code})`" :value="m.id" />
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

    <!-- Receive Dialog -->
    <el-dialog v-model="receiveVisible" title="到货确认" width="550px">
      <el-table :data="receiveItems" stripe>
        <el-table-column label="物料/SKU" min-width="140">
          <template #default="{ row }">{{ row.skuName || row.materialName || '-' }}</template>
        </el-table-column>
        <el-table-column prop="quantity" label="订购数" width="80" align="center" />
        <el-table-column label="已到货" width="80" align="center">
          <template #default="{ row }">{{ row.receivedQuantity }}</template>
        </el-table-column>
        <el-table-column label="本次到货" width="140">
          <template #default="{ row }">
            <el-input-number v-model="row.receiveQty" :min="0" :max="row.quantity - row.receivedQuantity" size="small" style="width:110px" />
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <el-button @click="receiveVisible = false">取消</el-button>
        <el-button type="primary" :loading="receiveSubmitting" @click="handleReceive">确认到货</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import {
  getPurchaseOrder, createOrderItem, deleteOrderItem,
  submitPurchaseOrder, receivePurchaseOrder,
  getMaterials,
  type PurchaseOrderRecord, type MaterialItem,
} from '@/api/supply'

const route = useRoute()
const order = ref<PurchaseOrderRecord | null>(null)
const materials = ref<MaterialItem[]>([])

const itemDialogVisible = ref(false)
const itemSubmitting = ref(false)
const itemFormRef = ref<FormInstance>()
const itemForm = ref({ materialId: undefined as number | undefined, quantity: 1, unitPrice: 0 })
const itemRules: FormRules = {
  materialId: [{ required: true, message: '请选择物料', trigger: 'change' }],
  quantity: [{ required: true, message: '请输入数量', trigger: 'blur' }],
  unitPrice: [{ required: true, message: '请输入单价', trigger: 'blur' }],
}

const receiveVisible = ref(false)
const receiveSubmitting = ref(false)

interface ReceiveRow extends Record<string, any> {
  itemId: number
  skuName?: string
  materialName?: string
  quantity: number
  receivedQuantity: number
  receiveQty: number
}

const receiveItems = ref<ReceiveRow[]>([])

function statusTagType(status: number) {
  const map: Record<number, string> = { 0: 'info', 1: 'warning', 2: '', 3: '', 4: 'success', 5: 'danger' }
  return map[status] || 'info'
}

async function loadOrder() {
  try {
    const id = Number(route.params.id)
    order.value = await getPurchaseOrder(id)
  } catch (err: any) {
    ElMessage.error(err.message || '加载失败')
  }
}

async function loadMaterials() {
  try { const res = await getMaterials({ pageSize: 200 }); materials.value = res.items } catch { /* ignore */ }
}

onMounted(() => { loadOrder(); loadMaterials() })

// ---- Items ----
function openItemCreate() {
  itemForm.value = { materialId: undefined, quantity: 1, unitPrice: 0 }
  itemDialogVisible.value = true
}

async function handleCreateItem() {
  const valid = await itemFormRef.value?.validate().catch(() => false)
  if (!valid) return
  itemSubmitting.value = true
  try {
    await createOrderItem(order.value!.id, itemForm.value as any)
    ElMessage.success('明细添加成功')
    itemDialogVisible.value = false
    await loadOrder()
  } catch (err: any) {
    ElMessage.error(err.message || '添加失败')
  } finally { itemSubmitting.value = false }
}

async function handleDeleteItem(itemId: number) {
  try {
    await deleteOrderItem(itemId)
    ElMessage.success('明细已删除')
    await loadOrder()
  } catch (err: any) {
    ElMessage.error(err.message || '删除失败')
  }
}

function resetItemForm() { itemFormRef.value?.resetFields() }

// ---- Submit ----
async function handleSubmit() {
  try {
    await ElMessageBox.confirm('确认提交此订单？提交后不可修改。', '提示', { type: 'warning' })
    await submitPurchaseOrder(order.value!.id)
    ElMessage.success('订单已提交')
    await loadOrder()
  } catch { /* cancelled */ }
}

// ---- Receive ----
function openReceive() {
  receiveItems.value = (order.value!.items || []).map(item => ({
    itemId: item.id,
    skuName: item.skuName,
    materialName: item.materialName,
    quantity: item.quantity,
    receivedQuantity: item.receivedQuantity,
    receiveQty: 0,
  }))
  receiveVisible.value = true
}

async function handleReceive() {
  const payload = receiveItems.value
    .filter(r => r.receiveQty > 0)
    .map(r => ({ itemId: r.itemId, receivedQuantity: r.receiveQty }))
  if (payload.length === 0) {
    ElMessage.warning('请输入到货数量')
    return
  }
  receiveSubmitting.value = true
  try {
    await receivePurchaseOrder(order.value!.id, payload)
    ElMessage.success('到货确认成功')
    receiveVisible.value = false
    await loadOrder()
  } catch (err: any) {
    ElMessage.error(err.message || '操作失败')
  } finally { receiveSubmitting.value = false }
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
.received-full { color: #67c23a; font-weight: 600; }
</style>
