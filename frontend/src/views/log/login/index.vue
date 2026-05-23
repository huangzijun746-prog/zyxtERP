<template>
  <div class="log-page">
    <div class="page-header">
      <h2 class="page-title">登录日志</h2>
    </div>

    <el-card class="filter-card">
      <el-form :model="filter" inline>
        <el-form-item label="用户名">
          <el-input v-model="filter.username" placeholder="用户名" clearable style="width:160px" />
        </el-form-item>
        <el-form-item label="登录状态">
          <el-select v-model="filter.isSuccess" placeholder="全部" clearable style="width:120px">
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
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="reset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card>
      <el-table :data="list" stripe v-loading="loading" max-height="calc(100vh - 280px)">
        <el-table-column prop="id" label="ID" width="70" />
        <el-table-column prop="username" label="用户名" width="120" />
        <el-table-column prop="loginType" label="类型" width="100">
          <template #default="{ row }">
            <el-tag size="small" :type="row.loginType === 'Login' ? 'primary' : row.loginType === 'Logout' ? 'info' : 'warning'">
              {{ row.loginType === 'Login' ? '登录' : row.loginType === 'Logout' ? '退出' : '刷新令牌' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="isSuccess" label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.isSuccess ? 'success' : 'danger'" size="small">
              {{ row.isSuccess ? '成功' : '失败' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="failReason" label="失败原因" min-width="140" show-overflow-tooltip>
          <template #default="{ row }">{{ row.failReason || '--' }}</template>
        </el-table-column>
        <el-table-column prop="ipAddress" label="IP地址" width="150" />
        <el-table-column prop="location" label="登录地点" width="130">
          <template #default="{ row }">{{ row.location || '--' }}</template>
        </el-table-column>
        <el-table-column prop="userAgent" label="设备/浏览器" min-width="200" show-overflow-tooltip />
        <el-table-column prop="createdAt" label="登录时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createdAt) }}</template>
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
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { getLoginLogs, type LoginLogItem, type LogQueryParams } from '@/api/log'

const loading = ref(false)
const list = ref<LoginLogItem[]>([])
const total = ref(0)
const dateRange = ref<[string, string] | null>(null)

const filter = reactive<LogQueryParams>({
  page: 1,
  pageSize: 20,
})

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
    const res = await getLoginLogs({ ...filter })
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
  filter.username = undefined
  filter.isSuccess = undefined
  dateRange.value = null
  search()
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
