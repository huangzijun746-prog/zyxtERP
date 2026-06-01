<template>
  <div class="page-detail">
    <div class="page-header">
      <h2 class="page-title">{{ order?.orderNo || '工单详情' }}</h2>
      <div class="header-actions">
        <el-button v-if="order?.status === 1" type="success" @click="handleComplete">完成工单</el-button>
        <el-button v-if="order?.status === 1" type="primary" @click="openProgress">记录进度</el-button>
        <el-button @click="$router.back()">返回</el-button>
      </div>
    </div>

    <div v-if="order" class="detail-body">
      <el-card class="info-card">
        <template #header><span class="card-title">工单信息</span></template>
        <el-descriptions :column="3" border>
          <el-descriptions-item label="工单号">{{ order.orderNo }}</el-descriptions-item>
          <el-descriptions-item label="SKU">{{ order.skuName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="车间">{{ order.workshopName }}</el-descriptions-item>
          <el-descriptions-item label="计划数量">{{ order.quantity }}</el-descriptions-item>
          <el-descriptions-item label="已产数量">{{ order.producedQty }}</el-descriptions-item>
          <el-descriptions-item label="不良数">{{ order.defectQty }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="order.status === 0 ? 'warning' : order.status === 1 ? '' : order.status === 2 ? 'success' : 'info'" size="small">{{ order.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="计划日期">{{ order.planDate?.split('T')[0] || '-' }}</el-descriptions-item>
          <el-descriptions-item label="备注">{{ order.remark || '-' }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <el-card v-if="steps.length > 0" class="step-card">
        <template #header>
          <div class="card-header">
            <span class="card-title">工序定义</span>
            <el-button type="primary" size="small" @click="openStepCreate">
              <el-icon><Plus /></el-icon>新增工序
            </el-button>
          </div>
        </template>
        <el-table :data="steps" stripe>
          <el-table-column prop="sortOrder" label="排序" width="60" align="center" />
          <el-table-column prop="name" label="名称" min-width="140" />
          <el-table-column prop="standardHours" label="标准工时(H)" width="110" align="center" />
          <el-table-column prop="description" label="说明" min-width="160">
            <template #default="{ row }">{{ row.description || '-' }}</template>
          </el-table-column>
          <el-table-column label="操作" width="80" fixed="right">
            <template #default="{ row }">
              <el-popconfirm title="确认删除此工序？" @confirm="handleDeleteStep(row.id)">
                <template #reference>
                  <el-button text type="danger" size="small">删除</el-button>
                </template>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <el-card class="progress-card">
        <template #header><span class="card-title">生产进度</span></template>
        <el-table :data="order.progresses" stripe>
          <el-table-column prop="stepName" label="工序" width="120" />
          <el-table-column prop="completedQty" label="完成数量" width="100" align="center" />
          <el-table-column prop="operatorName" label="操作人" width="100">
            <template #default="{ row }">{{ row.operatorName || '-' }}</template>
          </el-table-column>
          <el-table-column prop="createdAt" label="记录时间" width="170">
            <template #default="{ row }">{{ row.createdAt?.replace('T',' ') }}</template>
          </el-table-column>
        </el-table>
        <div v-if="!order.progresses?.length" class="empty-hint">暂无生产记录</div>
      </el-card>
    </div>

    <!-- Record Progress Dialog -->
    <el-dialog v-model="progressVisible" title="记录生产进度" width="400px" @closed="resetProgressForm">
      <el-form ref="progressFormRef" :model="progressForm" :rules="progressRules" label-width="80px">
        <el-form-item label="工序" prop="productionStepId">
          <el-select v-model="progressForm.productionStepId" style="width:100%">
            <el-option v-for="s in steps" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="完成数量" prop="completedQty">
          <el-input-number v-model="progressForm.completedQty" :min="1" style="width:100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="progressVisible = false">取消</el-button>
        <el-button type="primary" :loading="progressSubmitting" @click="handleRecordProgress">确定</el-button>
      </template>
    </el-dialog>

    <!-- Add Step Dialog -->
    <el-dialog v-model="stepVisible" title="新增工序" width="400px" @closed="resetStepForm">
      <el-form ref="stepFormRef" :model="stepForm" :rules="stepRules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="stepForm.name" placeholder="如：裁剪、车缝" />
        </el-form-item>
        <el-form-item label="排序" prop="sortOrder">
          <el-input-number v-model="stepForm.sortOrder" :min="1" style="width:100%" />
        </el-form-item>
        <el-form-item label="标准工时" prop="standardHours">
          <el-input-number v-model="stepForm.standardHours" :min="0" :precision="1" style="width:100%" />
        </el-form-item>
        <el-form-item label="说明">
          <el-input v-model="stepForm.description" placeholder="可选" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="stepVisible = false">取消</el-button>
        <el-button type="primary" :loading="stepSubmitting" @click="handleCreateStep">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getProductionOrder, completeProductionOrder, recordProgress, getSteps, createStep, deleteStep, type ProductionOrderItem, type ProductionStepItem } from '@/api/production'

const route = useRoute()
const order = ref<ProductionOrderItem | null>(null)
const steps = ref<ProductionStepItem[]>([])

const progressVisible = ref(false)
const progressSubmitting = ref(false)
const progressFormRef = ref<FormInstance>()
const progressForm = ref({ productionStepId: 0, completedQty: 1 })
const progressRules: FormRules = {
  productionStepId: [{ required: true, message: '请选择工序', trigger: 'change' }],
  completedQty: [{ required: true, message: '请输入数量', trigger: 'blur' }],
}

const stepVisible = ref(false)
const stepSubmitting = ref(false)
const stepFormRef = ref<FormInstance>()
const stepForm = ref({ name: '', sortOrder: 1, standardHours: 0, description: '' })
const stepRules: FormRules = {
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  sortOrder: [{ required: true, message: '请输入排序', trigger: 'blur' }],
  standardHours: [{ required: true, message: '请输入标准工时', trigger: 'blur' }],
}

async function loadOrder() {
  try {
    const id = Number(route.params.id)
    order.value = await getProductionOrder(id)
  } catch (err: any) { ElMessage.error(err.message || '加载失败') }
}

async function loadSteps() {
  try { steps.value = await getSteps() } catch { /* ignore */ }
}

onMounted(() => { loadOrder(); loadSteps() })

// ---- Progress ----
function openProgress() {
  progressForm.value = { productionStepId: 0, completedQty: 1 }
  progressVisible.value = true
}

async function handleRecordProgress() {
  const valid = await progressFormRef.value?.validate().catch(() => false)
  if (!valid) return
  progressSubmitting.value = true
  try {
    await recordProgress(order.value!.id, progressForm.value)
    ElMessage.success('进度已记录')
    progressVisible.value = false
    await loadOrder()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { progressSubmitting.value = false }
}

function resetProgressForm() { progressFormRef.value?.resetFields() }

// ---- Complete ----
async function handleComplete() {
  try {
    await completeProductionOrder(order.value!.id)
    ElMessage.success('工单已完成')
    await loadOrder()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

// ---- Steps ----
function openStepCreate() {
  stepForm.value = { name: '', sortOrder: steps.value.length + 1, standardHours: 0, description: '' }
  stepVisible.value = true
}

async function handleCreateStep() {
  const valid = await stepFormRef.value?.validate().catch(() => false)
  if (!valid) return
  stepSubmitting.value = true
  try {
    await createStep(stepForm.value)
    ElMessage.success('工序已创建')
    stepVisible.value = false
    steps.value = await getSteps()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { stepSubmitting.value = false }
}

async function handleDeleteStep(id: number) {
  try {
    await deleteStep(id)
    ElMessage.success('工序已删除')
    steps.value = await getSteps()
  } catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetStepForm() { stepFormRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-detail { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.header-actions { display: flex; gap: 8px; }
.detail-body { display: flex; flex-direction: column; gap: 16px; }
.info-card, .step-card, .progress-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.card-title { font-weight: 600; }
.card-header { display: flex; justify-content: space-between; align-items: center; }
.empty-hint { text-align: center; color: #999; padding: 24px 0; font-size: 13px; }
</style>
