<template>
  <div class="page-product-list">
    <div class="page-header">
      <h2 class="page-title">商品列表</h2>
      <el-button type="primary" @click="openCreate">
        <el-icon><Plus /></el-icon>新增商品
      </el-button>
    </div>

    <!-- Search -->
    <el-card class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="款号/名称" clearable @clear="onSearch" @keyup.enter="onSearch" style="width:180px" />
        </el-form-item>
        <el-form-item label="分类">
          <el-tree-select v-model="query.categoryId" :data="categories" :props="{ label: 'name', value: 'id', children: 'children' }" check-strictly placeholder="全部分类" clearable style="width:160px" />
        </el-form-item>
        <el-form-item label="季节">
          <el-select v-model="query.season" placeholder="全部季节" clearable style="width:120px">
            <el-option label="春" :value="0" /><el-option label="夏" :value="1" />
            <el-option label="秋" :value="2" /><el-option label="冬" :value="3" />
            <el-option label="四季通用" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item label="风格">
          <el-select v-model="query.style" placeholder="全部风格" clearable style="width:120px">
            <el-option label="休闲" :value="0" /><el-option label="正式" :value="1" />
            <el-option label="运动" :value="2" /><el-option label="复古" :value="3" />
            <el-option label="简约" :value="4" /><el-option label="街头" :value="5" />
            <el-option label="优雅" :value="6" /><el-option label="民族风" :value="7" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部状态" clearable style="width:120px">
            <el-option label="草稿" :value="0" /><el-option label="已发布" :value="1" /><el-option label="停产" :value="2" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="onSearch">搜索</el-button>
          <el-button @click="onReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- Table -->
    <el-card class="table-card">
      <el-table :data="list" v-loading="loading" stripe @row-click="goDetail" style="cursor:pointer">
        <el-table-column prop="code" label="款号" width="120" />
        <el-table-column prop="name" label="商品名称" min-width="180" />
        <el-table-column prop="categoryName" label="分类" width="100" />
        <el-table-column prop="brand" label="品牌" width="100" />
        <el-table-column prop="seasonName" label="季节" width="80" />
        <el-table-column prop="styleName" label="风格" width="80" />
        <el-table-column prop="tagPrice" label="吊牌价" width="100">
          <template #default="{ row }">¥{{ row.tagPrice?.toFixed(2) || '-' }}</template>
        </el-table-column>
        <el-table-column prop="statusName" label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : row.status === 2 ? 'info' : 'warning'" size="small">{{ row.statusName }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="SKU数" width="80">
          <template #default="{ row }">{{ row.skus?.length || 0 }}</template>
        </el-table-column>
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button text type="primary" size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-popconfirm title="确认删除此商品？" @confirm="handleDelete(row.id)">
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

    <!-- Edit Dialog -->
    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑商品' : '新增商品'" width="700px" @closed="resetForm">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="80px" inline>
        <el-form-item label="款号" prop="code" style="width:48%">
          <el-input v-model="form.code" placeholder="商品款号" />
        </el-form-item>
        <el-form-item label="名称" prop="name" style="width:48%">
          <el-input v-model="form.name" placeholder="商品名称" />
        </el-form-item>
        <el-form-item label="分类" prop="categoryId" style="width:48%">
          <el-tree-select v-model="form.categoryId" :data="categories" :props="{ label: 'name', value: 'id', children: 'children' }" check-strictly placeholder="选择分类" style="width:100%" />
        </el-form-item>
        <el-form-item label="品牌" style="width:48%">
          <el-input v-model="form.brand" placeholder="品牌名称" />
        </el-form-item>
        <el-form-item label="季节" prop="season" style="width:48%">
          <el-select v-model="form.season" style="width:100%">
            <el-option label="春" :value="0" /><el-option label="夏" :value="1" />
            <el-option label="秋" :value="2" /><el-option label="冬" :value="3" />
            <el-option label="四季通用" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item label="风格" prop="style" style="width:48%">
          <el-select v-model="form.style" style="width:100%">
            <el-option label="休闲" :value="0" /><el-option label="正式" :value="1" />
            <el-option label="运动" :value="2" /><el-option label="复古" :value="3" />
            <el-option label="简约" :value="4" /><el-option label="街头" :value="5" />
            <el-option label="优雅" :value="6" /><el-option label="民族风" :value="7" />
          </el-select>
        </el-form-item>
        <el-form-item label="面料" style="width:48%">
          <el-input v-model="form.material" placeholder="面料成分" />
        </el-form-item>
        <el-form-item label="吊牌价" style="width:48%">
          <el-input-number v-model="form.tagPrice" :min="0" :precision="2" style="width:100%" />
        </el-form-item>
        <el-form-item label="状态" style="width:48%">
          <el-select v-model="formStatus" style="width:100%">
            <el-option label="草稿" :value="0" /><el-option label="已发布" :value="1" /><el-option label="停产" :value="2" />
          </el-select>
        </el-form-item>
        <el-form-item label="描述" style="width:100%">
          <el-input v-model="form.description" type="textarea" :rows="3" placeholder="商品描述" />
        </el-form-item>
        <el-form-item label="商品图片" style="width:100%">
          <div class="image-upload-area">
            <div v-for="(img, idx) in imageList" :key="idx" class="image-thumb">
              <img :src="img" />
              <div class="image-thumb-actions">
                <el-button circle size="small" type="danger" :icon="Delete" @click="removeImage(idx)" />
              </div>
            </div>
            <el-upload
              v-if="imageList.length < 6"
              :auto-upload="true"
              :show-file-list="false"
              :http-request="handleUpload"
              accept="image/*"
              class="upload-trigger"
            >
              <el-icon :size="28"><Plus /></el-icon>
            </el-upload>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus, Delete } from '@element-plus/icons-vue'
import { getProducts, createProduct, updateProduct, deleteProduct, getCategories, uploadImage, type ProductItem, type CategoryItem } from '@/api/product'

const router = useRouter()
const loading = ref(false)
const list = ref<ProductItem[]>([])
const total = ref(0)
const categories = ref<CategoryItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingId = ref<number | null>(null)
const submitting = ref(false)
const formRef = ref<FormInstance>()

const query = ref({
  page: 1, pageSize: 15,
  keyword: '', categoryId: undefined as number | undefined,
  season: undefined as number | undefined, style: undefined as number | undefined,
  status: undefined as number | undefined,
})

interface FormData {
  code: string; name: string; categoryId: number; brand?: string
  season: number; style: number; material?: string; tagPrice?: number
  description?: string
}

const form = ref<FormData>({
  code: '', name: '', categoryId: 0, brand: '',
  season: 0, style: 0, material: '', tagPrice: undefined, description: '',
})

const formStatus = ref(0)

const imageList = ref<string[]>([])

const rules: FormRules = {
  code: [{ required: true, message: '请输入款号', trigger: 'blur' }],
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  categoryId: [{ required: true, message: '请选择分类', trigger: 'change' }],
}

async function handleUpload(opts: { file: File }) {
  try {
    const url = await uploadImage(opts.file)
    imageList.value.push(url)
  } catch (err: any) {
    ElMessage.error(err.message || '上传失败')
  }
}

function removeImage(idx: number) {
  imageList.value.splice(idx, 1)
}

async function loadData() {
  loading.value = true
  try {
    const res = await getProducts(query.value)
    list.value = res.items
    total.value = res.total
  } catch (err: any) {
    ElMessage.error(err.message || '加载失败')
  } finally { loading.value = false }
}

async function loadCategories() {
  try { categories.value = await getCategories() } catch { /* ignore */ }
}

onMounted(() => { loadCategories(); loadData() })

function onSearch() { query.value.page = 1; loadData() }
function onReset() {
  query.value = { page: 1, pageSize: 15, keyword: '', categoryId: undefined, season: undefined, style: undefined, status: undefined }
  loadData()
}

function openCreate() {
  isEdit.value = false; editingId.value = null
  form.value = { code: '', name: '', categoryId: 0, brand: '', season: 0, style: 0, material: '', tagPrice: undefined, description: '' }
  formStatus.value = 0
  imageList.value = []
  dialogVisible.value = true
}

function openEdit(row: ProductItem) {
  isEdit.value = true; editingId.value = row.id
  form.value = { code: row.code, name: row.name, categoryId: row.categoryId, brand: row.brand || '', season: row.season, style: row.style, material: row.material || '', tagPrice: row.tagPrice, description: row.description || '' }
  formStatus.value = row.status
  try { imageList.value = row.images ? JSON.parse(row.images) : [] } catch { imageList.value = [] }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return

  submitting.value = true
  const params = { ...form.value, status: formStatus.value, images: imageList.value.length > 0 ? JSON.stringify(imageList.value) : '' }
  try {
    if (isEdit.value && editingId.value) {
      await updateProduct(editingId.value, params)
      ElMessage.success('商品更新成功')
    } else {
      await createProduct(params)
      ElMessage.success('商品创建成功')
    }
    dialogVisible.value = false
    await loadData()
  } catch (err: any) {
    ElMessage.error(err.message || '操作失败')
  } finally { submitting.value = false }
}

async function handleDelete(id: number) {
  try { await deleteProduct(id); ElMessage.success('已删除'); await loadData() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}

function goDetail(row: ProductItem) {
  router.push(`/product/detail/${row.id}`)
}

function resetForm() { formRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-product-list { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.search-card { margin-bottom: 16px; background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }

.image-upload-area {
  display: flex; gap: 10px; flex-wrap: wrap; align-items: center;
}
.image-thumb {
  width: 80px; height: 80px; border-radius: 8px; overflow: hidden;
  border: 1px solid #e0e0e0; position: relative;
  img { width: 100%; height: 100%; object-fit: cover; }
  &:hover .image-thumb-actions { opacity: 1; }
}
.image-thumb-actions {
  position: absolute; top: 2px; right: 2px; opacity: 0; transition: opacity .2s;
}
.upload-trigger {
  :deep(.el-upload) {
    width: 80px; height: 80px;
    border: 2px dashed #bbb;
    border-radius: 8px;
    display: flex; align-items: center; justify-content: center;
    cursor: pointer; color: #888;
    transition: all .2s;
    &:hover { border-color: #1a1a1a; color: #1a1a1a; }
  }
}
</style>
