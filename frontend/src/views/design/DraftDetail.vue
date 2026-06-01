<template>
  <div class="page-detail">
    <div class="page-header">
      <h2 class="page-title">{{ draft?.styleNo || '设计稿详情' }} - {{ draft?.name }}</h2>
      <div class="header-actions">
        <el-button v-if="draft?.status === 0" type="primary" @click="handleSubmit">提交审核</el-button>
        <el-button v-if="draft?.status === 1" type="success" @click="handleApprove">确认设计</el-button>
        <el-button v-if="draft?.status === 2" type="primary" @click="handleMarkSampled">标记已打样</el-button>
        <el-button v-if="draft?.status === 3" type="success" @click="handleMarkInProduction">投产</el-button>
        <el-button @click="$router.back()">返回</el-button>
      </div>
    </div>

    <div v-if="draft" class="detail-body">
      <el-card class="info-card">
        <template #header><span class="card-title">设计信息</span></template>
        <el-descriptions :column="3" border>
          <el-descriptions-item label="款号">{{ draft.styleNo }}</el-descriptions-item>
          <el-descriptions-item label="名称">{{ draft.name }}</el-descriptions-item>
          <el-descriptions-item label="设计师">{{ draft.designerName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="季节">{{ draft.seasonName }}</el-descriptions-item>
          <el-descriptions-item label="系列">{{ draft.series || '-' }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="draft.status === 0 ? 'info' : draft.status === 1 ? 'warning' : draft.status === 2 ? '' : draft.status === 3 ? 'success' : ''" size="small">{{ draft.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="图片" :span="2">{{ draft.images || '-' }}</el-descriptions-item>
          <el-descriptions-item label="设计说明" :span="3">{{ draft.description || '-' }}</el-descriptions-item>
          <el-descriptions-item label="备注" :span="3">{{ draft.remark || '-' }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <el-card class="sample-card">
        <template #header>
          <div class="card-header">
            <span class="card-title">样衣管理</span>
            <el-button type="primary" size="small" @click="openSampleCreate">
              <el-icon><Plus /></el-icon>新增样衣
            </el-button>
          </div>
        </template>
        <el-table :data="draft.samples" stripe>
          <el-table-column label="图片" width="200">
            <template #default="{ row }">{{ row.images || '-' }}</template>
          </el-table-column>
          <el-table-column prop="sizeName" label="尺码" width="80">
            <template #default="{ row }">{{ row.sizeName || '-' }}</template>
          </el-table-column>
          <el-table-column prop="material" label="面料" width="120">
            <template #default="{ row }">{{ row.material || '-' }}</template>
          </el-table-column>
          <el-table-column prop="comments" label="评语" min-width="160">
            <template #default="{ row }">{{ row.comments || '-' }}</template>
          </el-table-column>
          <el-table-column prop="statusName" label="状态" width="90">
            <template #default="{ row }">
              <el-tag :type="row.status === 0 ? 'warning' : row.status === 1 ? 'success' : 'danger'" size="small">{{ row.statusName }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="180" fixed="right">
            <template #default="{ row }">
              <el-button v-if="row.status === 0" text type="success" size="small" @click="handleSampleApprove(row.id)">通过</el-button>
              <el-button v-if="row.status === 0" text type="danger" size="small" @click="handleSampleReject(row.id)">驳回</el-button>
              <el-popconfirm title="确认删除此样衣记录？" @confirm="handleDeleteSample(row.id)">
                <template #reference>
                  <el-button text type="danger" size="small">删除</el-button>
                </template>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
        <div v-if="!draft.samples?.length" class="empty-hint">暂无样衣记录</div>
      </el-card>
    </div>

    <el-dialog v-model="sampleVisible" title="新增样衣" width="460px" @closed="resetSampleForm">
      <el-form ref="sampleFormRef" :model="sampleForm" :rules="sampleRules" label-width="80px">
        <el-form-item label="图片">
          <el-input v-model="sampleForm.images" placeholder="图片URL，多个用逗号分隔" />
        </el-form-item>
        <el-form-item label="尺码">
          <el-input v-model="sampleForm.sizeName" placeholder="如：M" />
        </el-form-item>
        <el-form-item label="面料" prop="material">
          <el-input v-model="sampleForm.material" placeholder="面料描述" />
        </el-form-item>
        <el-form-item label="评语">
          <el-input v-model="sampleForm.comments" type="textarea" :rows="2" placeholder="可选" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="sampleVisible = false">取消</el-button>
        <el-button type="primary" :loading="sampleSubmitting" @click="handleCreateSample">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getDesignDraft, submitForReview, approveDraft, markSampled, markInProduction, createSample, updateSampleStatus, deleteSample, type DesignDraftItem } from '@/api/design'

const route = useRoute()
const draft = ref<DesignDraftItem | null>(null)

const sampleVisible = ref(false)
const sampleSubmitting = ref(false)
const sampleFormRef = ref<FormInstance>()
const sampleForm = ref({ images: '', sizeName: '', material: '', comments: '' })
const sampleRules: FormRules = {
  material: [{ required: true, message: '请输入面料', trigger: 'blur' }],
}

async function loadDraft() {
  try {
    const id = Number(route.params.id)
    draft.value = await getDesignDraft(id)
  } catch (err: any) { ElMessage.error(err.message || '加载失败') }
}

onMounted(() => { loadDraft() })

// ---- Status Transitions ----
async function handleSubmit() {
  try { await submitForReview(draft.value!.id); ElMessage.success('已提交审核'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}
async function handleApprove() {
  try { await approveDraft(draft.value!.id); ElMessage.success('设计稿已确认'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}
async function handleMarkSampled() {
  try { await markSampled(draft.value!.id); ElMessage.success('已标记为已打样'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}
async function handleMarkInProduction() {
  try { await markInProduction(draft.value!.id); ElMessage.success('已投产'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

// ---- Samples ----
function openSampleCreate() {
  sampleForm.value = { images: '', sizeName: '', material: '', comments: '' }
  sampleVisible.value = true
}

async function handleCreateSample() {
  const valid = await sampleFormRef.value?.validate().catch(() => false)
  if (!valid) return
  sampleSubmitting.value = true
  try {
    await createSample(draft.value!.id, sampleForm.value)
    ElMessage.success('样衣已创建')
    sampleVisible.value = false
    await loadDraft()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { sampleSubmitting.value = false }
}

async function handleSampleApprove(sampleId: number) {
  try { await updateSampleStatus(sampleId, { status: 1 }); ElMessage.success('样衣已通过'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleSampleReject(sampleId: number) {
  try { await updateSampleStatus(sampleId, { status: 2 }); ElMessage.success('样衣已驳回'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleDeleteSample(sampleId: number) {
  try { await deleteSample(sampleId); ElMessage.success('样衣已删除'); await loadDraft() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetSampleForm() { sampleFormRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-detail { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.header-actions { display: flex; gap: 8px; }
.detail-body { display: flex; flex-direction: column; gap: 16px; }
.info-card, .sample-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.card-title { font-weight: 600; }
.card-header { display: flex; justify-content: space-between; align-items: center; }
.empty-hint { text-align: center; color: #999; padding: 24px 0; font-size: 13px; }
</style>
