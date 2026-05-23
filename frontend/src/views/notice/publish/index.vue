<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus, Close } from '@element-plus/icons-vue'
import {
  createNotice,
  updateNotice,
  getNotice,
  type CreateNoticeParams
} from '@/api/notice'
import { getDepartmentTree, type DepartmentItem } from '@/api/department'
import { getEmployeeList, type EmployeeItem } from '@/api/employee'

const route = useRoute()
const router = useRouter()
const isEdit = ref(false)
const editId = ref(0)
const submitting = ref(false)

const form = reactive<CreateNoticeParams>({
  title: '',
  content: '',
  summary: '',
  type: 1,
  level: 0,
  publishScope: 0,
  isTop: false,
  topExpireAt: '',
  attachments: '',
  scopes: []
})

const deptTree = ref<DepartmentItem[]>([])
const employeeList = ref<EmployeeItem[]>([])
const selectedDepts = ref<number[]>([])
const selectedUsers = ref<number[]>([])

async function loadDepts() {
  try {
    deptTree.value = await getDepartmentTree()
  } catch { /* ignore */ }
}

async function loadEmployees() {
  try {
    const res = await getEmployeeList({ page: 1, pageSize: 200 })
    employeeList.value = res.items
  } catch { /* ignore */ }
}

onMounted(async () => {
  loadDepts()
  loadEmployees()

  const id = route.params.id
  if (id && id !== 'create') {
    isEdit.value = true
    editId.value = Number(id)
    try {
      const notice = await getNotice(editId.value)
      form.title = notice.title
      form.content = notice.content
      form.summary = notice.summary || ''
      form.type = notice.type
      form.level = notice.level
      form.publishScope = notice.publishScope
      form.isTop = notice.isTop
      if (notice.topExpireAt) form.topExpireAt = notice.topExpireAt.slice(0, 16)
      form.attachments = notice.attachments || ''
    } catch {
      ElMessage.error('加载公告失败')
      router.push('/notice/list')
    }
  }
})

function onScopeChange() {
  form.scopes = []
  selectedDepts.value = []
  selectedUsers.value = []
}

function updateScopes() {
  form.scopes = [
    ...selectedDepts.value.map(id => ({ targetType: 0, targetId: id })),
    ...selectedUsers.value.map(id => ({ targetType: 1, targetId: id }))
  ]
}

async function handleSubmit() {
  if (!form.title.trim()) { ElMessage.warning('请输入公告标题'); return }
  if (!form.content.trim()) { ElMessage.warning('请输入公告内容'); return }

  updateScopes()

  submitting.value = true
  try {
    if (isEdit.value) {
      await updateNotice(editId.value, form)
      ElMessage.success('公告更新成功')
    } else {
      await createNotice(form)
      ElMessage.success('公告发布成功')
    }
    router.push('/notice/list')
  } catch {
    ElMessage.error(isEdit.value ? '更新失败' : '发布失败')
  } finally {
    submitting.value = false
  }
}

function handleCancel() {
  router.push('/notice/list')
}
</script>

<template>
  <div class="notice-publish">
    <div class="page-header">
      <h3>{{ isEdit ? '编辑公告' : '发布公告' }}</h3>
    </div>

    <el-card shadow="never">
      <el-form :model="form" label-width="90px" class="publish-form">
        <el-form-item label="公告标题" required>
          <el-input v-model="form.title" placeholder="请输入标题" maxlength="200" show-word-limit />
        </el-form-item>

        <el-form-item label="公告类型">
          <el-radio-group v-model="form.type">
            <el-radio-button :value="1">公告</el-radio-button>
            <el-radio-button :value="0">通知</el-radio-button>
            <el-radio-button :value="2">政策</el-radio-button>
          </el-radio-group>
        </el-form-item>

        <el-form-item label="重要级别">
          <el-radio-group v-model="form.level">
            <el-radio-button :value="0">普通</el-radio-button>
            <el-radio-button :value="1">重要</el-radio-button>
            <el-radio-button :value="2">紧急</el-radio-button>
          </el-radio-group>
        </el-form-item>

        <el-form-item label="摘要">
          <el-input v-model="form.summary" type="textarea" :rows="2" placeholder="可选，简要描述公告内容" maxlength="500" show-word-limit />
        </el-form-item>

        <el-form-item label="公告内容" required>
          <el-input v-model="form.content" type="textarea" :rows="12" placeholder="请输入公告内容（支持HTML格式）" />
          <div class="form-tip">提示：内容支持 HTML 标签，可使用 &lt;b&gt;粗体&lt;/b&gt;、&lt;br&gt;换行 等格式</div>
        </el-form-item>

        <el-form-item label="发布范围" required>
          <el-radio-group v-model="form.publishScope" @change="onScopeChange">
            <el-radio :value="0">全公司</el-radio>
            <el-radio :value="1">指定部门</el-radio>
            <el-radio :value="2">指定人员</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-form-item v-if="form.publishScope === 1" label="选择部门">
          <el-tree-select
            v-model="selectedDepts"
            :data="deptTree"
            :props="{ label: 'name', value: 'id', children: 'children' }"
            multiple
            clearable
            check-strictly
            placeholder="请选择可见部门"
            style="width: 400px"
            @change="updateScopes"
          />
        </el-form-item>

        <el-form-item v-if="form.publishScope === 2" label="选择人员">
          <el-select
            v-model="selectedUsers"
            multiple
            filterable
            placeholder="请选择可见人员"
            style="width: 400px"
            @change="updateScopes"
          >
            <el-option
              v-for="emp in employeeList"
              :key="emp.id"
              :label="emp.name"
              :value="emp.id"
            />
          </el-select>
        </el-form-item>

        <el-form-item label="置顶">
          <el-switch v-model="form.isTop" />
          <span style="margin-left:8px;color:#999">开启后公告将置顶显示</span>
        </el-form-item>

        <el-form-item v-if="form.isTop" label="置顶到期">
          <el-date-picker v-model="form.topExpireAt" type="datetime" placeholder="选择置顶到期时间" value-format="YYYY-MM-DDTHH:mm:ss" />
        </el-form-item>

        <el-form-item label="附件链接">
          <el-input v-model="form.attachments" placeholder="附件URL（多个用逗号分隔）" />
        </el-form-item>

        <el-form-item>
          <el-button type="primary" :loading="submitting" @click="handleSubmit">
            {{ isEdit ? '更新公告' : '立即发布' }}
          </el-button>
          <el-button @click="handleCancel">取消</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<style scoped>
.notice-publish { padding: 4px; }
.page-header { margin-bottom: 16px; }
.page-header h3 { margin: 0; font-size: 18px; font-weight: 600; }
.publish-form { max-width: 800px; }
.form-tip { font-size: 12px; color: #999; margin-top: 4px; }
</style>
