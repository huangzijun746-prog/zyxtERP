<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { ArrowLeft, Plus } from '@element-plus/icons-vue'
import {
  getTask,
  createTask,
  updateTask,
  getTaskComments,
  addTaskComment,
  type TaskItem,
  type TaskComment,
  type CreateTaskParams,
  type UpdateTaskParams
} from '@/api/task'

const route = useRoute()
const router = useRouter()
const taskId = computed(() => route.params.id as string | undefined)
const isCreate = computed(() => taskId.value === 'create')
const readonly = computed(() => route.query.readonly === '1')
const loading = ref(false)
const submitting = ref(false)
const task = ref<TaskItem | null>(null)
const comments = ref<TaskComment[]>([])
const commentText = ref('')

const form = ref<CreateTaskParams>({
  title: '',
  description: '',
  assigneeId: undefined,
  departmentId: undefined,
  priority: 1,
  startDate: '',
  dueDate: '',
  tags: ''
})

const formStatus = ref(0)
const formProgress = ref(0)
const assigneeInput = ref('')

async function loadTask(id: number) {
  loading.value = true
  try {
    task.value = await getTask(id)
    form.value = {
      title: task.value.title,
      description: task.value.description,
      assigneeId: task.value.assigneeId,
      departmentId: task.value.departmentId,
      priority: task.value.priority,
      startDate: task.value.startDate,
      dueDate: task.value.dueDate,
      tags: task.value.tags
    }
    formStatus.value = task.value.status
    formProgress.value = task.value.progress
    assigneeInput.value = task.value.assigneeId?.toString() || ''
  } finally {
    loading.value = false
  }
}

async function loadComments() {
  if (!task.value) return
  comments.value = await getTaskComments(task.value.id)
}

async function handleSubmit() {
  submitting.value = true
  try {
    if (isCreate.value) {
      const createParams = { ...form.value, assigneeId: assigneeInput.value ? parseInt(assigneeInput.value) : undefined }
      await createTask(createParams)
      ElMessage.success('任务创建成功')
      router.back()
    } else if (task.value) {
      const params: UpdateTaskParams = {
        ...form.value,
        assigneeId: assigneeInput.value ? parseInt(assigneeInput.value) : undefined,
        status: formStatus.value,
        progress: formProgress.value
      }
      await updateTask(task.value.id, params)
      ElMessage.success('任务更新成功')
    }
  } finally {
    submitting.value = false
  }
}

async function handleAddComment() {
  if (!commentText.value.trim() || !task.value) return
  await addTaskComment(task.value.id, commentText.value.trim())
  commentText.value = ''
  ElMessage.success('评论成功')
  loadComments()
}

function goBack() {
  router.back()
}

onMounted(() => {
  if (!isCreate.value && taskId.value) {
    loadTask(parseInt(taskId.value))
    loadComments()
  }
})
</script>

<template>
  <div class="task-detail" v-loading="loading">
    <div class="page-header">
      <el-button :icon="ArrowLeft" @click="goBack">返回</el-button>
      <h3>{{ isCreate ? '创建任务' : readonly ? '任务详情' : '编辑任务' }}</h3>
      <div></div>
    </div>

    <el-row :gutter="20">
      <!-- Left: Form -->
      <el-col :span="16">
        <el-card shadow="never">
          <el-form :model="form" label-width="80px" :disabled="readonly">
            <el-form-item label="标题" required>
              <el-input v-model="form.title" placeholder="请输入任务标题" />
            </el-form-item>
            <el-form-item label="描述">
              <el-input
                v-model="form.description"
                type="textarea"
                :rows="5"
                placeholder="请输入任务描述"
              />
            </el-form-item>
            <el-row :gutter="16">
              <el-col :span="12">
                <el-form-item label="优先级">
                  <el-select v-model="form.priority" style="width: 100%">
                    <el-option :value="0" label="低" />
                    <el-option :value="1" label="中" />
                    <el-option :value="2" label="高" />
                    <el-option :value="3" label="紧急" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="负责人">
                  <el-input v-model="assigneeInput" placeholder="员工ID" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="16" v-if="!isCreate">
              <el-col :span="12">
                <el-form-item label="状态">
                  <el-select v-model="formStatus" style="width: 100%">
                    <el-option :value="0" label="待办" />
                    <el-option :value="1" label="进行中" />
                    <el-option :value="2" label="已完成" />
                    <el-option :value="3" label="已关闭" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="进度">
                  <el-slider v-model="formProgress" :min="0" :max="100" show-input />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="16">
              <el-col :span="12">
                <el-form-item label="开始时间">
                  <el-date-picker
                    v-model="form.startDate"
                    type="date"
                    placeholder="开始日期"
                    value-format="YYYY-MM-DD"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="截止时间">
                  <el-date-picker
                    v-model="form.dueDate"
                    type="date"
                    placeholder="截止日期"
                    value-format="YYYY-MM-DD"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item label="标签">
              <el-input v-model="form.tags" placeholder="多个标签用逗号分隔" />
            </el-form-item>
            <el-form-item v-if="!readonly">
              <el-button type="primary" :loading="submitting" @click="handleSubmit">
                {{ isCreate ? '创建' : '保存' }}
              </el-button>
            </el-form-item>
          </el-form>
        </el-card>

        <!-- Comments -->
        <el-card shadow="never" v-if="!isCreate" style="margin-top: 16px">
          <template #header>
            <span>评论 ({{ comments.length }})</span>
          </template>

          <div class="comment-list" v-if="comments.length > 0">
            <div v-for="c in comments" :key="c.id" class="comment-item">
              <div class="comment-avatar">{{ c.username?.charAt(0) || 'U' }}</div>
              <div class="comment-body">
                <div class="comment-header">
                  <span class="comment-user">{{ c.username }}</span>
                  <span class="comment-time">{{ new Date(c.createdAt).toLocaleString() }}</span>
                </div>
                <div class="comment-content">{{ c.content }}</div>
                <div v-if="c.replies && c.replies.length > 0" class="comment-replies">
                  <div v-for="r in c.replies" :key="r.id" class="reply-item">
                    <span class="reply-user">{{ r.username }}</span>
                    ：{{ r.content }}
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div v-else class="no-comment">暂无评论</div>

          <div class="comment-input">
            <el-input
              v-model="commentText"
              type="textarea"
              :rows="3"
              placeholder="输入评论..."
            />
            <el-button
              type="primary"
              :icon="Plus"
              style="margin-top: 8px"
              @click="handleAddComment"
            >
              发表评论
            </el-button>
          </div>
        </el-card>
      </el-col>

      <!-- Right: Sidebar -->
      <el-col :span="8" v-if="!isCreate">
        <el-card shadow="never">
          <template #header>任务信息</template>
          <div class="info-item">
            <span class="info-label">编号</span>
            <span>#{{ task?.id }}</span>
          </div>
          <div class="info-item">
            <span class="info-label">创建人</span>
            <span>{{ task?.reporterName }}</span>
          </div>
          <div class="info-item">
            <span class="info-label">创建时间</span>
            <span>{{ task?.createdAt ? new Date(task.createdAt).toLocaleDateString() : '-' }}</span>
          </div>
          <div class="info-item">
            <span class="info-label">更新时间</span>
            <span>{{ task?.updatedAt ? new Date(task.updatedAt).toLocaleDateString() : '-' }}</span>
          </div>
          <div class="info-item">
            <span class="info-label">完成时间</span>
            <span>{{ task?.completedAt ? new Date(task.completedAt).toLocaleDateString() : '-' }}</span>
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<style scoped>
.task-detail {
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
.comment-list {
  margin-bottom: 16px;
}
.comment-item {
  display: flex;
  gap: 12px;
  margin-bottom: 16px;
}
.comment-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: #409eff;
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  flex-shrink: 0;
}
.comment-body {
  flex: 1;
}
.comment-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 4px;
}
.comment-user {
  font-weight: 500;
  font-size: 13px;
}
.comment-time {
  color: #909399;
  font-size: 12px;
}
.comment-content {
  font-size: 14px;
  line-height: 1.6;
}
.comment-replies {
  margin-top: 8px;
  padding: 8px 12px;
  background: #f5f7fa;
  border-radius: 4px;
  font-size: 13px;
}
.reply-item {
  margin-bottom: 4px;
}
.reply-user {
  color: #409eff;
  font-weight: 500;
}
.no-comment {
  text-align: center;
  color: #c0c4cc;
  padding: 20px 0;
  font-size: 14px;
}
.comment-input {
  border-top: 1px solid #ebeef5;
  padding-top: 12px;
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
