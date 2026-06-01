<template>
  <div class="page-detail">
    <div class="page-header">
      <h2 class="page-title">{{ product?.name || '商品详情' }}</h2>
      <el-button @click="$router.back()">返回</el-button>
    </div>

    <div v-if="product" class="detail-body">
      <!-- Basic Info -->
      <el-card class="info-card">
        <template #header><span class="card-title">基本信息</span></template>
        <el-descriptions :column="3" border>
          <el-descriptions-item label="款号">{{ product.code }}</el-descriptions-item>
          <el-descriptions-item label="名称">{{ product.name }}</el-descriptions-item>
          <el-descriptions-item label="分类">{{ product.categoryName }}</el-descriptions-item>
          <el-descriptions-item label="品牌">{{ product.brand || '-' }}</el-descriptions-item>
          <el-descriptions-item label="季节">{{ product.seasonName }}</el-descriptions-item>
          <el-descriptions-item label="风格">{{ product.styleName }}</el-descriptions-item>
          <el-descriptions-item label="面料">{{ product.material || '-' }}</el-descriptions-item>
          <el-descriptions-item label="吊牌价">¥{{ product.tagPrice?.toFixed(2) || '-' }}</el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="product.status === 1 ? 'success' : product.status === 2 ? 'info' : 'warning'" size="small">{{ product.statusName }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="描述" :span="3">{{ product.description || '-' }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <!-- Images -->
      <el-card v-if="imageList.length > 0" class="info-card">
        <template #header><span class="card-title">商品图片</span></template>
        <div class="image-gallery">
          <el-image
            v-for="(img, idx) in imageList"
            :key="idx"
            :src="img"
            :preview-src-list="imageList"
            :initial-index="idx"
            fit="cover"
            class="gallery-image"
          />
        </div>
      </el-card>

      <!-- SKU Table -->
      <el-card class="sku-card">
        <template #header>
          <div class="sku-header">
            <span class="card-title">SKU 规格</span>
            <el-button type="primary" size="small" @click="openSKUCreate">
              <el-icon><Plus /></el-icon>新增SKU
            </el-button>
          </div>
        </template>
        <el-table :data="product.skus" stripe>
          <el-table-column prop="skuCode" label="SKU编码" width="150" />
          <el-table-column prop="barcode" label="条码" width="150" />
          <el-table-column label="颜色" width="120">
            <template #default="{ row }">
              <span class="color-dot" :style="{ background: row.colorHex || '#ccc' }"></span>
              {{ row.colorName }}
            </template>
          </el-table-column>
          <el-table-column prop="sizeName" label="尺码" width="80" />
          <el-table-column label="零售价" width="120">
            <template #default="{ row }">¥{{ row.retailPrice?.toFixed(2) }}</template>
          </el-table-column>
          <el-table-column label="成本价" width="120">
            <template #default="{ row }">{{ row.costPrice ? '¥' + row.costPrice.toFixed(2) : '-' }}</template>
          </el-table-column>
          <el-table-column label="操作" width="100" fixed="right">
            <template #default="{ row }">
              <el-popconfirm title="确认删除此SKU？" @confirm="handleDeleteSKU(row.id)">
                <template #reference>
                  <el-button text type="danger" size="small">删除</el-button>
                </template>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </div>

    <!-- SKU Dialog -->
    <el-dialog v-model="skuDialogVisible" title="新增SKU" width="450px" @closed="resetSKUForm">
      <el-form ref="skuFormRef" :model="skuForm" :rules="skuRules" label-width="80px">
        <el-form-item label="颜色" prop="colorId">
          <el-select v-model="skuForm.colorId" style="width:100%">
            <el-option v-for="c in colors" :key="c.id" :label="c.name" :value="c.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="尺码" prop="sizeId">
          <el-select v-model="skuForm.sizeId" style="width:100%">
            <el-option v-for="s in sizes" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="条码">
          <el-input v-model="skuForm.barcode" placeholder="商品条码" />
        </el-form-item>
        <el-form-item label="SKU编码">
          <el-input v-model="skuForm.skuCode" placeholder="SKU编码" />
        </el-form-item>
        <el-form-item label="零售价" prop="retailPrice">
          <el-input-number v-model="skuForm.retailPrice" :min="0" :precision="2" style="width:100%" />
        </el-form-item>
        <el-form-item label="成本价">
          <el-input-number v-model="skuForm.costPrice" :min="0" :precision="2" style="width:100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="skuDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="skuSubmitting" @click="handleCreateSKU">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, type FormRules, type FormInstance } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getProduct, getSKUs, createSKU, deleteSKU, getColors, getSizes, type ProductItem, type ColorItem, type SizeItem } from '@/api/product'

const route = useRoute()
const product = ref<ProductItem | null>(null)

const imageList = computed(() => {
  if (!product.value?.images) return []
  try { return JSON.parse(product.value.images) as string[] } catch { return [] }
})
const colors = ref<ColorItem[]>([])
const sizes = ref<SizeItem[]>([])
const skuDialogVisible = ref(false)
const skuSubmitting = ref(false)
const skuFormRef = ref<FormInstance>()

const skuForm = ref({
  productId: 0, colorId: 0, sizeId: 0,
  barcode: '', skuCode: '',
  retailPrice: 0, costPrice: undefined as number | undefined,
})

const skuRules: FormRules = {
  colorId: [{ required: true, message: '请选择颜色', trigger: 'change' }],
  sizeId: [{ required: true, message: '请选择尺码', trigger: 'change' }],
  retailPrice: [{ required: true, message: '请输入零售价', trigger: 'blur' }],
}

async function loadProduct() {
  try {
    const id = Number(route.params.id)
    product.value = await getProduct(id)
  } catch (err: any) {
    ElMessage.error(err.message || '加载失败')
  }
}

async function loadOptions() {
  try {
    const [c, s] = await Promise.all([getColors({ pageSize: 100 }), getSizes({ pageSize: 100 })])
    colors.value = c.items
    sizes.value = s.items
  } catch { /* ignore */ }
}

onMounted(() => { loadProduct(); loadOptions() })

function openSKUCreate() {
  skuForm.value = { productId: product.value!.id, colorId: 0, sizeId: 0, barcode: '', skuCode: '', retailPrice: 0, costPrice: undefined }
  skuDialogVisible.value = true
}

async function handleCreateSKU() {
  const valid = await skuFormRef.value?.validate().catch(() => false)
  if (!valid) return

  skuSubmitting.value = true
  try {
    await createSKU(skuForm.value)
    ElMessage.success('SKU创建成功')
    skuDialogVisible.value = false
    await loadProduct()
  } catch (err: any) {
    ElMessage.error(err.message || '创建失败')
  } finally { skuSubmitting.value = false }
}

async function handleDeleteSKU(skuId: number) {
  try {
    await deleteSKU(skuId)
    ElMessage.success('SKU已删除')
    await loadProduct()
  } catch (err: any) {
    ElMessage.error(err.message || '删除失败')
  }
}

function resetSKUForm() { skuFormRef.value?.resetFields() }
</script>

<style lang="scss" scoped>
.page-detail { padding: 20px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.detail-body { display: flex; flex-direction: column; gap: 16px; }
.info-card, .sku-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.card-title { font-weight: 600; }
.sku-header { display: flex; justify-content: space-between; align-items: center; }
.color-dot { display: inline-block; width: 14px; height: 14px; border-radius: 50%; margin-right: 6px; vertical-align: middle; border: 1px solid #aaa; }
.image-gallery { display: flex; gap: 10px; flex-wrap: wrap; }
.gallery-image { width: 120px; height: 120px; border-radius: 8px; border: 1px solid #e0e0e0; }
</style>
