<template>
  <div class="data-table">
    <!-- Toolbar -->
    <div class="dt-toolbar" v-if="$slots.toolbar || title">
      <span class="dt-title" v-if="title">{{ title }}</span>
      <div class="dt-toolbar-right">
        <slot name="toolbar" />
      </div>
    </div>

    <!-- Table -->
    <el-table
      ref="tableRef"
      :data="data"
      v-loading="loading"
      :stripe="stripe"
      :border="border"
      :highlight-current-row="highlightCurrent"
      @selection-change="onSelection"
      @sort-change="onSort"
      @row-click="onRowClick"
      row-key="id"
      element-loading-background="rgba(15,15,34,0.6)"
      :empty-text="emptyText"
    >
      <el-table-column
        v-if="selection"
        type="selection"
        width="44"
        :reserve-selection="true"
      />
      <slot />
    </el-table>

    <!-- Pagination -->
    <div class="dt-footer" v-if="pagination">
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        :total="total"
        layout="total, sizes, prev, pager, next, jumper"
        background
        small
        @size-change="onPageChange"
        @current-change="onPageChange"
      />
    </div>
  </div>
</template>

<script setup lang="ts" generic="T extends Record<string, any>">
import { ref, watch } from 'vue'

const props = withDefaults(defineProps<{
  data: T[]
  loading?: boolean
  total?: number
  pagination?: boolean
  selection?: boolean
  stripe?: boolean
  border?: boolean
  highlightCurrent?: boolean
  emptyText?: string
  title?: string
}>(), {
  emptyText: '暂无数据',
  total: 0,
  pagination: true,
})

const emit = defineEmits<{
  'page-change': [params: { page: number; pageSize: number }]
  'sort-change': [params: { prop: string; order: string }]
  'row-click': [row: T]
  'selection-change': [rows: T[]]
}>()

const currentPage = ref(1)
const pageSize = ref(10)
const tableRef = ref()

watch(() => props.total, () => {
  if (props.total <= (currentPage.value - 1) * pageSize.value && currentPage.value > 1) {
    currentPage.value = 1
  }
})

function onPageChange() {
  emit('page-change', { page: currentPage.value, pageSize: pageSize.value })
}

function onSort(params: { prop: string; order: string }) {
  emit('sort-change', params)
}

function onRowClick(row: T) {
  emit('row-click', row)
}

function onSelection(rows: T[]) {
  emit('selection-change', rows)
}

defineExpose({ tableRef })
</script>

<style lang="scss" scoped>
.data-table {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 14px;
  overflow: hidden;
}
.dt-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 14px 18px;
  border-bottom: 1px solid #f0f0f0;
}
.dt-title {
  font-size: 14px;
  font-weight: 600;
  color: #1a1a1a;
}
.dt-footer {
  display: flex;
  justify-content: flex-end;
  padding: 12px 18px;
  border-top: 1px solid #f0f0f0;
}
</style>
