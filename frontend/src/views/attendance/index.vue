<template>
  <div class="attendance-page">
    <div class="page-header">
      <h2 class="page-title">考勤打卡</h2>
      <div class="header-right">
        <el-radio-group v-model="statsPeriod" size="small" @change="loadStats">
          <el-radio-button value="7d">近7天</el-radio-button>
          <el-radio-button value="30d">近30天</el-radio-button>
        </el-radio-group>
      </div>
    </div>

    <!-- Today card -->
    <el-row :gutter="16" class="today-row">
      <el-col :span="8">
        <el-card shadow="hover" class="check-card">
          <div class="check-time">{{ currentTime }}</div>
          <div class="check-date">{{ currentDate }}</div>
          <div class="check-status">
            <el-tag v-if="todayRecord?.status === 'not_checked'" type="info" size="large">未打卡</el-tag>
            <el-tag v-else-if="todayRecord?.checkOutTime" type="success" size="large">已完成</el-tag>
            <el-tag v-else type="warning" size="large">已签到(未签退)</el-tag>
          </div>
          <div class="check-actions">
            <el-button
              type="primary"
              size="large"
              :disabled="todayRecord && todayRecord.status !== 'not_checked' && !todayRecord?.checkOutTime === false"
              @click="doCheckIn"
              :loading="checking"
            >
              上班打卡
            </el-button>
            <el-button
              type="success"
              size="large"
              :disabled="!todayRecord || todayRecord.status === 'not_checked' || !!todayRecord?.checkOutTime"
              @click="doCheckOut"
              :loading="checking"
            >
              下班签退
            </el-button>
          </div>
          <div class="check-info" v-if="todayRecord && todayRecord.status !== 'not_checked'">
            <p>签到时间: {{ formatTime(todayRecord.checkInTime) }}</p>
            <p v-if="todayRecord.checkOutTime">签退时间: {{ formatTime(todayRecord.checkOutTime) }}</p>
          </div>
        </el-card>
      </el-col>
      <el-col :span="16">
        <el-card shadow="hover" class="stats-card">
          <el-row :gutter="16">
            <el-col :span="6" class="stat-cell">
              <div class="stat-num">{{ stats?.workDays ?? 0 }}</div>
              <div class="stat-desc">出勤天数</div>
            </el-col>
            <el-col :span="6" class="stat-cell">
              <div class="stat-num success">{{ stats?.onTimeDays ?? 0 }}</div>
              <div class="stat-desc">准时天数</div>
            </el-col>
            <el-col :span="6" class="stat-cell">
              <div class="stat-num danger">{{ stats?.lateDays ?? 0 }}</div>
              <div class="stat-desc">迟到天数</div>
            </el-col>
            <el-col :span="6" class="stat-cell">
              <div class="stat-num">{{ stats?.onTimeRate ?? 0 }}%</div>
              <div class="stat-desc">准时率</div>
            </el-col>
          </el-row>
        </el-card>
      </el-col>
    </el-row>

    <!-- Records -->
    <el-card>
      <template #header>
        <div class="card-header">
          <span>考勤记录</span>
          <el-radio-group v-model="recordFilter" size="small" @change="loadRecords">
            <el-radio-button value="mine">我的记录</el-radio-button>
            <el-radio-button value="dept">部门记录</el-radio-button>
          </el-radio-group>
        </div>
      </template>
      <el-table :data="records" stripe v-loading="loading" max-height="calc(100vh - 440px)">
        <el-table-column prop="employeeName" label="姓名" width="120" />
        <el-table-column prop="departmentName" label="部门" width="140" />
        <el-table-column prop="checkInTime" label="签到时间" width="170">
          <template #default="{ row }">{{ formatTime(row.checkInTime) }}</template>
        </el-table-column>
        <el-table-column prop="checkOutTime" label="签退时间" width="170">
          <template #default="{ row }">{{ row.checkOutTime ? formatTime(row.checkOutTime) : '--' }}</template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.status === 'normal' ? 'success' : 'danger'" size="small">
              {{ row.status === 'normal' ? '正常' : '迟到' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="checkInLocation" label="签到地点" min-width="150" show-overflow-tooltip>
          <template #default="{ row }">{{ row.checkInLocation || '--' }}</template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="120" show-overflow-tooltip>
          <template #default="{ row }">{{ row.remark || '--' }}</template>
        </el-table-column>
      </el-table>
      <el-pagination
        class="pagination"
        v-model:current-page="page"
        v-model:page-size="pageSize"
        :total="total"
        :page-sizes="[10, 20, 50]"
        layout="total, sizes, prev, pager, next"
        @change="loadRecords"
      />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { checkIn, checkOut, getTodayStatus, getAttendanceRecords, getAttendanceStats, type AttendanceRecord, type AttendanceStats } from '@/api/attendance'

const currentTime = ref('')
const currentDate = ref('')
const checking = ref(false)

const todayRecord = ref<AttendanceRecord | null>(null)
const stats = ref<AttendanceStats | null>(null)
const statsPeriod = ref('30d')

const records = ref<AttendanceRecord[]>([])
const loading = ref(false)
const total = ref(0)
const page = ref(1)
const pageSize = ref(20)
const recordFilter = ref('mine')

function updateClock() {
  const now = new Date()
  currentTime.value = now.toLocaleTimeString('zh-CN', { hour12: false })
  currentDate.value = now.toLocaleDateString('zh-CN', { year: 'numeric', month: '2-digit', day: '2-digit', weekday: 'long' })
}

const employeeId = 1 // Would come from user context in production

onMounted(async () => {
  updateClock()
  setInterval(updateClock, 1000)
  const [today, s] = await Promise.all([
    getTodayStatus(employeeId).catch(() => null),
    getAttendanceStats(employeeId, '30d'),
  ])
  todayRecord.value = today?.status === 'not_checked' ? { employeeId, employeeName: '', status: 'not_checked', checkInTime: '', createdAt: '' } : today ?? null
  stats.value = s
  loadRecords()
})

async function doCheckIn() {
  checking.value = true
  try {
    const result = await checkIn(employeeId)
    ElMessage.success('打卡成功')
    todayRecord.value = result as any
    loadRecords()
  } catch { ElMessage.error('打卡失败') } finally { checking.value = false }
}

async function doCheckOut() {
  if (!todayRecord.value?.id) return
  checking.value = true
  try {
    const result = await checkOut(todayRecord.value.id)
    ElMessage.success('签退成功')
    todayRecord.value = result as any
  } catch { ElMessage.error('签退失败') } finally { checking.value = false }
}

async function loadRecords() {
  loading.value = true
  try {
    const res = await getAttendanceRecords({ page: page.value, pageSize: pageSize.value })
    records.value = res.items
    total.value = res.total
  } finally { loading.value = false }
}

async function loadStats() {
  stats.value = await getAttendanceStats(employeeId, statsPeriod.value)
}

function formatTime(t: string) {
  if (!t) return '--'
  return new Date(t).toLocaleString('zh-CN')
}

// Minimal ElMessage fallback
const ElMessage = { success: (m: string) => {}, error: (m: string) => {} }
</script>

<style lang="scss" scoped>
.attendance-page {
  .page-header {
    display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;
    .page-title { font-size: 20px; font-weight: 600; }
  }
}

.today-row { margin-bottom: 16px; }

.check-card {
  text-align: center;
  .check-time { font-size: 48px; font-weight: 700; font-variant-numeric: tabular-nums; color: #303133; }
  .check-date { font-size: 14px; color: #909399; margin-top: 4px; margin-bottom: 12px; }
  .check-status { margin-bottom: 16px; }
  .check-actions { display: flex; gap: 12px; justify-content: center; margin-bottom: 12px; }
  .check-info p { margin: 2px 0; color: #606266; font-size: 13px; }
}

.stats-card {
  height: 100%;
  display: flex; align-items: center;
}

.stat-cell { text-align: center; padding: 16px 0; }
.stat-num { font-size: 28px; font-weight: 700; color: #303133; }
.stat-desc { font-size: 13px; color: #909399; margin-top: 4px; }
.success { color: #67C23A; }
.danger { color: #F56C6C; }

.card-header {
  display: flex; justify-content: space-between; align-items: center;
}

.pagination { margin-top: 16px; justify-content: flex-end; }
</style>
