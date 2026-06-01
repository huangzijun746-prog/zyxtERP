<template>
  <div class="page-stock">
    <div class="page-header"><h2 class="page-title">库存总览</h2></div>

    <el-card class="search-card">
      <el-form :model="query" inline>
        <el-form-item label="仓库">
          <el-select v-model="query.warehouseId" placeholder="全部仓库" clearable style="width:160px">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="款号/名称" clearable style="width:180px" @keyup.enter="onSearch" />
        </el-form-item>
        <el-form-item>
          <el-switch v-model="query.lowStockOnly" active-text="仅看低库存" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="onSearch">搜索</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card class="table-card">
      <el-table :data="list" v-loading="loading" stripe>
        <el-table-column prop="warehouseName" label="仓库" width="100" />
        <el-table-column prop="productCode" label="款号" width="120" />
        <el-table-column prop="productName" label="商品" min-width="150" />
        <el-table-column prop="skuCode" label="SKU编码" width="130" />
        <el-table-column prop="colorName" label="颜色" width="80" />
        <el-table-column prop="sizeName" label="尺码" width="70" />
        <el-table-column prop="categoryName" label="分类" width="80" />
        <el-table-column label="库存量" width="100">
          <template #default="{ row }">
            <span :style="{ color: row.isLowStock ? '#f43f5e' : undefined, fontWeight: row.isLowStock ? 600 : undefined }">{{ row.quantity }}</span>
            <el-tag v-if="row.isLowStock" type="danger" size="small" class="low-tag">低</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="lockedQuantity" label="锁定" width="70" />
        <el-table-column prop="availableQuantity" label="可用" width="80" />
        <el-table-column prop="minStock" label="预警线" width="80" />
      </el-table>
      <div class="pagination-wrap">
        <el-pagination v-model:current-page="query.page" v-model:page-size="query.pageSize" :total="total" :page-sizes="[10,20,50]" layout="total,sizes,prev,pager,next" @change="loadData" small />
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { getStockList, getWarehouses, type InventoryItem, type WarehouseItem } from '@/api/inventory'

const loading = ref(false)
const list = ref<InventoryItem[]>([])
const total = ref(0)
const warehouses = ref<WarehouseItem[]>([])

const query = ref({
  page: 1, pageSize: 20,
  warehouseId: undefined as number | undefined,
  keyword: '',
  lowStockOnly: false,
})

async function loadData() {
  loading.value = true
  try {
    const res = await getStockList(query.value)
    list.value = res.items
    total.value = res.total
  } catch (err: any) { ElMessage.error(err.message || '加载失败') }
  finally { loading.value = false }
}

async function loadWarehouses() {
  try { const res = await getWarehouses({ pageSize: 100 }); warehouses.value = res.items }
  catch { /* ignore */ }
}

onMounted(() => { loadWarehouses(); loadData() })

function onSearch() { query.value.page = 1; loadData() }
watch(() => query.value.lowStockOnly, () => { query.value.page = 1; loadData() })
</script>

<style lang="scss" scoped>
.page-stock { padding: 20px; }
.page-header { margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1a1a1a; margin: 0; }
.search-card { margin-bottom: 16px; background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.table-card { background: rgba(13,13,28,0.7); border: 1px solid #e8e8e8; }
.pagination-wrap { display: flex; justify-content: flex-end; margin-top: 16px; }
.low-tag { margin-left: 6px; }
</style>
