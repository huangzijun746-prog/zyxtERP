<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Refresh, Check, Close, Right } from '@element-plus/icons-vue'
import {
  getPendingApprovals,
  approveApproval,
  rejectApproval,
  type ApprovalItem,
  type ApprovalQuery,
  type PageResult
} from '@/api/approval'

const router = useRouter()
const loading = ref(false)
const list = ref<ApprovalItem[]>([])
const total = ref(0)
const query = reactive<ApprovalQuery>({ page: 1, pageSize: 15 })

const typeMap: Record<number, string> = {
  0: '请假', 1: '报销', 2: '出差', 3: '加班', 4: '采购', 5: '其他'
}

async function fetchData() {
  loading.value = true
  try {
    const res: PageResult<ApprovalItem> = await getPendingApprovals(query)
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function handleView(row: ApprovalItem) {
  router.push(`/approval/detail/${row.id}`)
}

async function handleApprove(row: ApprovalItem) {
  try {
    const { value: comment } = await ElMessageBox.prompt('审批意见（可选）', '通过审批', {
      confirmButtonText: '通过',
      cancelButtonText: '取消',
      inputType: 'textarea'
    })
    await approveApproval(row.id, comment || undefined)
    ElMessage.success('审批已通过')
    fetchData()
  } catch {
    // cancelled
  }
}

async function handleReject(row: ApprovalItem) {
  try {
    const { value: comment } = await ElMessageBox.prompt('驳回原因', '驳回审批', {
      confirmButtonText: '驳回',
      cancelButtonText: '取消',
      inputType: 'textarea',
      inputPlaceholder: '请输入驳回原因'
    })
    await rejectApproval(row.id, comment || '驳回')
    ElMessage.success('审批已驳回')
    fetchData()
  } catch {
    // cancelled
  }
}

function handleSearch() {
  query.page = 1
  fetchData()
}

onMounted(fetchData)
</script>

<template>
  <div class="pending-approval">
    <div class="page-header">
      <h3>待我审批</h3>
      <el-badge :value="total" :max="99" class="badge" />
    </div>

    <el-card shadow="never" class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="审批标题" clearable @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item label="类型">
          <el-select v-model="query.type" placeholder="全部" clearable>
            <el-option :value="0" label="请假" />
            <el-option :value="1" label="报销" />
            <el-option :value="2" label="出差" />
            <el-option :value="3" label="加班" />
            <el-option :value="4" label="采购" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
          <el-button :icon="Refresh" @click="fetchData">刷新</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="never">
      <div v-if="loading" v-loading="loading" style="min-height: 200px" />

      <template v-else>
        <el-empty v-if="list.length === 0" description="暂无需审批的单据" />

        <div class="approval-list" v-else>
          <div
            v-for="item in list"
            :key="item.id"
            class="approval-item"
          >
            <div class="item-main" @click="handleView(item)">
              <div class="item-info">
                <div class="item-title">{{ item.title }}</div>
                <div class="item-meta">
                  <el-tag size="small" type="info">{{ typeMap[item.type] }}</el-tag>
                  <span class="applicant">{{ item.applicantName }}</span>
                  <span class="dept">{{ item.departmentName }}</span>
                  <span class="step">第 {{ item.currentStep }}/{{ item.totalSteps }} 步</span>
                  <span class="time">{{ new Date(item.submittedAt).toLocaleString() }}</span>
                </div>
              </div>
              <el-icon><Right /></el-icon>
            </div>
            <div class="item-actions">
              <el-button type="success" :icon="Check" size="small" @click.stop="handleApprove(item)">
                通过
              </el-button>
              <el-button type="danger" :icon="Close" size="small" @click.stop="handleReject(item)">
                驳回
              </el-button>
            </div>
          </div>
        </div>

        <div class="pagination" v-if="total > (query.pageSize || 15)">
          <el-pagination
            v-model:current-page="query.page"
            v-model:page-size="query.pageSize"
            :total="total"
            :page-sizes="[10, 15, 20, 50]"
            layout="total, sizes, prev, pager, next"
            @change="fetchData"
          />
        </div>
      </template>
    </el-card>
  </div>
</template>

<style scoped>
.pending-approval {
  padding: 4px;
}
.page-header {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 16px;
}
.page-header h3 {
  margin: 0;
  font-size: 18px;
  font-weight: 600;
}
.search-card {
  margin-bottom: 16px;
}
.approval-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}
.approval-item {
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 14px 16px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  transition: box-shadow 0.2s;
}
.approval-item:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
}
.item-main {
  display: flex;
  align-items: center;
  gap: 16px;
  flex: 1;
  cursor: pointer;
}
.item-info {
  flex: 1;
}
.item-title {
  font-weight: 500;
  font-size: 15px;
  margin-bottom: 6px;
}
.item-meta {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 13px;
  color: #909399;
}
.item-actions {
  display: flex;
  gap: 8px;
}
.pagination {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}
</style>
