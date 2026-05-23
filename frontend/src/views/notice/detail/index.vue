<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { ArrowLeft } from '@element-plus/icons-vue'
import { getNotice, markAsRead, getNoticeReaders, type NoticeItem, type NoticeReader } from '@/api/notice'

const route = useRoute()
const router = useRouter()
const notice = ref<NoticeItem | null>(null)
const readers = ref<NoticeReader[]>([])
const loading = ref(true)
const readersVisible = ref(false)

const typeMap: Record<number, string> = { 0: '通知', 1: '公告', 2: '政策' }
const levelTagMap: Record<number, { label: string; type: string }> = {
  0: { label: '普通', type: 'info' },
  1: { label: '重要', type: 'warning' },
  2: { label: '紧急', type: 'danger' }
}
const scopeMap: Record<number, string> = { 0: '全公司', 1: '指定部门', 2: '指定人员' }

onMounted(async () => {
  const id = Number(route.params.id)
  try {
    notice.value = await getNotice(id)
    markAsRead(id)
  } catch {
    ElMessage.error('加载公告失败')
    router.push('/notice/list')
  } finally {
    loading.value = false
  }
})

async function loadReaders() {
  if (!notice.value) return
  try {
    readers.value = await getNoticeReaders(notice.value.id)
    readersVisible.value = true
  } catch {
    ElMessage.error('获取已读列表失败')
  }
}

function goBack() {
  router.push('/notice/list')
}
</script>

<template>
  <div class="notice-detail" v-loading="loading">
    <div class="detail-header">
      <el-button :icon="ArrowLeft" link @click="goBack">返回列表</el-button>
    </div>

    <el-card v-if="notice" shadow="never">
      <div class="notice-title-section">
        <div class="title-row">
          <el-tag v-if="notice.isTop" type="danger" size="small" style="margin-right:8px">置顶</el-tag>
          <h2>{{ notice.title }}</h2>
        </div>
        <div class="meta-row">
          <el-tag :type="levelTagMap[notice.level]?.type" size="small">
            {{ levelTagMap[notice.level]?.label }}
          </el-tag>
          <span class="meta-item">{{ typeMap[notice.type] }}</span>
          <span class="meta-item">发布范围：{{ scopeMap[notice.publishScope] }}</span>
          <span class="meta-item">发布人：{{ notice.publisherName }}</span>
          <span class="meta-item">发布时间：{{ notice.publishedAt ? new Date(notice.publishedAt).toLocaleString() : '-' }}</span>
          <span class="meta-item">
            已读 {{ notice.readCount }} / {{ notice.readerCount > 0 ? notice.readerCount : '-' }}
            <el-button link type="primary" size="small" @click="loadReaders">查看详情</el-button>
          </span>
        </div>
      </div>

      <el-divider />

      <div v-if="notice.summary" class="summary-box">
        <strong>摘要：</strong>{{ notice.summary }}
      </div>

      <div class="content-box" v-html="notice.content" />

      <div v-if="notice.attachments" class="attachments-box">
        <el-divider />
        <strong>附件：</strong>
        <span v-for="(url, idx) in notice.attachments.split(',')" :key="idx">
          <el-link :href="url.trim()" target="_blank" type="primary">{{ url.trim().split('/').pop() }}</el-link>
          <span v-if="idx < notice.attachments.split(',').length - 1">, </span>
        </span>
      </div>
    </el-card>

    <!-- Readers dialog -->
    <el-dialog v-model="readersVisible" title="阅读状态" width="500px">
      <el-table :data="readers" stripe>
        <el-table-column prop="username" label="用户" />
        <el-table-column label="状态" width="120">
          <template #default="{ row }">
            <el-tag v-if="row.readAt" type="success" size="small">已读</el-tag>
            <el-tag v-else type="info" size="small">未读</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="阅读时间" width="170">
          <template #default="{ row }">
            {{ row.readAt ? new Date(row.readAt).toLocaleString() : '-' }}
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<style scoped>
.notice-detail { padding: 4px; }
.detail-header { margin-bottom: 16px; }
.notice-title-section { margin-bottom: 8px; }
.title-row { display: flex; align-items: center; margin-bottom: 12px; }
.title-row h2 { margin: 0; font-size: 20px; font-weight: 600; }
.meta-row { display: flex; flex-wrap: wrap; align-items: center; gap: 16px; font-size: 13px; color: #909399; }
.meta-item { display: flex; align-items: center; gap: 4px; }
.summary-box { padding: 12px 16px; background: #f5f7fa; border-radius: 6px; margin-bottom: 16px; font-size: 14px; color: #606266; }
.content-box { min-height: 200px; padding: 16px 0; font-size: 15px; line-height: 1.8; }
.attachments-box { font-size: 14px; }
</style>
