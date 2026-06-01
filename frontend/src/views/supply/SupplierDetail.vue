<template>
  <div class="page-detail">
    <div class="page-header">
      <h2 class="page-title">{{ supplier?.name || '供应商详情' }}</h2>
      <el-button @click="$router.back()">返回</el-button>
    </div>

    <div v-if="supplier" class="detail-body">
      <el-card class="info-card">
        <template #header><span class="card-title">基本信息</span></template>
        <el-descriptions :column="3" border>
          <el-descriptions-item label="编码">{{ supplier.code }}</el-descriptions-item>
          <el-descriptions-item label="名称">{{ supplier.name }}</el-descriptions-item>
          <el-descriptions-item label="供应类型">{{ supplier.typeName }}</el-descriptions-item>
          <el-descriptions-item label="联系人">{{ supplier.contactPerson || '-' }}</el-descriptions-item>
          <el-descriptions-item label="电话">{{ supplier.phone || '-' }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="supplier.status === 0 ? 'success' : supplier.status === 1 ? 'warning' : 'info'" size="small">{{ supplier.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="地址" :span="3">{{ supplier.address || '-' }}</el-descriptions-item>
          <el-descriptions-item label="备注" :span="3">{{ supplier.remark || '-' }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <el-card class="rating-card">
        <template #header>
          <div class="card-header">
            <span class="card-title">供应商评价</span>
            <el-button type="primary" size="small" @click="openRatingCreate">
              <el-icon><Plus /></el-icon>新增评价
            </el-button>
          </div>
        </template>
        <el-table :data="supplier.ratings" stripe>
          <el-table-column prop="qualityScore" label="质量分" width="100" align="center">
            <template #default="{ row }">
              <el-tag :type="row.qualityScore >= 80 ? 'success' : row.qualityScore >= 60 ? 'warning' : 'danger'" size="small">{{ row.qualityScore }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="deliveryScore" label="交货分" width="100" align="center">
            <template #default="{ row }">
              <el-tag :type="row.deliveryScore >= 80 ? 'success' : row.deliveryScore >= 60 ? 'warning' : 'danger'" size="small">{{ row.deliveryScore }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="serviceScore" label="服务分" width="100" align="center">
            <template #default="{ row }">
              <el-tag :type="row.serviceScore >= 80 ? 'success' : row.serviceScore >= 60 ? 'warning' : 'danger'" size="small">{{ row.serviceScore }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="content" label="评价内容" min-width="180">
            <template #default="{ row }">{{ row.content || '-' }}</template>
          </el-table-column>
          <el-table-column prop="ratingDate" label="评价日期" width="120">
            <template #default="{ row }">{{ row.ratingDate?.split('T')[0] }}</template>
          </el-table-column>
          <el-table-column label="操作" width="80" fixed="right">
            <template #default="{ row }">
              <el-popconfirm title="确认删除此评价？" @confirm="handleDeleteRating(row.id)">
                <template #reference>
                  <el-button text type="danger" size="small">删除</el-button>
                </template>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
        <div v-if="!supplier.ratings?.length" class="empty-hint">暂无评价记录</div>
      </el-card>
    </div>

    <el-dialog v-model="ratingVisible" title="新增评价" width="450px" @closed="resetRatingForm">
      <el-form ref="ratingFormRef" :model="ratingForm" :rules="ratingRules" label-width="80px">
        <el-form-item label="质量分" prop="qualityScore">
          <el-input-number v-model="ratingForm.qualityScore" :min="0" :max="100" style="width:100%" />
        </el-form-item>
        <el-form-item label="交货分" prop="deliveryScore">
          <el-input-number v-model="ratingForm.deliveryScore" :min="0" :max="100" style="width:100%" />
        </el-form-item>
        <el-form-item label="服务分" prop="serviceScore">
          <el-input-number v-model="ratingForm.serviceScore" :min="0" :max="100" style="width:100%" />
        </el-form-item>
        <el-form-item label="评价内容">
          <el-input v-model="ratingForm.content" type="textarea" :rows="3" placeholder="可选" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="ratingVisible = false">取消</el-button>
        <el-button type="primary" :loading="ratingSubmitting" @click="handleCreateRating">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getSupplier, createRating, deleteRating, type SupplierItem } from '@/api/supply'

const route = useRoute()
const supplier = ref<SupplierItem | null>(null)
const ratingVisible = ref(false)
const ratingSubmitting = ref(false)
const ratingFormRef = ref<FormInstance>()

const ratingForm = ref({ qualityScore: 80, deliveryScore: 80, serviceScore: 80, content: '' })
const ratingRules: FormRules = {
  qualityScore: [{ required: true, message: '请输入质量分', trigger: 'blur' }],
  deliveryScore: [{ required: true, message: '请输入交货分', trigger: 'blur' }],
  serviceScore: [{ required: true, message: '请输入服务分', trigger: 'blur' }],
}

async function loadSupplier() {
  try {
    const id = Number(route.params.id)
    supplier.value = await getSupplier(id)
  } catch (err: any) {
    ElMessage.error(err.message || '加载失败')
  }
}

onMounted(loadSupplier)

function openRatingCreate() {
  ratingForm.value = { qualityScore: 80, deliveryScore: 80, serviceScore: 80, content: '' }
  ratingVisible.value = true
}

async function handleCreateRating() {
  const valid = await ratingFormRef.value?.validate().catch(() => false)
  if (!valid) return
  ratingSubmitting.value = true
  try {
    await createRating(supplier.value!.id, ratingForm.value)
    ElMessage.success('评价创建成功')
    ratingVisible.value = false
    await loadSupplier()
  } catch (err: any) {
    ElMessage.error(err.message || '创建失败')
  } finally { ratingSubmitting.value = false }
}

async function handleDeleteRating(ratingId: number) {
  try {
    await deleteRating(ratingId)
    ElMessage.success('评价已删除')
    await loadSupplier()
  } catch (err: any) {
    ElMessage.error(err.message || '删除失败')
  }
}

function resetRatingForm() { ratingFormRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-detail { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.detail-body { display: flex; flex-direction: column; gap: 16px; }
.info-card, .rating-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.card-title { font-weight: 600; }
.card-header { display: flex; justify-content: space-between; align-items: center; }
.empty-hint { text-align: center; color: #999; padding: 24px 0; font-size: 13px; }
</style>
