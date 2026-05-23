<template>
  <div class="sys-page">
    <div class="page-header">
      <h2 class="page-title">角色管理</h2>
      <el-button type="primary">新增角色</el-button>
    </div>
    <el-card>
      <el-table :data="[]" stripe>
        <el-table-column prop="name" label="角色名称" width="140" />
        <el-table-column prop="code" label="角色编码" width="140" />
        <el-table-column prop="description" label="描述" min-width="200" />
        <el-table-column label="操作" width="200" />
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
// Role management - to be connected to backend API
</script>

<style lang="scss" scoped>
.sys-page {
  .page-header {
    display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
}
</style>
