<template>
  <div class="page-design">
    <div class="page-header">
      <h2 class="page-title">设计稿</h2>
      <el-button type="primary" @click="openCreate"><el-icon><Plus /></el-icon>新增设计稿</el-button>
    </div>

    <el-card class="table-card">
      <el-form :model="query" inline class="search-bar">
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="款号/名称" clearable @keyup.enter="loadData" style="width:180px" />
        </el-form-item>
        <el-form-item label="季节">
          <el-select v-model="query.season" placeholder="全部季节" clearable style="width:140px" @change="loadData">
            <el-option label="春" :value="0" /><el-option label="夏" :value="1" />
            <el-option label="秋" :value="2" /><el-option label="冬" :value="3" />
            <el-option label="四季通用" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部状态" clearable style="width:120px" @change="loadData">
            <el-option label="草稿" :value="0" /><el-option label="审核中" :value="1" />
            <el-option label="已确认" :value="2" /><el-option label="已打样" :value="3" />
            <el-option label="已投产" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="loadData">搜索</el-button>
          <el-button @click="query.keyword='';query.season=undefined;query.status=undefined;loadData()">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" v-loading="loading" stripe @row-click="goDetail" style="cursor:pointer">
        <el-table-column prop="styleNo" label="款号" width="130" />
        <el-table-column prop="name" label="名称" min-width="140" />
        <el-table-column prop="designerName" label="设计师" width="100">
          <template #default="{ row }">{{ row.designerName || '-' }}</template>
        </el-table-column>
        <el-table-column prop="seasonName" label="季节" width="90" />
        <el-table-column prop="series" label="系列" width="100">
          <template #default="{ row }">{{ row.series || '-' }}</template>
        </el-table-column>
        <el-table-column prop="statusName" label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'info' : row.status === 1 ? 'warning' : row.status === 2 ? '' : row.status === 3 ? 'success' : ''" size="small">{{ row.statusName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="samples" label="样衣数" width="80" align="center">
          <template #default="{ row }">{{ row.samples?.length || 0 }}</template>
        </el-table-column>
        <el-table-column label="创建时间" width="170">
          <template #default="{ row }">{{ row.createdAt?.replace('T',' ') }}</template>
        </el-table-column>
        <el-table-column label="操作" width="240" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click.stop="goDetail(row)">详情</el-button>
            <el-button v-if="row.status === 0" text size="small" @click.stop="handleSubmit(row.id)">提交</el-button>
            <el-button v-if="row.status === 0" text type="primary" size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除此设计稿？" @confirm="handleDelete(row.id)">
              <template #reference>
                <el-button text type="danger" size="small" @click.stop>删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="query.page" v-model:page-size="query.pageSize" :total="total" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadData" small />
      </div>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="editId ? '编辑设计稿' : '新增设计稿'" width="560px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="款号" prop="styleNo">
              <el-input v-model="form.styleNo" placeholder="如 SP25-001" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="名称" prop="name">
              <el-input v-model="form.name" placeholder="款式名称" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="设计师" prop="designerId">
              <el-select v-model="form.designerId" style="width:100%" placeholder="选择设计师" filterable>
                <el-option v-for="e in employees" :key="e.id" :label="e.name" :value="e.id" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="季节" prop="season">
              <el-select v-model="form.season" style="width:100%">
                <el-option label="春" :value="0" /><el-option label="夏" :value="1" />
                <el-option label="秋" :value="2" /><el-option label="冬" :value="3" />
                <el-option label="四季通用" :value="4" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label="系列">
          <el-input v-model="form.series" placeholder="如：都市通勤、假日系列" />
        </el-form-item>
        <el-form-item label="图片">
          <el-input v-model="form.images" placeholder="图片URL，多个用逗号分隔" />
        </el-form-item>
        <el-form-item label="设计说明">
          <el-input v-model="form.description" type="textarea" :rows="2" placeholder="可选" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" :rows="2" placeholder="可选" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmitForm">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getDesignDrafts, createDesignDraft, updateDesignDraft, deleteDesignDraft, submitForReview, type DesignDraftItem } from '@/api/design'
import { getEmployeeList } from '@/api/employee'

const router = useRouter()
const loading = ref(false)
const list = ref<DesignDraftItem[]>([])
const total = ref(0)
const dialogVisible = ref(false)
const submitting = ref(false)
const formRef = ref<FormInstance>()
const editId = ref(0)
const employees = ref<any[]>([])

const query = ref({ page: 1, pageSize: 20, keyword: '', season: undefined as number | undefined, status: undefined as number | undefined })
const form = ref({ styleNo: '', name: '', designerId: 0, season: 0, series: '', images: '', description: '', remark: '' })
const rules: FormRules = {
  styleNo: [{ required: true, message: '请输入款号', trigger: 'blur' }],
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  designerId: [{ required: true, message: '请选择设计师', trigger: 'change' }],
  season: [{ required: true, message: '请选择季节', trigger: 'change' }],
}

async function loadData() {
  loading.value = true
  try { const res = await getDesignDrafts(query.value); list.value = res.items; total.value = res.total }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

async function loadEmployees() {
  try {
    const res = await getEmployeeList({ page: 1, pageSize: 200 })
    employees.value = res.items || []
  } catch { /* ignore */ }
}

onMounted(() => { loadData(); loadEmployees() })

function goDetail(row: DesignDraftItem) { router.push(`/design/draft/${row.id}`) }

function openCreate() {
  editId.value = 0
  form.value = { styleNo: '', name: '', designerId: 0, season: 0, series: '', images: '', description: '', remark: '' }
  dialogVisible.value = true
}

function openEdit(row: DesignDraftItem) {
  editId.value = row.id
  form.value = {
    styleNo: row.styleNo, name: row.name, designerId: row.designerId,
    season: row.season, series: row.series || '', images: row.images || '',
    description: row.description || '', remark: row.remark || '',
  }
  dialogVisible.value = true
}

async function handleSubmitForm() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return
  submitting.value = true
  try {
    if (editId.value) {
      await updateDesignDraft(editId.value, form.value)
      ElMessage.success('设计稿已更新')
    } else {
      await createDesignDraft(form.value)
      ElMessage.success('设计稿已创建')
    }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { submitting.value = false }
}

async function handleSubmit(id: number) {
  try { await submitForReview(id); ElMessage.success('已提交审核'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '操作失败') }
}

async function handleDelete(id: number) {
  try { await deleteDesignDraft(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-design { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.search-bar { margin-bottom: 16px; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
</style>
