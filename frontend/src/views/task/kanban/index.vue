<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Refresh, Plus, Clock, Loading, CircleCheck } from '@element-plus/icons-vue'
import {
  getTaskList,
  updateTaskStatus,
  type TaskItem,
  type TaskQuery,
  type PageResult
} from '@/api/task'

const router = useRouter()
const loading = ref(false)
const columns = reactive([
  { status: 0, title: '待办', icon: Clock, color: '#909399', tasks: [] as TaskItem[] },
  { status: 1, title: '进行中', icon: Loading, color: '#409eff', tasks: [] as TaskItem[] },
  { status: 2, title: '已完成', icon: CircleCheck, color: '#67c23a', tasks: [] as TaskItem[] }
])

const priorityColor: Record<number, string> = {
  0: '#909399',
  1: '#409eff',
  2: '#e6a23c',
  3: '#f56c6c'
}

async function fetchData() {
  loading.value = true
  try {
    const res: PageResult<TaskItem> = await getTaskList({ page: 1, pageSize: 100 })
    columns[0].tasks = res.items.filter(t => t.status === 0)
    columns[1].tasks = res.items.filter(t => t.status === 1)
    columns[2].tasks = res.items.filter(t => t.status === 2)
  } finally {
    loading.value = false
  }
}

function handleCreate() {
  router.push('/task/detail/create')
}

function openDetail(id: number) {
  router.push(`/task/detail/${id}`)
}

function onDragStart(e: DragEvent, task: TaskItem) {
  if (e.dataTransfer) {
    e.dataTransfer.setData('taskId', String(task.id))
    e.dataTransfer.setData('fromStatus', String(task.status))
    e.dataTransfer.effectAllowed = 'move'
  }
}

function onDragOver(e: DragEvent) {
  e.preventDefault()
  if (e.dataTransfer) e.dataTransfer.dropEffect = 'move'
}

async function onDrop(e: DragEvent, toStatus: number) {
  e.preventDefault()
  const taskId = e.dataTransfer?.getData('taskId')
  const fromStatus = e.dataTransfer?.getData('fromStatus')
  if (!taskId || parseInt(fromStatus!) === toStatus) return

  await updateTaskStatus(parseInt(taskId), toStatus)
  ElMessage.success('任务状态已更新')
  fetchData()
}

function getProgressColor(p: number) {
  if (p >= 100) return '#67c23a'
  if (p >= 50) return '#409eff'
  return '#e6a23c'
}

onMounted(fetchData)
</script>

<template>
  <div class="kanban-view">
    <div class="page-header">
      <h3>看板视图</h3>
      <div>
        <el-button :icon="Refresh" @click="fetchData">刷新</el-button>
        <el-button type="primary" :icon="Plus" @click="handleCreate">新增任务</el-button>
      </div>
    </div>

    <div class="kanban-board" v-loading="loading">
      <div
        v-for="col in columns"
        :key="col.status"
        class="kanban-column"
        @dragover="onDragOver"
        @drop="onDrop($event, col.status)"
      >
        <div class="column-header" :style="{ borderTop: `3px solid ${col.color}` }">
          <el-icon><component :is="col.icon" /></el-icon>
          <span class="column-title">{{ col.title }}</span>
          <el-tag size="small" round>{{ col.tasks.length }}</el-tag>
        </div>

        <div class="column-body">
          <div
            v-for="task in col.tasks"
            :key="task.id"
            class="kanban-card"
            draggable="true"
            @dragstart="onDragStart($event, task)"
            @click="openDetail(task.id)"
          >
            <div class="card-title">{{ task.title }}</div>
            <div class="card-priority">
              <el-tag
                :color="priorityColor[task.priority]"
                effect="dark"
                size="small"
                round
              >
                {{ ['低', '中', '高', '紧急'][task.priority] }}
              </el-tag>
            </div>
            <div class="card-meta">
              <span v-if="task.assigneeName">
                <el-icon size="14"><component :is="'User'" /></el-icon>
                {{ task.assigneeName }}
              </span>
              <span v-if="task.dueDate" class="due-date">
                {{ task.dueDate }}
              </span>
            </div>
            <div class="card-progress">
              <el-progress
                :percentage="task.progress"
                :stroke-width="4"
                :color="getProgressColor(task.progress)"
                :show-text="false"
              />
              <span class="progress-text">{{ task.progress }}%</span>
            </div>
          </div>

          <div class="empty-hint" v-if="col.tasks.length === 0">
            暂无任务
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.kanban-view {
  padding: 4px;
  height: calc(100vh - 120px);
  display: flex;
  flex-direction: column;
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
.kanban-board {
  flex: 1;
  display: flex;
  gap: 16px;
  overflow-x: auto;
}
.kanban-column {
  flex: 1;
  min-width: 300px;
  background: #f5f7fa;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
}
.column-header {
  padding: 14px 16px 10px;
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
  background: #fff;
  border-radius: 8px 8px 0 0;
}
.column-title {
  flex: 1;
}
.column-body {
  flex: 1;
  padding: 8px 12px;
  overflow-y: auto;
}
.kanban-card {
  background: #fff;
  border-radius: 6px;
  padding: 12px;
  margin-bottom: 8px;
  cursor: pointer;
  border: 1px solid #ebeef5;
  transition: box-shadow 0.2s;
}
.kanban-card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}
.kanban-card:active {
  cursor: grabbing;
}
.card-title {
  font-weight: 500;
  margin-bottom: 8px;
  font-size: 14px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.card-priority {
  margin-bottom: 6px;
}
.card-meta {
  display: flex;
  justify-content: space-between;
  font-size: 12px;
  color: #909399;
  margin-bottom: 8px;
}
.due-date {
  white-space: nowrap;
}
.card-progress {
  display: flex;
  align-items: center;
  gap: 8px;
}
.card-progress .el-progress {
  flex: 1;
}
.progress-text {
  font-size: 12px;
  color: #909399;
  width: 30px;
  text-align: right;
}
.empty-hint {
  text-align: center;
  padding: 40px 0;
  color: #c0c4cc;
  font-size: 14px;
}
</style>
