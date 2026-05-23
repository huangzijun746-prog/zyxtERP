<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus, Search, Refresh, View } from '@element-plus/icons-vue'
import {
  getApprovalList,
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

const statusMap: Record<number, { label: string; type: string }> = {
  0: { label: '审批中', type: 'warning' },
  1: { label: '已通过', type: 'success' },
  2: { label: '已驳回', type: 'danger' },
  3: { label: '已撤回', type: 'info' }
}

async function fetchData() {
  loading.value = true
  try {
    const res: PageResult<ApprovalItem> = await getApprovalList(query)
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function handleCreate() {
  router.push('/approval/create')
}

function handleView(row: ApprovalItem) {
  router.push(`/approval/detail/${row.id}`)
}

function handleSearch() {
  query.page = 1
  fetchData()
}

onMounted(fetchData)
</script>

<template>
  <div class="approval-list">
    <div class="page-header">
      <h3>审批列表</h3>
      <el-button type="primary" :icon="Plus" @click="handleCreate">发起审批</el-button>
    </div>

    <el-card shadow="never" class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="审批标题" clearable @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部" clearable>
            <el-option :value="0" label="审批中" />
            <el-option :value="1" label="已通过" />
            <el-option :value="2" label="已驳回" />
            <el-option :value="3" label="已撤回" />
          </el-select>
        </el-form-item>
        <el-form-item label="类型">
          <el-select v-model="query.type" placeholder="全部" clearable>
            <el-option :value="0" label="请假" />
            <el-option :value="1" label="报销" />
            <el-option :value="2" label="出差" />
            <el-option :value="3" label="加班" />
            <el-option :value="4" label="采购" />
            <el-option :value="5" label="其他" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
          <el-button :icon="Refresh" @click="fetchData">刷新</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="never">
      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="id" label="编号" width="70" />
        <el-table-column prop="title" label="标题" min-width="200">
          <template #default="{ row }">
            <el-link type="primary" @click="handleView(row)">{{ row.title }}</el-link>
          </template>
        </el-table-column>
        <el-table-column label="类型" width="80">
          <template #default="{ row }">{{ typeMap[row.type] || '-' }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="statusMap[row.status]?.type" size="small">
              {{ statusMap[row.status]?.label }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="applicantName" label="申请人" width="120" />
        <el-table-column label="审批进度" width="140">
          <template #default="{ row }">
            <span>{{ row.currentStep }} / {{ row.totalSteps }}</span>
          </template>
        </el-table-column>
        <el-table-column label="提交时间" width="170">
          <template #default="{ row }">
            {{ new Date(row.submittedAt).toLocaleString() }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" :icon="View" @click="handleView(row)">查看</el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="pagination">
        <el-pagination
          v-model:current-page="query.page"
          v-model:page-size="query.pageSize"
          :total="total"
          :page-sizes="[10, 15, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @change="fetchData"
        />
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.approval-list {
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
.search-card {
  margin-bottom: 16px;
}
.pagination {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}
</style>
