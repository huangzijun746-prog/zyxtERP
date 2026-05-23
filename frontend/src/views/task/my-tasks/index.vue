<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getMyTasks, type TaskItem } from '@/api/task'
import { Clock, Loading, CircleCheck, Checked, Refresh } from '@element-plus/icons-vue'

const router = useRouter()
const loading = ref(false)
const tasks = ref<TaskItem[]>([])

const priorityColor: Record<number, string> = {
  0: '#909399',
  1: '#409eff',
  2: '#e6a23c',
  3: '#f56c6c'
}

const statusIcon: Record<number, any> = {
  0: Clock,
  1: Loading,
  2: CircleCheck,
  3: Checked
}

const statusText: Record<number, string> = {
  0: '待办',
  1: '进行中',
  2: '已完成',
  3: '已关闭'
}

async function fetchData() {
  loading.value = true
  try {
    tasks.value = await getMyTasks()
  } finally {
    loading.value = false
  }
}

function openDetail(id: number) {
  router.push(`/task/detail/${id}`)
}

function getProgressColor(p: number) {
  if (p >= 100) return '#67c23a'
  if (p >= 50) return '#409eff'
  return '#e6a23c'
}

onMounted(fetchData)
</script>

<template>
  <div class="my-tasks">
    <div class="page-header">
      <h3>我的任务</h3>
      <el-button :icon="Refresh" @click="fetchData">刷新</el-button>
    </div>

    <div v-loading="loading">
      <el-empty v-if="!loading && tasks.length === 0" description="暂无任务" />

      <div class="task-grid" v-else>
        <div
          v-for="task in tasks"
          :key="task.id"
          class="task-card"
          @click="openDetail(task.id)"
        >
          <div class="task-header">
            <h4>{{ task.title }}</h4>
            <el-tag
              :color="priorityColor[task.priority]"
              effect="dark"
              size="small"
              round
            >
              {{ ['低', '中', '高', '紧急'][task.priority] }}
            </el-tag>
          </div>

          <p class="task-desc" v-if="task.description">
            {{ task.description.slice(0, 100) }}{{ task.description.length > 100 ? '...' : '' }}
          </p>

          <div class="task-footer">
            <div class="task-status">
              <el-icon :size="16">
                <component :is="statusIcon[task.status]" />
              </el-icon>
              <span>{{ statusText[task.status] }}</span>
            </div>
            <div class="task-progress">
              <el-progress
                :percentage="task.progress"
                :stroke-width="4"
                :color="getProgressColor(task.progress)"
                :show-text="false"
                style="flex: 1"
              />
              <span class="progress-text">{{ task.progress }}%</span>
            </div>
          </div>

          <div class="task-meta">
            <span v-if="task.dueDate" class="due-date">
              <el-icon size="14"><component :is="'Calendar'" /></el-icon>
              {{ task.dueDate }}
            </span>
            <span class="comment-count">
              <el-icon size="14"><component :is="'ChatDotRound'" /></el-icon>
              {{ task.commentCount }}
            </span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.my-tasks {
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
.task-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
  gap: 16px;
}
.task-card {
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 16px;
  cursor: pointer;
  transition: box-shadow 0.2s, transform 0.2s;
}
.task-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  transform: translateY(-2px);
}
.task-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 8px;
}
.task-header h4 {
  margin: 0;
  font-size: 15px;
  font-weight: 600;
  flex: 1;
  margin-right: 12px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.task-desc {
  color: #909399;
  font-size: 13px;
  margin-bottom: 12px;
  line-height: 1.5;
  min-height: 20px;
}
.task-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
  gap: 12px;
}
.task-status {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 13px;
  color: #606266;
  white-space: nowrap;
}
.task-progress {
  display: flex;
  align-items: center;
  gap: 6px;
  flex: 1;
}
.progress-text {
  font-size: 12px;
  color: #909399;
}
.task-meta {
  display: flex;
  justify-content: space-between;
  font-size: 12px;
  color: #c0c4cc;
}
.due-date, .comment-count {
  display: flex;
  align-items: center;
  gap: 2px;
}
</style>
