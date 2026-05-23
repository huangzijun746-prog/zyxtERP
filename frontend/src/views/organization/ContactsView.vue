<template>
  <div class="contacts-page">
    <div class="page-header">
      <h2 class="page-title">通讯录</h2>
      <el-button @click="handleExport">
        <el-icon><Download /></el-icon> 导出
      </el-button>
    </div>

    <el-row :gutter="20">
      <!-- Department Tree -->
      <el-col :span="6">
        <el-card>
          <template #header>
            <el-input v-model="treeFilter" placeholder="搜索部门" size="small" clearable />
          </template>
          <el-tree
            :data="filteredDeptTree"
            :props="{ label: 'name', children: 'children' }"
            node-key="id"
            highlight-current
            :default-expanded-keys="defaultExpanded"
            :filter-node-method="filterNode"
            @node-click="handleDeptClick"
            ref="treeRef"
          >
            <template #default="{ data }">
              <span class="dept-node">
                <span class="dept-name">{{ data.name }}</span>
                <span class="dept-count">{{ data.employeeCount }}</span>
              </span>
            </template>
          </el-tree>
        </el-card>
      </el-col>

      <!-- Employee List -->
      <el-col :span="18">
        <el-card>
          <template #header>
            <div style="display: flex; justify-content: space-between; align-items: center">
              <span style="font-weight: 600">{{ currentDeptName || '全部员工' }}</span>
              <el-input
                v-model="keyword"
                placeholder="搜索姓名/工号/手机号"
                clearable
                style="width: 260px"
                @input="search"
              >
                <template #prefix><el-icon><Search /></el-icon></template>
              </el-input>
            </div>
          </template>
          <el-table :data="list" stripe v-loading="loading" highlight-current-row>
            <el-table-column prop="employeeNo" label="工号" width="130" />
            <el-table-column prop="name" label="姓名" width="100" />
            <el-table-column label="性别" width="60">
              <template #default="{ row }">{{ row.gender === 0 ? '男' : '女' }}</template>
            </el-table-column>
            <el-table-column prop="departmentName" label="所属部门" width="140" />
            <el-table-column prop="position" label="岗位" width="120">
              <template #default="{ row }">{{ row.position || '--' }}</template>
            </el-table-column>
            <el-table-column prop="phone" label="手机号" width="130" />
            <el-table-column prop="email" label="邮箱" min-width="180" />
            <el-table-column label="角色" width="150">
              <template #default="{ row }">
                <template v-if="row.roles && row.roles.length > 0">
                  <el-tag
                    v-for="r in row.roles"
                    :key="r.id"
                    size="small"
                    style="margin-right: 4px"
                  >{{ r.name }}</el-tag>
                </template>
                <span v-else style="color: #ccc; font-size: 12px">--</span>
              </template>
            </el-table-column>
            <el-table-column label="状态" width="80">
              <template #default="{ row }">
                <el-tag :type="row.status === 0 ? 'success' : 'info'" size="small">
                  {{ row.status === 0 ? '在职' : '离职' }}
                </el-tag>
              </template>
            </el-table-column>
          </el-table>
          <div style="margin-top: 16px; text-align: right">
            <el-pagination
              v-model:current-page="page"
              v-model:page-size="pageSize"
              :total="total"
              :page-sizes="[10, 15, 20]"
              layout="total, sizes, prev, pager, next"
              @change="loadData"
            />
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Download, Search } from '@element-plus/icons-vue'
import { getEmployeeList, exportEmployees, type EmployeeItem } from '@/api/employee'
import { getDepartmentTree, type DepartmentItem } from '@/api/department'

const deptTree = ref<DepartmentItem[]>([])
const list = ref<EmployeeItem[]>([])
const total = ref(0)
const loading = ref(false)
const page = ref(1)
const pageSize = ref(15)
const keyword = ref('')
const treeFilter = ref('')
const currentDeptId = ref<number | undefined>()
const currentDeptName = ref('')
const treeRef = ref()

const defaultExpanded = ref<number[]>([])

const filteredDeptTree = computed(() => {
  if (!treeFilter.value) return deptTree.value
  return filterTree(deptTree.value, treeFilter.value.toLowerCase())
})

function filterTree(nodes: DepartmentItem[], kw: string): DepartmentItem[] {
  return nodes.reduce<DepartmentItem[]>((acc, node) => {
    const match = node.name.toLowerCase().includes(kw)
    const filteredChildren = node.children ? filterTree(node.children, kw) : []
    if (match || filteredChildren.length > 0) {
      acc.push({ ...node, children: filteredChildren })
    }
    return acc
  }, [])
}

function filterNode(value: string, data: DepartmentItem) {
  return data.name.toLowerCase().includes(value.toLowerCase())
}

async function loadDeptTree() {
  const res = await getDepartmentTree()
  deptTree.value = res || []
  if (res && res.length > 0) {
    defaultExpanded.value = [res[0].id]
  }
}

async function loadData() {
  loading.value = true
  try {
    const res = await getEmployeeList({
      page: page.value,
      pageSize: pageSize.value,
      keyword: keyword.value || undefined,
      departmentId: currentDeptId.value,
    })
    list.value = res.items
    total.value = res.total
  } finally {
    loading.value = false
  }
}

function handleDeptClick(data: DepartmentItem) {
  currentDeptId.value = data.id
  currentDeptName.value = data.name
  page.value = 1
  loadData()
}

let searchTimer: ReturnType<typeof setTimeout>
function search() {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    page.value = 1
    loadData()
  }, 300)
}

async function handleExport() {
  try {
    const blob = await exportEmployees({
      keyword: keyword.value || undefined,
      departmentId: currentDeptId.value,
    })
    const url = URL.createObjectURL(blob as any)
    const a = document.createElement('a')
    a.href = url
    a.download = '通讯录.xlsx'
    a.click()
    URL.revokeObjectURL(url)
    ElMessage.success('导出成功')
  } catch (err: any) {
    ElMessage.error(err.message || '导出失败')
  }
}

onMounted(() => {
  loadDeptTree()
  loadData()
})
</script>

<style lang="scss" scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20px;
}
.page-title {
  font-size: 22px;
  font-weight: 600;
  color: #1f2329;
}
.dept-node {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  font-size: 14px;
}
.dept-name {
  flex: 1;
}
.dept-count {
  color: #999;
  font-size: 12px;
  background: #f0f0f0;
  border-radius: 10px;
  padding: 0 8px;
  min-width: 24px;
  text-align: center;
}
</style>
