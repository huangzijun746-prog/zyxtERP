<template>
  <div class="page-container">
    <div class="page-header" v-if="$slots.title || title">
      <div class="page-header-left">
        <h2 class="page-title">
          <slot name="title">{{ title }}</slot>
        </h2>
        <p class="page-desc" v-if="$slots.desc || desc">
          <slot name="desc">{{ desc }}</slot>
        </p>
      </div>
      <div class="page-header-right" v-if="$slots.actions">
        <slot name="actions" />
      </div>
    </div>
    <div class="page-body">
      <slot />
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{ title?: string; desc?: string }>()
</script>

<style lang="scss" scoped>
.page-container {
  max-width: 1440px;
  margin: 0 auto;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 18px;
}
.page-title {
  font-size: 20px;
  font-weight: 700;
  color: #fff;
  margin: 0;
  letter-spacing: -0.3px;
}
.page-desc {
  font-size: 13px;
  color: #666;
  margin: 4px 0 0;
}
.page-body {
  // content area
}
</style>
