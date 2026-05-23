<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search, Refresh, View, Delete, Edit, Bell } from '@element-plus/icons-vue'
import {
  getNoticeList,
  deleteNotice,
  markAsRead,
  type NoticeItem,
  type NoticeQuery,
  type PageResult
} from '@/api/notice'

const router = useRouter()
const loading = ref(false)
const list = ref<NoticeItem[]>([])
const total = ref(0)
const query = reactive<NoticeQuery>({ page: 1, pageSize: 15 })

const typeMap: Record<number, string> = { 0: '通知', 1: '公告', 2: '政策' }
const levelMap: Record<number, { label: string; type: string }> = {
  0: { label: '普通', type: 'info' },
  1: { label: '重要', type: 'warning' },
  2: { label: '紧急', type: 'danger' }
}
const scopeMap: Record<number, string> = { 0: '全公司', 1: '指定部门', 2: '指定人员' }

async function fetchData() {
  loading.value = true
  try {
    const res: PageResult<NoticeItem> = await getNoticeList(query)
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function handleCreate() {
  router.push('/notice/publish')
}

function handleView(row: NoticeItem) {
  markAsRead(row.id).catch(() => {})
  router.push(`/notice/detail/${row.id}`)
}

function handleEdit(row: NoticeItem) {
  router.push(`/notice/publish/${row.id}`)
}

async function handleDelete(row: NoticeItem) {
  try {
    await ElMessageBox.confirm('确定删除该公告吗？', '提示', { type: 'warning' })
    await deleteNotice(row.id)
    ElMessage.success('删除成功')
    fetchData()
  } catch { /* cancelled */ }
}

function handleSearch() {
  query.page = 1
  fetchData()
}

onMounted(fetchData)
</script>

<template>
  <div class="notice-list">
    <div class="page-header">
      <h3>公告通知</h3>
      <el-button type="primary" :icon="Plus" @click="handleCreate">发布公告</el-button>
    </div>

    <el-card shadow="never" class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="标题/摘要" clearable @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item label="类型">
          <el-select v-model="query.type" placeholder="全部" clearable>
            <el-option :value="0" label="通知" />
            <el-option :value="1" label="公告" />
            <el-option :value="2" label="政策" />
          </el-select>
        </el-form-item>
        <el-form-item label="级别">
          <el-select v-model="query.level" placeholder="全部" clearable>
            <el-option :value="0" label="普通" />
            <el-option :value="1" label="重要" />
            <el-option :value="2" label="紧急" />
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
        <el-table-column label="标题" min-width="240">
          <template #default="{ row }">
            <div class="title-cell">
              <el-tag v-if="row.isTop" type="danger" size="small" style="margin-right:6px">置顶</el-tag>
              <el-link type="primary" @click="handleView(row)">{{ row.title }}</el-link>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="类型" width="80">
          <template #default="{ row }">{{ typeMap[row.type] || '-' }}</template>
        </el-table-column>
        <el-table-column label="级别" width="80">
          <template #default="{ row }">
            <el-tag :type="levelMap[row.level]?.type" size="small">{{ levelMap[row.level]?.label }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="发布范围" width="100">
          <template #default="{ row }">{{ scopeMap[row.publishScope] || '-' }}</template>
        </el-table-column>
        <el-table-column prop="publisherName" label="发布人" width="110" />
        <el-table-column label="已读" width="80">
          <template #default="{ row }">
            <span>{{ row.readCount }} / {{ row.readerCount || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="发布时间" width="170">
          <template #default="{ row }">
            {{ row.publishedAt ? new Date(row.publishedAt).toLocaleString() : '-' }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" :icon="View" @click="handleView(row)">查看</el-button>
            <el-button link type="success" :icon="Edit" @click="handleEdit(row)">编辑</el-button>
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
.notice-list { padding: 4px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-header h3 { margin: 0; font-size: 18px; font-weight: 600; }
.search-card { margin-bottom: 16px; }
.title-cell { display: flex; align-items: center; }
.pagination { margin-top: 16px; display: flex; justify-content: flex-end; }
</style>
