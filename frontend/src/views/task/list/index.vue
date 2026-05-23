<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search, Refresh, Edit, Delete, View } from '@element-plus/icons-vue'
import {
  getTaskList,
  updateTaskStatus,
  deleteTask,
  type TaskItem,
  type TaskQuery,
  type PageResult
} from '@/api/task'

const router = useRouter()
const loading = ref(false)
const list = ref<TaskItem[]>([])
const total = ref(0)
const query = reactive<TaskQuery>({ page: 1, pageSize: 15 })

const statusMap: Record<number, { label: string; type: string }> = {
  0: { label: '待办', type: 'info' },
  1: { label: '进行中', type: 'warning' },
  2: { label: '已完成', type: 'success' },
  3: { label: '已关闭', type: 'danger' }
}

const priorityMap: Record<number, { label: string; color: string }> = {
  0: { label: '低', color: '#909399' },
  1: { label: '中', color: '#409eff' },
  2: { label: '高', color: '#e6a23c' },
  3: { label: '紧急', color: '#f56c6c' }
}

async function fetchData() {
  loading.value = true
  try {
    const res: PageResult<TaskItem> = await getTaskList(query)
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function handleCreate() {
  router.push('/task/detail/create')
}

function handleEdit(row: TaskItem) {
  router.push(`/task/detail/${row.id}`)
}

function handleView(row: TaskItem) {
  router.push(`/task/detail/${row.id}?readonly=1`)
}

async function handleDelete(row: TaskItem) {
  await ElMessageBox.confirm(`确定删除任务 "${row.title}" 吗？`, '提示', { type: 'warning' })
  await deleteTask(row.id)
  ElMessage.success('删除成功')
  fetchData()
}

async function handleStatusChange(row: TaskItem, status: number) {
  await updateTaskStatus(row.id, status)
  ElMessage.success('状态更新成功')
  fetchData()
}

function handleSearch() {
  query.page = 1
  fetchData()
}

onMounted(fetchData)
</script>

<template>
  <div class="task-list">
    <div class="page-header">
      <h3>任务列表</h3>
      <el-button type="primary" :icon="Plus" @click="handleCreate">新增任务</el-button>
    </div>

    <!-- Search -->
    <el-card shadow="never" class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="标题/描述" clearable @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部" clearable>
            <el-option :value="0" label="待办" />
            <el-option :value="1" label="进行中" />
            <el-option :value="2" label="已完成" />
            <el-option :value="3" label="已关闭" />
          </el-select>
        </el-form-item>
        <el-form-item label="优先级">
          <el-select v-model="query.priority" placeholder="全部" clearable>
            <el-option :value="0" label="低" />
            <el-option :value="1" label="中" />
            <el-option :value="2" label="高" />
            <el-option :value="3" label="紧急" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
          <el-button :icon="Refresh" @click="fetchData">刷新</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- Table -->
    <el-card shadow="never">
      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="id" label="ID" width="70" />
        <el-table-column prop="title" label="标题" min-width="200">
          <template #default="{ row }">
            <el-link type="primary" @click="handleView(row)">{{ row.title }}</el-link>
          </template>
        </el-table-column>
        <el-table-column label="优先级" width="90" align="center">
          <template #default="{ row }">
            <el-tag :color="priorityMap[row.priority]?.color" effect="dark" size="small">
              {{ priorityMap[row.priority]?.label }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="130">
          <template #default="{ row }">
            <el-select
              :model-value="row.status"
              size="small"
              style="width: 110px"
              @change="handleStatusChange(row, $event)"
            >
              <el-option :value="0" label="待办" />
              <el-option :value="1" label="进行中" />
              <el-option :value="2" label="已完成" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column prop="assigneeName" label="负责人" width="120">
          <template #default="{ row }">
            {{ row.assigneeName || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="进度" width="120">
          <template #default="{ row }">
            <el-progress :percentage="row.progress" :stroke-width="6" :show-text="true" />
          </template>
        </el-table-column>
        <el-table-column prop="dueDate" label="截止日期" width="120" />
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" :icon="View" @click="handleView(row)">查看</el-button>
            <el-button link type="warning" :icon="Edit" @click="handleEdit(row)">编辑</el-button>
            <el-button link type="danger" :icon="Delete" @click="handleDelete(row)">删除</el-button>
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
.task-list {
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
