<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowLeft, Check, Close, Right, Plus } from '@element-plus/icons-vue'
import {
  getApproval,
  createApproval,
  approveApproval,
  rejectApproval,
  transferApproval,
  type ApprovalItem,
  type CreateApprovalParams
} from '@/api/approval'

const route = useRoute()
const router = useRouter()
const approvalId = computed(() => route.params.id as string | undefined)
const isCreate = computed(() => approvalId.value === 'create')
const loading = ref(false)
const submitting = ref(false)
const approval = ref<ApprovalItem | null>(null)

const typeMap: Record<number, string> = {
  0: '请假', 1: '报销', 2: '出差', 3: '加班', 4: '采购', 5: '其他'
}

const actionLabel: Record<number, string> = {
  0: '提交', 1: '通过', 2: '驳回', 3: '转交', 4: '撤回'
}

const form = ref<CreateApprovalParams>({
  title: '',
  type: 0,
  content: '',
  departmentId: 1,
  remark: '',
  steps: [{ stepOrder: 1, approverId: 0 }]
})

function addStep() {
  form.value.steps.push({ stepOrder: form.value.steps.length + 1, approverId: 0 })
}

function removeStep(index: number) {
  if (form.value.steps.length > 1) {
    form.value.steps.splice(index, 1)
    form.value.steps.forEach((s, i) => (s.stepOrder = i + 1))
  }
}

async function loadApproval(id: number) {
  loading.value = true
  try {
    approval.value = await getApproval(id)
  } finally {
    loading.value = false
  }
}

async function handleCreate() {
  submitting.value = true
  try {
    await createApproval(form.value)
    ElMessage.success('审批提交成功')
    router.back()
  } catch {
    // error handled by interceptor
  } finally {
    submitting.value = false
  }
}

async function handleApprove() {
  if (!approval.value) return
  try {
    const { value: comment } = await ElMessageBox.prompt('审批意见（可选）', '通过审批', {
      confirmButtonText: '通过',
      inputType: 'textarea'
    })
    await approveApproval(approval.value.id, comment || undefined)
    ElMessage.success('审批已通过')
    loadApproval(approval.value.id)
  } catch {
    // cancelled
  }
}

async function handleReject() {
  if (!approval.value) return
  try {
    const { value: comment } = await ElMessageBox.prompt('驳回原因', '驳回审批', {
      confirmButtonText: '驳回',
      inputType: 'textarea',
      inputPlaceholder: '请输入驳回原因'
    })
    await rejectApproval(approval.value.id, comment || '驳回')
    ElMessage.success('审批已驳回')
    loadApproval(approval.value.id)
  } catch {
    // cancelled
  }
}

async function handleTransfer() {
  if (!approval.value) return
  try {
    const { value: transferToId } = await ElMessageBox.prompt('转交目标用户ID', '转交审批', {
      confirmButtonText: '确定转交',
      inputType: 'text',
      inputPlaceholder: '请输入用户ID'
    })
    if (!transferToId) return
    const { value: comment } = await ElMessageBox.prompt('转交备注（可选）', '转交备注', {
      confirmButtonText: '确定',
      inputType: 'textarea'
    })
    await transferApproval(approval.value.id, parseInt(transferToId), comment || undefined)
    ElMessage.success('转交成功')
    loadApproval(approval.value.id)
  } catch {
    // cancelled
  }
}

function goBack() {
  router.back()
}

onMounted(() => {
  if (!isCreate.value && approvalId.value) {
    loadApproval(parseInt(approvalId.value))
  }
})
</script>

<template>
  <div class="approval-detail" v-loading="loading">
    <div class="page-header">
      <el-button :icon="ArrowLeft" @click="goBack">返回</el-button>
      <h3>{{ isCreate ? '发起审批' : '审批详情' }}</h3>
      <div></div>
    </div>

    <!-- Create form -->
    <template v-if="isCreate">
      <el-card shadow="never">
        <el-form :model="form" label-width="80px">
          <el-form-item label="标题" required>
            <el-input v-model="form.title" placeholder="请输入审批标题" />
          </el-form-item>
          <el-form-item label="类型" required>
            <el-select v-model="form.type" style="width: 200px">
              <el-option :value="0" label="请假" />
              <el-option :value="1" label="报销" />
              <el-option :value="2" label="出差" />
              <el-option :value="3" label="加班" />
              <el-option :value="4" label="采购" />
              <el-option :value="5" label="其他" />
            </el-select>
          </el-form-item>
          <el-form-item label="内容">
            <el-input v-model="form.content" type="textarea" :rows="5" placeholder="请输入审批内容" />
          </el-form-item>
          <el-form-item label="备注">
            <el-input v-model="form.remark" type="textarea" :rows="2" placeholder="备注信息" />
          </el-form-item>

          <el-divider content-position="left">审批流程设置</el-divider>

          <div class="step-list">
            <div v-for="(step, index) in form.steps" :key="index" class="step-row">
              <el-tag type="primary" size="small">第{{ step.stepOrder }}步</el-tag>
              <el-input
                v-model="step.approverId"
                placeholder="审批人用户ID"
                style="width: 200px"
              />
              <el-button
                v-if="form.steps.length > 1"
                type="danger"
                :icon="'Delete'"
                circle
                size="small"
                @click="removeStep(index)"
              />
            </div>
            <el-button :icon="Plus" size="small" @click="addStep">添加审批步骤</el-button>
          </div>

          <el-form-item style="margin-top: 20px">
            <el-button type="primary" :loading="submitting" @click="handleCreate">提交审批</el-button>
          </el-form-item>
        </el-form>
      </el-card>
    </template>

    <!-- Detail view -->
    <template v-else-if="approval">
      <!-- Status & Actions -->
      <el-card shadow="never" class="status-card">
        <div class="approval-status-header">
          <div>
            <h2>{{ approval.title }}</h2>
            <div class="status-meta">
              <el-tag :type="['warning', 'success', 'danger', 'info'][approval.status]" size="default">
                {{ ['审批中', '已通过', '已驳回', '已撤回'][approval.status] }}
              </el-tag>
              <span>{{ typeMap[approval.type] }}</span>
              <span>申请人: {{ approval.applicantName }}</span>
              <span>部门: {{ approval.departmentName }}</span>
            </div>
          </div>

          <div class="action-buttons" v-if="approval.status === 0">
            <el-button type="primary" :icon="'Share'" @click="handleTransfer">转交</el-button>
            <el-button type="danger" :icon="Close" @click="handleReject">驳回</el-button>
            <el-button type="success" :icon="Check" @click="handleApprove">通过</el-button>
          </div>
        </div>
      </el-card>

      <el-row :gutter="20" style="margin-top: 16px">
        <!-- Content -->
        <el-col :span="16">
          <el-card shadow="never">
            <template #header>审批内容</template>
            <div class="content-text" v-if="approval.content">{{ approval.content }}</div>
            <div v-else class="no-content">暂无详细内容</div>
            <div v-if="approval.remark" class="remark">
              <strong>备注：</strong>{{ approval.remark }}
            </div>
          </el-card>

          <!-- Timeline -->
          <el-card shadow="never" style="margin-top: 16px">
            <template #header>审批流程</template>
            <el-steps :active="approval.currentStep - 1" finish-status="success" align-center>
              <el-step
                v-for="s in approval.steps"
                :key="s.stepOrder"
                :title="`第${s.stepOrder}步`"
                :description="s.approverName || `审批人ID: ${s.approverId}`"
                :status="s.status === 1 ? 'success' : s.status === 2 ? 'error' : undefined"
              />
            </el-steps>
          </el-card>

          <!-- Records -->
          <el-card shadow="never" style="margin-top: 16px">
            <template #header>审批记录</template>
            <el-timeline v-if="approval.records.length > 0">
              <el-timeline-item
                v-for="r in approval.records"
                :key="r.id"
                :timestamp="new Date(r.operatedAt).toLocaleString()"
                :type="['primary', 'success', 'danger', 'warning', 'info'][r.action]"
              >
                <strong>{{ r.operatorName }}</strong>
                {{ actionLabel[r.action] }}
                <span v-if="r.comment"> - {{ r.comment }}</span>
              </el-timeline-item>
            </el-timeline>
            <div v-else class="no-content">暂无记录</div>
          </el-card>
        </el-col>

        <!-- Sidebar -->
        <el-col :span="8">
          <el-card shadow="never">
            <template #header>基本信息</template>
            <div class="info-item">
              <span class="info-label">编号</span>
              <span>#{{ approval.id }}</span>
            </div>
            <div class="info-item">
              <span class="info-label">审批类型</span>
              <span>{{ typeMap[approval.type] }}</span>
            </div>
            <div class="info-item">
              <span class="info-label">当前进度</span>
              <span>{{ approval.currentStep }} / {{ approval.totalSteps }}</span>
            </div>
            <div class="info-item">
              <span class="info-label">提交时间</span>
              <span>{{ new Date(approval.submittedAt).toLocaleString() }}</span>
            </div>
            <div class="info-item" v-if="approval.completedAt">
              <span class="info-label">完成时间</span>
              <span>{{ new Date(approval.completedAt).toLocaleString() }}</span>
            </div>
          </el-card>
        </el-col>
      </el-row>
    </template>
  </div>
</template>

<style scoped>
.approval-detail {
  padding: 4px;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
.page-header h3 {
  margin: 0;
  font-size: 18px;
  font-weight: 600;
}
.status-card {
  border-left: 4px solid #409eff;
}
.approval-status-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
}
.approval-status-header h2 {
  margin: 0 0 8px 0;
  font-size: 20px;
}
.status-meta {
  display: flex;
  align-items: center;
  gap: 16px;
  color: #909399;
  font-size: 13px;
}
.action-buttons {
  display: flex;
  gap: 8px;
}
.content-text {
  font-size: 14px;
  line-height: 1.8;
  white-space: pre-wrap;
}
.no-content {
  text-align: center;
  color: #c0c4cc;
  padding: 30px 0;
}
.remark {
  margin-top: 16px;
  padding-top: 16px;
  border-top: 1px solid #ebeef5;
  font-size: 13px;
  color: #909399;
}
.step-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
}
.step-row {
  display: flex;
  align-items: center;
  gap: 12px;
}
.info-item {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  font-size: 13px;
  border-bottom: 1px solid #f5f7fa;
}
.info-label {
  color: #909399;
}
</style>
