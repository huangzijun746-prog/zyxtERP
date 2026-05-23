<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  Upload, Search, Refresh, View, Download, Delete,
  FolderAdd, UploadFilled, Plus, ArrowLeft,
  Document, MoreFilled, Folder
} from '@element-plus/icons-vue'
import {
  getFileList, uploadFile, uploadChunk, deleteFile, getFileVersions,
  getFolders, createFolder, updateFolder, deleteFolder,
  getDownloadUrl, getPreviewUrl,
  type FileItem, type FolderItem, type FileQuery, type FileVersionItem,
  type PageResult
} from '@/api/file'

const loading = ref(false)
const list = ref<FileItem[]>([])
const total = ref(0)
const query = reactive<FileQuery>({ page: 1, pageSize: 20 })
const folders = ref<FolderItem[]>([])
const currentFolderId = ref<number | undefined>(undefined)
const folderStack = ref<{ id: number; name: string }[]>([])
const uploadDialog = ref(false)
const uploadFiles = ref<File[]>([])
const uploading = ref(false)
const previewDialog = ref(false)
const previewUrl = ref('')
const previewType = ref('')
const versionDialog = ref(false)
const versions = ref<FileVersionItem[]>([])
const currentFile = ref<FileItem | null>(null)
const newFolderDialog = ref(false)
const newFolderName = ref('')
const renameDialog = ref(false)
const renameId = ref(0)
const renameName = ref('')

const currentPath = computed(() => {
  if (folderStack.value.length === 0) return '根目录'
  return folderStack.value.map(f => f.name).join(' / ')
})

async function loadFolders() {
  try {
    folders.value = await getFolders({ parentId: currentFolderId.value })
  } catch { /* ignore */ }
}

async function fetchData() {
  loading.value = true
  try {
    query.folderId = currentFolderId.value
    const res: PageResult<FileItem> = await getFileList(query)
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function enterFolder(folder: FolderItem) {
  folderStack.value.push({ id: folder.id, name: folder.name })
  currentFolderId.value = folder.id
  loadFolders()
  fetchData()
}

function goBack() {
  folderStack.value.pop()
  currentFolderId.value = folderStack.value.length > 0 ? folderStack.value[folderStack.value.length - 1].id : undefined
  loadFolders()
  fetchData()
}

function handleSearch() {
  query.page = 1
  fetchData()
}

function handleUploadSelect() {
  uploadDialog.value = true
}

function onFileChange(file: any) {
  uploadFiles.value = [file.raw || file]
}

async function startUpload() {
  if (uploadFiles.value.length === 0) { ElMessage.warning('请选择文件'); return }
  uploading.value = true
  try {
    for (const file of uploadFiles.value) {
      if (file.size > 10 * 1024 * 1024) {
        await chunkedUpload(file)
      } else {
        await uploadFile(file, currentFolderId.value)
      }
    }
    ElMessage.success('上传成功')
    uploadDialog.value = false
    uploadFiles.value = []
    fetchData()
  } catch {
    ElMessage.error('上传失败')
  } finally {
    uploading.value = false
  }
}

async function chunkedUpload(file: File) {
  const chunkSize = 5 * 1024 * 1024 // 5MB
  const totalChunks = Math.ceil(file.size / chunkSize)
  const uploadId = `${Date.now()}_${Math.random().toString(36).slice(2)}`

  for (let i = 0; i < totalChunks; i++) {
    const start = i * chunkSize
    const end = Math.min(start + chunkSize, file.size)
    const chunk = file.slice(start, end)
    await uploadChunk(chunk, file.name, uploadId, i, totalChunks, currentFolderId.value)
  }
}

function handlePreview(row: FileItem) {
  const ext = (row.extension || '').toLowerCase()
  const imageExts = ['.jpg', '.jpeg', '.png', '.gif', '.bmp', '.webp', '.svg']
  if (imageExts.includes(ext)) {
    previewUrl.value = getPreviewUrl(row.id)
    previewType.value = 'image'
    previewDialog.value = true
  } else if (ext === '.pdf') {
    previewUrl.value = getPreviewUrl(row.id)
    previewType.value = 'pdf'
    previewDialog.value = true
  } else {
    ElMessage.info('该文件类型暂不支持预览，请下载查看')
  }
}

function handleDownload(row: FileItem) {
  window.open(getDownloadUrl(row.id), '_blank')
}

async function handleDelete(row: FileItem) {
  try {
    await ElMessageBox.confirm(`确定删除文件 "${row.fileName}" 吗？`, '提示', { type: 'warning' })
    await deleteFile(row.id)
    ElMessage.success('删除成功')
    fetchData()
  } catch { /* cancelled */ }
}

async function handleVersions(row: FileItem) {
  currentFile.value = row
  try {
    versions.value = await getFileVersions(row.id)
    versionDialog.value = true
  } catch {
    ElMessage.error('获取版本列表失败')
  }
}

function handleCreateFolder() {
  newFolderName.value = ''
  newFolderDialog.value = true
}

async function doCreateFolder() {
  if (!newFolderName.value.trim()) { ElMessage.warning('请输入文件夹名称'); return }
  try {
    await createFolder({
      name: newFolderName.value,
      parentId: currentFolderId.value,
      ownerType: 0,
      ownerId: 1
    })
    ElMessage.success('文件夹创建成功')
    newFolderDialog.value = false
    loadFolders()
  } catch {
    ElMessage.error('创建失败')
  }
}

function handleRename(folder: FolderItem) {
  renameId.value = folder.id
  renameName.value = folder.name
  renameDialog.value = true
}

async function doRename() {
  try {
    await updateFolder(renameId.value, { name: renameName.value })
    ElMessage.success('重命名成功')
    renameDialog.value = false
    loadFolders()
  } catch {
    ElMessage.error('重命名失败')
  }
}

async function handleDeleteFolder(folder: FolderItem) {
  try {
    await ElMessageBox.confirm(`确定删除文件夹 "${folder.name}" 吗？文件夹必须为空才能删除。`, '提示', { type: 'warning' })
    await deleteFolder(folder.id)
    ElMessage.success('删除成功')
    loadFolders()
  } catch { /* cancelled */ }
}

function formatSize(bytes: number) {
  if (bytes < 1024) return `${bytes} B`
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`
  if (bytes < 1024 * 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} MB`
  return `${(bytes / (1024 * 1024 * 1024)).toFixed(2)} GB`
}

onMounted(() => {
  loadFolders()
  fetchData()
})
</script>

<template>
  <div class="file-manage">
    <div class="page-header">
      <h3>文件共享</h3>
      <div class="header-actions">
        <el-button type="primary" :icon="Upload" @click="handleUploadSelect">上传文件</el-button>
        <el-button :icon="FolderAdd" @click="handleCreateFolder">新建文件夹</el-button>
      </div>
    </div>

    <!-- Breadcrumb -->
    <div class="breadcrumb-bar">
      <el-button v-if="folderStack.length > 0" :icon="ArrowLeft" link @click="goBack" />
      <span class="current-path">{{ currentPath }}</span>
    </div>

    <!-- Folders -->
    <div v-if="folders.length > 0" class="folder-section">
      <div v-for="folder in folders" :key="folder.id" class="folder-item" @dblclick="enterFolder(folder)">
        <div class="folder-actions">
          <el-dropdown trigger="click" @command="(cmd: string) => { if (cmd === 'rename') handleRename(folder); else if (cmd === 'delete') handleDeleteFolder(folder) }">
            <el-button link size="small">
              <el-icon><MoreFilled /></el-icon>
            </el-button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item command="rename">重命名</el-dropdown-item>
                <el-dropdown-item command="delete" divided>删除</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
        <el-icon :size="40" color="#409EFF"><Folder /></el-icon>
        <span class="folder-name">{{ folder.name }}</span>
        <span class="folder-count">{{ folder.fileCount }} 个文件</span>
      </div>
    </div>

    <!-- Search -->
    <el-card shadow="never" class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="文件名" clearable @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
          <el-button :icon="Refresh" @click="fetchData">刷新</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- File list -->
    <el-card shadow="never">
      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column label="文件名" min-width="260">
          <template #default="{ row }">
            <div class="file-cell">
              <el-icon :size="20"><Document /></el-icon>
              <el-link type="primary" @click="handlePreview(row)">{{ row.fileName }}</el-link>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="大小" width="100">
          <template #default="{ row }">{{ row.fileSizeDisplay || formatSize(row.fileSize) }}</template>
        </el-table-column>
        <el-table-column label="类型" width="90">
          <template #default="{ row }">{{ row.extension?.replace('.', '').toUpperCase() || '-' }}</template>
        </el-table-column>
        <el-table-column prop="uploaderName" label="上传者" width="110" />
        <el-table-column label="下载次数" width="90">
          <template #default="{ row }">{{ row.downloadCount }}</template>
        </el-table-column>
        <el-table-column label="版本" width="70">
          <template #default="{ row }">v{{ row.versionCount }}</template>
        </el-table-column>
        <el-table-column label="上传时间" width="170">
          <template #default="{ row }">
            {{ new Date(row.createdAt).toLocaleString() }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="220" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" :icon="View" @click="handlePreview(row)">预览</el-button>
            <el-button link type="success" :icon="Download" @click="handleDownload(row)">下载</el-button>
            <el-button link type="warning" @click="handleVersions(row)">版本</el-button>
            <el-button link type="danger" :icon="Delete" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="pagination">
        <el-pagination
          v-model:current-page="query.page"
          v-model:page-size="query.pageSize"
          :total="total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next"
          @change="fetchData"
        />
      </div>
    </el-card>

    <!-- Upload dialog -->
    <el-dialog v-model="uploadDialog" title="上传文件" width="480px" :close-on-click-modal="false">
      <el-upload
        drag
        :auto-upload="false"
        :on-change="onFileChange"
        :limit="5"
        multiple
      >
        <el-icon :size="50"><UploadFilled /></el-icon>
        <div>拖拽文件到此处，或点击上传</div>
        <template #tip>
          <div style="margin-top:8px;color:#999;font-size:12px">
            单个文件不超过100MB；超过10MB自动分片上传
          </div>
        </template>
      </el-upload>
      <template #footer>
        <el-button @click="uploadDialog = false">取消</el-button>
        <el-button type="primary" :loading="uploading" @click="startUpload">开始上传</el-button>
      </template>
    </el-dialog>

    <!-- Preview dialog -->
    <el-dialog v-model="previewDialog" title="文件预览" width="80%" :close-on-click-modal="false">
      <div v-if="previewType === 'image'" class="preview-container">
        <img :src="previewUrl" style="max-width:100%;max-height:70vh" />
      </div>
      <div v-else-if="previewType === 'pdf'" class="preview-container">
        <iframe :src="previewUrl" style="width:100%;height:70vh;border:none" />
      </div>
    </el-dialog>

    <!-- Version dialog -->
    <el-dialog v-model="versionDialog" title="版本历史" width="600px">
      <el-table :data="versions" stripe>
        <el-table-column label="版本号" width="80">
          <template #default="{ row }">v{{ row.versionNumber }}</template>
        </el-table-column>
        <el-table-column label="大小" width="100">
          <template #default="{ row }">{{ row.fileSizeDisplay || formatSize(row.fileSize) }}</template>
        </el-table-column>
        <el-table-column prop="uploaderName" label="上传者" width="100" />
        <el-table-column prop="comment" label="说明" />
        <el-table-column label="时间" width="170">
          <template #default="{ row }">{{ new Date(row.createdAt).toLocaleString() }}</template>
        </el-table-column>
      </el-table>
    </el-dialog>

    <!-- New folder dialog -->
    <el-dialog v-model="newFolderDialog" title="新建文件夹" width="400px">
      <el-input v-model="newFolderName" placeholder="请输入文件夹名称" maxlength="50" />
      <template #footer>
        <el-button @click="newFolderDialog = false">取消</el-button>
        <el-button type="primary" @click="doCreateFolder">创建</el-button>
      </template>
    </el-dialog>

    <!-- Rename dialog -->
    <el-dialog v-model="renameDialog" title="重命名文件夹" width="400px">
      <el-input v-model="renameName" placeholder="请输入新名称" maxlength="50" />
      <template #footer>
        <el-button @click="renameDialog = false">取消</el-button>
        <el-button type="primary" @click="doRename">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.file-manage { padding: 4px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-header h3 { margin: 0; font-size: 18px; font-weight: 600; }
.header-actions { display: flex; gap: 8px; }
.breadcrumb-bar { display: flex; align-items: center; gap: 8px; margin-bottom: 16px; padding: 8px 12px; background: #f5f7fa; border-radius: 4px; }
.current-path { font-size: 14px; color: #606266; }
.folder-section { display: flex; flex-wrap: wrap; gap: 12px; margin-bottom: 16px; }
.folder-item { width: 120px; padding: 16px 8px 8px; text-align: center; border: 1px solid #ebeef5; border-radius: 8px; cursor: pointer; position: relative; transition: all 0.2s; }
.folder-item:hover { border-color: #409EFF; box-shadow: 0 2px 8px rgba(64,158,255,0.15); }
.folder-actions { position: absolute; top: 4px; right: 4px; }
.folder-name { display: block; margin-top: 8px; font-size: 13px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.folder-count { display: block; margin-top: 4px; font-size: 11px; color: #999; }
.search-card { margin-bottom: 16px; }
.file-cell { display: flex; align-items: center; gap: 8px; }
.pagination { margin-top: 16px; display: flex; justify-content: flex-end; }
.preview-container { display: flex; justify-content: center; align-items: center; }
</style>
