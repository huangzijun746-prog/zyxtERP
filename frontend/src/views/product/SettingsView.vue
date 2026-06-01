<template>
  <div class="page-settings">
    <div class="page-header"><h2 class="page-title">颜色 & 尺码管理</h2></div>

    <el-row :gutter="20">
      <!-- Colors -->
      <el-col :span="12">
        <el-card class="info-card">
          <template #header>
            <div class="card-header">
              <span class="card-title">颜色管理</span>
              <el-button type="primary" size="small" @click="openColorCreate">
                <el-icon><Plus /></el-icon>新增
              </el-button>
            </div>
          </template>
          <el-table :data="colors" v-loading="colorLoading" stripe size="small">
            <el-table-column label="预览" width="60">
              <template #default="{ row }">
                <span class="color-preview" :style="{ background: row.hexCode || '#ccc' }"></span>
              </template>
            </el-table-column>
            <el-table-column prop="name" label="颜色名称" width="120" />
            <el-table-column prop="hexCode" label="色值" width="100" />
            <el-table-column prop="sort" label="排序" width="70" />
            <el-table-column label="操作" width="120">
              <template #default="{ row }">
                <el-button text type="primary" size="small" @click="openColorEdit(row)">编辑</el-button>
                <el-popconfirm title="确认删除？" @confirm="handleDeleteColor(row.id)">
                  <template #reference><el-button text type="danger" size="small">删除</el-button></template>
                </el-popconfirm>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-col>

      <!-- Sizes -->
      <el-col :span="12">
        <el-card class="info-card">
          <template #header>
            <div class="card-header">
              <span class="card-title">尺码管理</span>
              <el-button type="primary" size="small" @click="openSizeCreate">
                <el-icon><Plus /></el-icon>新增
              </el-button>
            </div>
          </template>
          <el-table :data="sizes" v-loading="sizeLoading" stripe size="small">
            <el-table-column prop="name" label="尺码名称" width="100" />
            <el-table-column prop="sizeGroup" label="分组" width="100" />
            <el-table-column prop="sort" label="排序" width="70" />
            <el-table-column label="操作" width="120">
              <template #default="{ row }">
                <el-button text type="primary" size="small" @click="openSizeEdit(row)">编辑</el-button>
                <el-popconfirm title="确认删除？" @confirm="handleDeleteSize(row.id)">
                  <template #reference><el-button text type="danger" size="small">删除</el-button></template>
                </el-popconfirm>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-col>
    </el-row>

    <!-- Color Dialog -->
    <el-dialog v-model="colorDialogVisible" :title="colorIsEdit ? '编辑颜色' : '新增颜色'" width="400px" @closed="resetColorForm">
      <el-form ref="colorFormRef" :model="colorForm" :rules="colorRules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="colorForm.name" placeholder="如：黑色" />
        </el-form-item>
        <el-form-item label="色值">
          <el-input v-model="colorForm.hexCode" placeholder="#000000" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="colorForm.sort" :min="0" :max="9999" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="colorDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="colorSubmitting" @click="handleColorSubmit">确定</el-button>
      </template>
    </el-dialog>

    <!-- Size Dialog -->
    <el-dialog v-model="sizeDialogVisible" :title="sizeIsEdit ? '编辑尺码' : '新增尺码'" width="400px" @closed="resetSizeForm">
      <el-form ref="sizeFormRef" :model="sizeForm" :rules="sizeRules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="sizeForm.name" placeholder="如：S" />
        </el-form-item>
        <el-form-item label="分组">
          <el-input v-model="sizeForm.sizeGroup" placeholder="如：成人" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="sizeForm.sort" :min="0" :max="9999" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="sizeDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="sizeSubmitting" @click="handleSizeSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getColors, createColor, updateColor, deleteColor, getSizes, createSize, updateSize, deleteSize, type ColorItem, type SizeItem } from '@/api/product'

// Colors
const colors = ref<ColorItem[]>([])
const colorLoading = ref(false)
const colorDialogVisible = ref(false)
const colorIsEdit = ref(false)
const colorEditingId = ref<number | null>(null)
const colorSubmitting = ref(false)
const colorFormRef = ref<FormInstance>()
const colorForm = ref({ name: '', hexCode: '', sort: 0 })
const colorRules: FormRules = { name: [{ required: true, message: '请输入颜色名称', trigger: 'blur' }] }

async function loadColors() {
  colorLoading.value = true
  try { const res = await getColors({ pageSize: 100 }); colors.value = res.items }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { colorLoading.value = false }
}

function openColorCreate() { colorIsEdit.value = false; colorEditingId.value = null; colorForm.value = { name: '', hexCode: '', sort: 0 }; colorDialogVisible.value = true }
function openColorEdit(row: ColorItem) { colorIsEdit.value = true; colorEditingId.value = row.id; colorForm.value = { name: row.name, hexCode: row.hexCode || '', sort: row.sort }; colorDialogVisible.value = true }

async function handleColorSubmit() {
  const valid = await colorFormRef.value?.validate().catch(() => false)
  if (!valid) return
  colorSubmitting.value = true
  try {
    if (colorIsEdit.value && colorEditingId.value) {
      await updateColor(colorEditingId.value, colorForm.value)
      ElMessage.success('颜色更新成功')
    } else { await createColor(colorForm.value); ElMessage.success('颜色添加成功') }
    colorDialogVisible.value = false
    await loadColors()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { colorSubmitting.value = false }
}

async function handleDeleteColor(id: number) {
  try { await deleteColor(id); ElMessage.success('已删除'); await loadColors() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}
function resetColorForm() { colorFormRef.value?.resetFields() }

// Sizes
const sizes = ref<SizeItem[]>([])
const sizeLoading = ref(false)
const sizeDialogVisible = ref(false)
const sizeIsEdit = ref(false)
const sizeEditingId = ref<number | null>(null)
const sizeSubmitting = ref(false)
const sizeFormRef = ref<FormInstance>()
const sizeForm = ref({ name: '', sizeGroup: '', sort: 0 })
const sizeRules: FormRules = { name: [{ required: true, message: '请输入尺码名称', trigger: 'blur' }] }

async function loadSizes() {
  sizeLoading.value = true
  try { const res = await getSizes({ pageSize: 100 }); sizes.value = res.items }
  catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { sizeLoading.value = false }
}

function openSizeCreate() { sizeIsEdit.value = false; sizeEditingId.value = null; sizeForm.value = { name: '', sizeGroup: '', sort: 0 }; sizeDialogVisible.value = true }
function openSizeEdit(row: SizeItem) { sizeIsEdit.value = true; sizeEditingId.value = row.id; sizeForm.value = { name: row.name, sizeGroup: row.sizeGroup || '', sort: row.sort }; sizeDialogVisible.value = true }

async function handleSizeSubmit() {
  const valid = await sizeFormRef.value?.validate().catch(() => false)
  if (!valid) return
  sizeSubmitting.value = true
  try {
    if (sizeIsEdit.value && sizeEditingId.value) {
      await updateSize(sizeEditingId.value, sizeForm.value)
      ElMessage.success('尺码更新成功')
    } else { await createSize(sizeForm.value); ElMessage.success('尺码添加成功') }
    sizeDialogVisible.value = false
    await loadSizes()
  } catch (err: any) { ElMessage.error(err.message || '操作失败') }
  finally { sizeSubmitting.value = false }
}

async function handleDeleteSize(id: number) {
  try { await deleteSize(id); ElMessage.success('已删除'); await loadSizes() }
  catch (err: any) { ElMessage.error(err.message || '删除失败') }
}
function resetSizeForm() { sizeFormRef.value?.resetFields() }

onMounted(() => { loadColors(); loadSizes() })
</script>

<style lang="scss" scoped>
.page-settings { padding: 20px; }
.page-header { margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.info-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.card-header { display: flex; justify-content: space-between; align-items: center; }
.card-title { font-weight: 600; }
.color-preview { display: inline-block; width: 24px; height: 24px; border-radius: 4px; border: 1px solid #aaa; }
</style>
