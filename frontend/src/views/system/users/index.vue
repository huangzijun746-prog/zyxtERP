<template>
  <div class="sys-page">
    <div class="page-header">
      <h2 class="page-title">用户管理</h2>
      <el-button type="primary">新增用户</el-button>
    </div>
    <el-card>
      <el-table :data="[]" stripe>
        <el-table-column prop="username" label="用户名" width="140" />
        <el-table-column prop="email" label="邮箱" min-width="180" />
        <el-table-column prop="phone" label="手机号" width="140" />
        <el-table-column prop="isActive" label="状态" width="80" />
        <el-table-column label="操作" width="200" />
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
// User management - to be connected to backend API
</script>

<style lang="scss" scoped>
.sys-page {
  .page-header {
    display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
}
</style>
