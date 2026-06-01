<template>
  <div class="page-check">
    <div class="page-header">
      <h2 class="page-title">盘点管理</h2>
      <el-button type="primary" @click="openCreate">
        <el-icon><Plus /></el-icon>新建盘点单
      </el-button>
    </div>

    <el-card class="table-card">
      <el-table :data="list" v-loading="loading" stripe @row-click="goDetail" style="cursor:pointer">
        <el-table-column prop="checkNo" label="盘点单号" width="160" />
        <el-table-column prop="warehouseName" label="仓库" width="120" />
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="row.status === 2 ? 'success' : row.status === 1 ? 'warning' : 'info'" size="small">{{ row.statusName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="150" />
        <el-table-column prop="createdAt" label="创建时间" width="160" />
        <el-table-column label="操作" width="120" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click.stop="goDetail(row)">查看</el-button>
            <el-button v-if="row.status === 1" text type="success" size="small" @click.stop="handleComplete(row.id)">完成</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="query.page" v-model:page-size="query.pageSize" :total="total" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadData" small />
      </div>
    </el-card>

    <!-- Create Dialog -->
    <el-dialog v-model="dialogVisible" title="新建盘点单" width="400px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-form-item label="仓库" prop="warehouseId">
          <el-select v-model="form.warehouseId" style="width:100%">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>

    <!-- Detail Drawer -->
    <el-drawer v-model="drawerVisible" title="盘点单详情" size="600px">
      <template v-if="currentCheck">
        <el-descriptions :column="2" border size="small" class="check-info">
          <el-descriptions-item label="盘点单号">{{ currentCheck.checkNo }}</el-descriptions-item>
          <el-descriptions-item label="仓库">{{ currentCheck.warehouseName }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="currentCheck.status === 2 ? 'success' : currentCheck.status === 1 ? 'warning' : 'info'" size="small">{{ currentCheck.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="完成时间">{{ currentCheck.completedAt || '-' }}</el-descriptions-item>
        </el-descriptions>

        <el-divider />

        <div v-if="currentCheck.status !== 2" class="add-item-section">
          <h4>添加盘点明细</h4>
          <el-form :model="itemForm" inline>
            <el-form-item label="SKU ID">
              <el-input-number v-model="itemForm.productSKUId" :min="1" style="width:130px" />
            </el-form-item>
            <el-form-item label="账面数">
              <el-input-number v-model="itemForm.bookQuantity" :min="0" style="width:110px" />
            </el-form-item>
            <el-form-item label="实盘数">
              <el-input-number v-model="itemForm.actualQuantity" :min="0" style="width:110px" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="addItem">添加</el-button>
            </el-form-item>
          </el-form>
        </div>

        <el-table :data="currentCheck.items" stripe size="small">
          <el-table-column prop="skuCode" label="SKU编码" width="120" />
          <el-table-column prop="productName" label="商品" min-width="130" />
          <el-table-column prop="colorName" label="颜色" width="70" />
          <el-table-column prop="sizeName" label="尺码" width="70" />
          <el-table-column prop="bookQuantity" label="账面数" width="80" />
          <el-table-column prop="actualQuantity" label="实盘数" width="80" />
          <el-table-column label="差异" width="80">
            <template #default="{ row }">
              <span :style="{ color: row.difference !== 0 ? '#f43f5e' : undefined }">
                {{ row.difference > 0 ? '+' : '' }}{{ row.difference }}
              </span>
            </template>
          </el-table-column>
        </el-table>
      </template>
    </el-drawer>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getChecks, getCheck, createCheck, addCheckItem, completeCheck, getWarehouses, type CheckRecord, type WarehouseItem } from '@/api/inventory'

const loading = ref(false)
const list = ref<CheckRecord[]>([])
const total = ref(0)
const warehouses = ref<WarehouseItem[]>([])
const dialogVisible = ref(false)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({ page: 1, pageSize: 20 })

const form = ref({ warehouseId: 0, remark: '' })
const rules: FormRules = { warehouseId: [{ required: true, message: '请选择仓库', trigger: 'change' }] }

// Drawer
const drawerVisible = ref(false)
const currentCheck = ref<CheckRecord | null>(null)
const itemForm = ref({ productSKUId: 0, bookQuantity: 0, actualQuantity: 0 })

async function loadData() {
  loading.value = true
  try { const res = await getChecks(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

async function loadWarehouses() {
  try { const res = await getWarehouses({ pageSize: 100 }); warehouses.value = res.items }
  catch { /* ignore */ }
}

onMounted(() => { loadData(); loadWarehouses() })

function openCreate() { form.value = { warehouseId: 0, remark: '' }; dialogVisible.value = true }

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    await createCheck(form.value)
    ElMessage.success('盘点单创建成功')
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '创建失败') }
  finally { submitting.value = false }
}

async function goDetail(row: CheckRecord) {
  try {
    currentCheck.value = await getCheck(row.id)
    drawerVisible.value = true
  } catch (err: any) { ElMessage.error(err.message || '加载失败') }
}

async function addItem() {
  if (!itemForm.value.productSKUId) { ElMessage.warning('请输入SKU ID'); return }
  try {
    await addCheckItem(currentCheck.value!.id, itemForm.value)
    ElMessage.success('明细已添加')
    currentCheck.value = await getCheck(currentCheck.value!.id)
  } catch (err: any) { ElMessage.error(err.message || '添加失败') }
}

async function handleComplete(id: number) {
  try {
    await completeCheck(id)
    ElMessage.success('盘点已完成')
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
}
</script>

<style lang="scss" scoped>
.page-check { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
.check-info { margin-bottom: 16px; }
.add-item-section { margin-bottom: 16px; }
</style>
