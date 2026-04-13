<template>
  <div class="health-data-page">
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <span>Health Data Entry</span>
          <el-button type="primary" @click="showAddDialog">
            <el-icon><Plus /></el-icon>
            Add Record
          </el-button>
        </div>
      </template>

      <!-- 数据统计卡片 -->
      <el-row :gutter="20" class="stats-row">
        <el-col :span="6">
          <div class="stat-box">
            <div class="stat-label">Total Records</div>
            <div class="stat-value">{{ healthStore.totalCount }}</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-box">
            <div class="stat-label">This Month</div>
            <div class="stat-value">{{ monthlyCount }}</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-box">
            <div class="stat-label">This Week</div>
            <div class="stat-value">{{ weeklyCount }}</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-box">
            <div class="stat-label">Today</div>
            <div class="stat-value">{{ todayCount }}</div>
          </div>
        </el-col>
      </el-row>

      <!-- 筛选区域 -->
      <el-form :inline="true" class="filter-form">
        <el-form-item label="Date Range">
          <el-date-picker
            v-model="dateRange"
            type="daterange"
            range-separator="to"
            start-placeholder="Start Date"
            end-placeholder="End Date"
            value-format="YYYY-MM-DD"
            @change="handleFilter"
          />
        </el-form-item>
        <el-form-item>
          <el-button @click="resetFilter">Reset</el-button>
        </el-form-item>
      </el-form>

      <!-- 数据表格 -->
      <el-table :data="healthStore.healthDataList" v-loading="healthStore.loading" stripe style="width: 100%">
        <el-table-column prop="date" label="Date" width="120" sortable />
        <el-table-column label="Blood Pressure(mmHg)" width="130">
          <template #default="{ row }">
            <span v-if="row.bloodPressure">
              {{ row.bloodPressure.systolic }}/{{ row.bloodPressure.diastolic }}
            </span>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="Blood Sugar(mmol/L)" width="120">
          <template #default="{ row }">
            {{ row.bloodSugar ?? '-' }}
          </template>
        </el-table-column>
        <el-table-column label="Heart Rate(bpm)" width="100">
          <template #default="{ row }">
            {{ row.heartRate ?? '-' }}
          </template>
        </el-table-column>
        <el-table-column label="Exercise" width="150">
          <template #default="{ row }">
            <span v-if="row.exercise">
              {{ row.exercise.type }} {{ row.exercise.duration }}min
            </span>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="Sleep" width="140">
          <template #default="{ row }">
            <span v-if="row.sleep">
              {{ row.sleep.duration }}h
              <el-tag :type="getSleepQualityType(row.sleep.quality)" size="small">
                {{ getSleepQualityText(row.sleep.quality) }}
              </el-tag>
            </span>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="Weight(kg)" width="100">
          <template #default="{ row }">
            {{ row.weight ?? '-' }}
          </template>
        </el-table-column>
        <el-table-column label="Notes" min-width="150">
          <template #default="{ row }">
            {{ row.notes || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="Actions" width="150" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link @click="handleEdit(row)">Edit</el-button>
            <el-button type="danger" link @click="handleDelete(row)">Delete</el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页（服务端分页） -->
      <div class="pagination-container">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="healthStore.totalCount"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </el-card>

    <!-- 添加/编辑对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="isEdit ? 'Edit Health Data' : 'Add Health Data'"
      width="700px"
      @close="handleDialogClose"
    >
      <el-form :model="dataForm" :rules="rules" ref="dataFormRef" label-width="120px">
        <el-form-item label="Date" prop="date">
          <el-date-picker
            v-model="dataForm.date"
            type="date"
            placeholder="Select Date"
            style="width: 100%"
            value-format="YYYY-MM-DD"
          />
        </el-form-item>

        <el-divider content-position="left">Blood Pressure</el-divider>
        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Systolic" prop="systolic">
              <el-input-number
                v-model="dataForm.systolic"
                :min="60"
                :max="200"
                placeholder="Systolic"
                style="width: 100%"
              >
                <template #append>mmHg</template>
              </el-input-number>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Diastolic" prop="diastolic">
              <el-input-number
                v-model="dataForm.diastolic"
                :min="40"
                :max="120"
                placeholder="Diastolic"
                style="width: 100%"
              >
                <template #append>mmHg</template>
              </el-input-number>
            </el-form-item>
          </el-col>
        </el-row>

        <el-divider content-position="left">Other Metrics</el-divider>
        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Blood Sugar" prop="bloodSugar">
              <el-input-number
                v-model="dataForm.bloodSugar"
                :min="2"
                :max="20"
                :precision="1"
                :step="0.1"
                placeholder="Blood Sugar"
                style="width: 100%"
              >
                <template #append>mmol/L</template>
              </el-input-number>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Heart Rate" prop="heartRate">
              <el-input-number
                v-model="dataForm.heartRate"
                :min="40"
                :max="200"
                placeholder="Heart Rate"
                style="width: 100%"
              >
                <template #append>bpm</template>
              </el-input-number>
            </el-form-item>
          </el-col>
        </el-row>

        <el-divider content-position="left">Exercise</el-divider>
        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Exercise Type" prop="exerciseType">
              <el-select v-model="dataForm.exerciseType" placeholder="Select Exercise Type" style="width: 100%">
                <el-option label="Running" value="Running" />
                <el-option label="Swimming" value="Swimming" />
                <el-option label="Cycling" value="Cycling" />
                <el-option label="Yoga" value="Yoga" />
                <el-option label="Gym" value="Gym" />
                <el-option label="Other" value="Other" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Exercise Duration" prop="exerciseDuration">
              <el-input-number
                v-model="dataForm.exerciseDuration"
                :min="0"
                :max="300"
                placeholder="Exercise Duration"
                style="width: 100%"
              >
                <template #append>min</template>
              </el-input-number>
            </el-form-item>
          </el-col>
        </el-row>

        <el-divider content-position="left">Sleep</el-divider>
        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Sleep Duration" prop="sleepDuration">
              <el-input-number
                v-model="dataForm.sleepDuration"
                :min="0"
                :max="24"
                :precision="1"
                :step="0.5"
                placeholder="Sleep Duration"
                style="width: 100%"
              >
                <template #append>h</template>
              </el-input-number>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="Sleep Quality" prop="sleepQuality">
              <el-select v-model="dataForm.sleepQuality" placeholder="Select Sleep Quality" style="width: 100%">
                <el-option label="Excellent" value="excellent" />
                <el-option label="Good" value="good" />
                <el-option label="Fair" value="fair" />
                <el-option label="Poor" value="poor" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item label="Weight" prop="weight">
          <el-input-number
            v-model="dataForm.weight"
            :min="30"
            :max="300"
            :precision="1"
            :step="0.1"
            placeholder="Weight"
            style="width: 100%"
          >
            <template #append>kg</template>
          </el-input-number>
        </el-form-item>

        <el-form-item label="Notes" prop="notes">
          <el-input
            v-model="dataForm.notes"
            type="textarea"
            :rows="3"
            placeholder="Enter notes"
          />
        </el-form-item>
      </el-form>

      <template #footer>
        <el-button @click="dialogVisible = false">Cancel</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="submitLoading">
          Confirm
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus'
import { useHealthStore } from '@/stores/health'
import type { HealthData } from '@/types/health'

const healthStore = useHealthStore()
const dataFormRef = ref<FormInstance>()
const dialogVisible = ref(false)
const isEdit = ref(false)
const currentEditId = ref('')
const submitLoading = ref(false)

// 日期筛选（服务端筛选，值为 'YYYY-MM-DD' 格式字符串）
const dateRange = ref<[string, string] | null>(null)

// 分页（服务端分页）
const currentPage = ref(1)
const pageSize = ref(10)

// 表单数据
const dataForm = reactive({
  date: '',
  systolic: undefined as number | undefined,
  diastolic: undefined as number | undefined,
  bloodSugar: undefined as number | undefined,
  heartRate: undefined as number | undefined,
  exerciseType: '',
  exerciseDuration: undefined as number | undefined,
  sleepDuration: undefined as number | undefined,
  sleepQuality: '',
  weight: undefined as number | undefined,
  notes: '',
})

const rules: FormRules = {
  date: [{ required: true, message: 'Please select date', trigger: 'change' }],
}

// 统计数据（从当前页数据中计算，作为辅助参考）
const todayCount = computed(() => {
  const today = new Date().toISOString().split('T')[0]
  return healthStore.healthDataList.filter((item) => item.date === today).length
})

const weeklyCount = computed(() => {
  const weekAgo = new Date()
  weekAgo.setDate(weekAgo.getDate() - 7)
  return healthStore.healthDataList.filter((item) => new Date(item.date) >= weekAgo).length
})

const monthlyCount = computed(() => {
  const monthAgo = new Date()
  monthAgo.setMonth(monthAgo.getMonth() - 1)
  return healthStore.healthDataList.filter((item) => new Date(item.date) >= monthAgo).length
})

// 请求参数构建
const buildQueryParams = () => ({
  page: currentPage.value,
  pageSize: pageSize.value,
  startDate: dateRange.value?.[0] || undefined,
  endDate: dateRange.value?.[1] || undefined,
})

// 加载数据
const loadData = async () => {
  await healthStore.loadHealthData(buildQueryParams())
}

// 睡眠质量映射
const getSleepQualityText = (quality: string) => {
  const map: Record<string, string> = {
    excellent: 'Excellent',
    good: 'Good',
    fair: 'Fair',
    poor: 'Poor',
  }
  return map[quality] || '-'
}

const getSleepQualityType = (quality: string) => {
  const map: Record<string, '' | 'success' | 'warning' | 'danger'> = {
    excellent: 'success',
    good: '',
    fair: 'warning',
    poor: 'danger',
  }
  return map[quality] ?? ''
}

// 显示新增对话框
const showAddDialog = () => {
  isEdit.value = false
  dataForm.date = new Date().toISOString().split('T')[0]
  dialogVisible.value = true
}

// 运动类型中英文映射（编辑时后端可能返回中文）
const exerciseTypeMap: Record<string, string> = {
  跑步: 'Running', 游泳: 'Swimming', 骑行: 'Cycling', 瑜伽: 'Yoga', 健身: 'Gym', 其他: 'Other',
}

// 编辑
const handleEdit = (row: HealthData) => {
  isEdit.value = true
  currentEditId.value = row.id
  dataForm.date = row.date
  dataForm.systolic = row.bloodPressure?.systolic
  dataForm.diastolic = row.bloodPressure?.diastolic
  dataForm.bloodSugar = row.bloodSugar
  dataForm.heartRate = row.heartRate
  dataForm.exerciseType = exerciseTypeMap[row.exercise?.type || ''] || row.exercise?.type || ''
  dataForm.exerciseDuration = row.exercise?.duration
  dataForm.sleepDuration = row.sleep?.duration
  dataForm.sleepQuality = row.sleep?.quality || ''
  dataForm.weight = row.weight
  dataForm.notes = row.notes || ''
  dialogVisible.value = true
}

// 删除
const handleDelete = (row: HealthData) => {
  ElMessageBox.confirm('Are you sure you want to delete this record?', 'Confirm', {
    confirmButtonText: 'Confirm',
    cancelButtonText: 'Cancel',
    type: 'warning',
  }).then(async () => {
    try {
      await healthStore.deleteHealthData(row.id)
      ElMessage.success('Deleted successfully')
      await loadData()
    } catch {
      ElMessage.error('Delete failed, please try again')
    }
  })
}

// 提交（新增/编辑）
const handleSubmit = async () => {
  if (!dataFormRef.value) return

  await dataFormRef.value.validate(async (valid) => {
    if (!valid) return

    submitLoading.value = true
    try {
      const payload = {
        date: dataForm.date,
        systolic: dataForm.systolic,
        diastolic: dataForm.diastolic,
        bloodSugar: dataForm.bloodSugar,
        heartRate: dataForm.heartRate,
        exerciseType: dataForm.exerciseType || undefined,
        exerciseDuration: dataForm.exerciseDuration,
        sleepDuration: dataForm.sleepDuration,
        sleepQuality: dataForm.sleepQuality || undefined,
        weight: dataForm.weight,
        notes: dataForm.notes || undefined,
      }

      if (isEdit.value) {
        await healthStore.updateHealthData(currentEditId.value, payload)
        ElMessage.success('Updated successfully')
      } else {
        await healthStore.addHealthData(payload)
        ElMessage.success('Added successfully')
        // 新增后跳回第一页
        currentPage.value = 1
      }

      dialogVisible.value = false
      await loadData()
    } catch {
      ElMessage.error(isEdit.value ? 'Update failed, please try again' : 'Add failed, please try again')
    } finally {
      submitLoading.value = false
    }
  })
}

// 关闭对话框时重置表单
const handleDialogClose = () => {
  dataFormRef.value?.resetFields()
  dataForm.date = ''
  dataForm.exerciseType = ''
  dataForm.sleepQuality = ''
  dataForm.notes = ''
  dataForm.systolic = undefined
  dataForm.diastolic = undefined
  dataForm.bloodSugar = undefined
  dataForm.heartRate = undefined
  dataForm.exerciseDuration = undefined
  dataForm.sleepDuration = undefined
  dataForm.weight = undefined
}

// 日期筛选变化
const handleFilter = () => {
  currentPage.value = 1
  loadData()
}

// 重置筛选
const resetFilter = () => {
  dateRange.value = null
  currentPage.value = 1
  loadData()
}

// 分页大小变化
const handleSizeChange = (val: number) => {
  pageSize.value = val
  currentPage.value = 1
  loadData()
}

// 当前页变化
const handleCurrentChange = (val: number) => {
  currentPage.value = val
  loadData()
}

onMounted(() => {
  loadData()
})
</script>

<style scoped>
.health-data-page {
  padding: 0;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.stats-row {
  margin-bottom: 20px;
}

.stat-box {
  padding: 20px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 8px;
  text-align: center;
  color: #fff;
}

.stat-label {
  font-size: 14px;
  opacity: 0.9;
  margin-bottom: 8px;
}

.stat-value {
  font-size: 28px;
  font-weight: bold;
}

.filter-form {
  margin-bottom: 20px;
}

:deep(.el-divider__text) {
  font-weight: bold;
  color: #409eff;
}

.pagination-container {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}
</style>
