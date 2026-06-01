<template>
  <div class="search-form">
    <el-form :model="model" inline>
      <el-form-item v-for="field in fields" :key="field.key" :label="field.label" :label-width="field.labelWidth || 'auto'">
        <el-input
          v-if="field.type === 'input'"
          v-model="model[field.key]"
          :placeholder="field.placeholder || '请输入'"
          clearable
          style="width: 180px"
        />
        <el-select
          v-else-if="field.type === 'select'"
          v-model="model[field.key]"
          :placeholder="field.placeholder || '请选择'"
          clearable
          style="width: 160px"
        >
          <el-option
            v-for="opt in field.options"
            :key="opt.value"
            :label="opt.label"
            :value="opt.value"
          />
        </el-select>
        <el-date-picker
          v-else-if="field.type === 'date'"
          v-model="model[field.key]"
          type="date"
          :placeholder="field.placeholder || '选择日期'"
          clearable
          style="width: 160px"
        />
        <el-date-picker
          v-else-if="field.type === 'daterange'"
          v-model="model[field.key]"
          type="daterange"
          range-separator="至"
          start-placeholder="开始"
          end-placeholder="结束"
          clearable
          style="width: 260px"
        />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" @click="$emit('search', model)">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <slot name="extra" />
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup lang="ts" generic="T extends Record<string, any>">
import { reactive, watch } from 'vue'

export interface SearchField {
  key: string
  label: string
  type: 'input' | 'select' | 'date' | 'daterange'
  placeholder?: string
  labelWidth?: string
  options?: { label: string; value: string | number }[]
}

const props = defineProps<{
  fields: SearchField[]
  initialValues?: Partial<T>
}>()

defineEmits<{ search: [values: Record<string, any>] }>()

const model = reactive<Record<string, any>>({})

watch(
  () => props.initialValues,
  (v) => v && Object.assign(model, v),
  { immediate: true },
)

function reset() {
  for (const f of props.fields) {
    model[f.key] = undefined
  }
}
</script>

<style lang="scss" scoped>
.search-form {
  background: #fff;
  border: 1px solid #e8e8e8;
  border-radius: 14px;
  padding: 16px 20px 4px;
  margin-bottom: 16px;
}
</style>
