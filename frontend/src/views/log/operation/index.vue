<template>
  <div class="log-page">
    <div class="page-header">
      <h2 class="page-title">操作日志</h2>
    </div>

    <el-card class="filter-card">
      <el-form :model="filter" inline>
        <el-form-item label="操作模块">
          <el-select v-model="filter.module" placeholder="全部" clearable style="width:140px">
            <el-option v-for="m in modules" :key="m" :label="m" :value="m" />
          </el-select>
        </el-form-item>
        <el-form-item label="操作类型">
          <el-select v-model="filter.action" placeholder="全部" clearable style="width:120px">
            <el-option v-for="a in actions" :key="a" :label="a" :value="a" />
          </el-select>
        </el-form-item>
        <el-form-item label="操作人">
          <el-input v-model="filter.username" placeholder="用户名" clearable style="width:140px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="filter.isSuccess" placeholder="全部" clearable style="width:100px">
            <el-option label="成功" :value="true" />
            <el-option label="失败" :value="false" />
          </el-select>
        </el-form-item>
        <el-form-item label="时间范围">
          <el-date-picker
            v-model="dateRange"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始"
            end-placeholder="结束"
            value-format="YYYY-MM-DDTHH:mm:ss"
            style="width:360px"
          />
        </el-form-item>
        <el-form-item>
          <el-input v-model="filter.keyword" placeholder="关键词搜索" clearable style="width:180px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="reset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card>
      <el-table :data="list" stripe v-loading="loading" max-height="calc(100vh - 320px)">
        <el-table-column prop="id" label="ID" width="70" />
        <el-table-column prop="username" label="操作人" width="100" />
        <el-table-column prop="module" label="模块" width="100">
          <template #default="{ row }">
            <el-tag size="small">{{ row.module }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="action" label="操作" width="90" />
        <el-table-column prop="description" label="描述" min-width="180" show-overflow-tooltip />
        <el-table-column prop="requestMethod" label="请求方式" width="90" />
        <el-table-column prop="requestUrl" label="请求地址" min-width="200" show-overflow-tooltip />
        <el-table-column prop="ipAddress" label="IP地址" width="140" />
        <el-table-column prop="elapsedMs" label="耗时(ms)" width="90" align="right" />
        <el-table-column prop="isSuccess" label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.isSuccess ? 'success' : 'danger'" size="small">
              {{ row.isSuccess ? '成功' : '失败' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="操作时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createdAt) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="70" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click="showDetail(row)">详情</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-pagination
        class="pagination"
        v-model:current-page="filter.page"
        v-model:page-size="filter.pageSize"
        :total="total"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        @change="fetchData"
      />
    </el-card>

    <el-dialog v-model="detailVisible" title="操作日志详情" width="650px">
      <el-descriptions :column="2" border v-if="detail">
        <el-descriptions-item label="ID">{{ detail.id }}</el-descriptions-item>
        <el-descriptions-item label="操作人">{{ detail.username || '--' }}</el-descriptions-item>
        <el-descriptions-item label="模块">{{ detail.module }}</el-descriptions-item>
        <el-descriptions-item label="操作">{{ detail.action }}</el-descriptions-item>
        <el-descriptions-item label="请求方式">{{ detail.requestMethod }}</el-descriptions-item>
        <el-descriptions-item label="IP地址">{{ detail.ipAddress || '--' }}</el-descriptions-item>
        <el-descriptions-item label="请求地址" :span="2">{{ detail.requestUrl }}</el-descriptions-item>
        <el-descriptions-item label="描述" :span="2">{{ detail.description || '--' }}</el-descriptions-item>
        <el-descriptions-item label="耗时(ms)">{{ detail.elapsedMs || '--' }}</el-descriptions-item>
        <el-descriptions-item label="状态">
          <el-tag :type="detail.isSuccess ? 'success' : 'danger'" size="small">
            {{ detail.isSuccess ? '成功' : '失败' }}
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="错误信息" :span="2" v-if="detail.errorMessage">
          {{ detail.errorMessage }}
        </el-descriptions-item>
        <el-descriptions-item label="UserAgent" :span="2">{{ detail.userAgent || '--' }}</el-descriptions-item>
        <el-descriptions-item label="操作时间" :span="2">{{ formatTime(detail.createdAt) }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import { getOperationLogs, type OperationLogItem, type LogQueryParams } from '@/api/log'

const loading = ref(false)
const list = ref<OperationLogItem[]>([])
const total = ref(0)
const detailVisible = ref(false)
const detail = ref<OperationLogItem | null>(null)
const dateRange = ref<[string, string] | null>(null)

const filter = reactive<LogQueryParams>({
  page: 1,
  pageSize: 20,
})

const modules = ['Auth', 'User', 'Department', 'Employee', 'Role', 'Task', 'Approval', 'Notice', 'File', 'Log']
const actions = ['Login', 'Logout', 'Create', 'Update', 'Delete', 'View', 'Approve', 'Reject', 'Upload', 'Download']

async function fetchData() {
  loading.value = true
  try {
    if (dateRange.value) {
      filter.startTime = dateRange.value[0]
      filter.endTime = dateRange.value[1]
    } else {
      filter.startTime = undefined
      filter.endTime = undefined
    }
    const res = await getOperationLogs({ ...filter })
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function search() {
  filter.page = 1
  fetchData()
}

function reset() {
  filter.module = undefined
  filter.action = undefined
  filter.username = undefined
  filter.isSuccess = undefined
  filter.keyword = undefined
  dateRange.value = null
  search()
}

function showDetail(row: OperationLogItem) {
  detail.value = row
  detailVisible.value = true
}

function formatTime(t: string) {
  if (!t) return '--'
  return new Date(t).toLocaleString('zh-CN')
}

onMounted(fetchData)
</script>

<style lang="scss" scoped>
.log-page {
  .page-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
  .filter-card { margin-bottom: 16px; }
  .pagination { margin-top: 16px; justify-content: flex-end; }
}
</style>
