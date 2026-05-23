<template>
  <div class="sys-page">
    <div class="page-header">
      <h2 class="page-title">菜单管理</h2>
      <el-button type="primary">新增菜单</el-button>
    </div>
    <el-card>
      <el-table :data="[]" row-key="id" stripe>
        <el-table-column prop="name" label="菜单名称" min-width="200" />
        <el-table-column prop="path" label="路由路径" width="180" />
        <el-table-column prop="icon" label="图标" width="100" />
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column label="操作" width="200" />
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
// Menu management - to be connected to backend API
</script>

<style lang="scss" scoped>
.sys-page {
  .page-header {
    display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
}
</style>
