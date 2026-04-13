<template>
  <div class="dashboard">
    <div class="welcome-card">
      <el-card shadow="hover">
        <h2>Welcome back, {{ userStore.userInfo?.username }}!</h2>
        <p>Today is {{ currentDate }}. Let's focus on your health together.</p>
      </el-card>
    </div>

    <!-- 统计卡片 -->
    <el-row :gutter="20" class="stats-row">
      <el-col :span="6">
        <el-card shadow="hover" class="stat-card" v-loading="pageLoading">
          <div class="stat-item">
            <div class="stat-icon" style="background-color: #409eff">
              <el-icon :size="32"><TrendCharts /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value">{{ summary.bmi ?? '--' }}</div>
              <div class="stat-label">BMI</div>
            </div>
          </div>
        </el-card>
      </el-col>

      <el-col :span="6">
        <el-card shadow="hover" class="stat-card" v-loading="pageLoading">
          <div class="stat-item">
            <div class="stat-icon" style="background-color: #67c23a">
              <el-icon :size="32"><Stopwatch /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value">{{ summary.heartRate != null ? `${summary.heartRate} bpm` : '--' }}</div>
              <div class="stat-label">Heart Rate</div>
            </div>
          </div>
        </el-card>
      </el-col>

      <el-col :span="6">
        <el-card shadow="hover" class="stat-card" v-loading="pageLoading">
          <div class="stat-item">
            <div class="stat-icon" style="background-color: #e6a23c">
              <el-icon :size="32"><Sugar /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value">{{ summary.bloodSugar != null ? `${summary.bloodSugar} mmol/L` : '--' }}</div>
              <div class="stat-label">Blood Sugar</div>
            </div>
          </div>
        </el-card>
      </el-col>

      <el-col :span="6">
        <el-card shadow="hover" class="stat-card" v-loading="pageLoading">
          <div class="stat-item">
            <div class="stat-icon" style="background-color: #f56c6c">
              <el-icon :size="32"><Timer /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value">{{ summary.sleep != null ? `${summary.sleep}h` : '--' }}</div>
              <div class="stat-label">Sleep</div>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20">
      <!-- 体重趋势图 -->
      <el-col :span="12">
        <el-card shadow="hover" v-loading="pageLoading">
          <template #header>
            <div class="card-header">
              <span>Weight Trend (Last 7 Days)</span>
            </div>
          </template>
          <div ref="weightChartRef" style="height: 300px"></div>
        </el-card>
      </el-col>

      <!-- 健康提醒 -->
      <el-col :span="12">
        <el-card shadow="hover" v-loading="pageLoading">
          <template #header>
            <div class="card-header">
              <span>Health Reminders</span>
            </div>
          </template>
          <el-empty v-if="recentAdvice.length === 0 && !pageLoading" description="No health advice yet" />
          <el-timeline v-else>
            <el-timeline-item
              v-for="item in recentAdvice"
              :key="item.id"
              :timestamp="item.createdAt"
              :type="item.priority === 'high' ? 'danger' : item.priority === 'medium' ? 'warning' : 'primary'"
            >
              <h4>{{ item.title }}</h4>
              <p>{{ item.content }}</p>
            </el-timeline-item>
          </el-timeline>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount, computed, nextTick } from 'vue'
import * as echarts from 'echarts'
import { ElMessage } from 'element-plus'
import { useUserStore } from '@/stores/user'
import { getDashboardDataApi } from '@/api/health'
import type { DashboardSummaryDto, HealthAdvice, WeightTrendItemDto } from '@/types/health'
import { log } from 'echarts/types/src/util/log.js'
import { ElMessageBox } from 'element-plus'
const userStore = useUserStore()
const weightChartRef = ref<HTMLElement>()
const pageLoading = ref(false)

let chartInstance: echarts.ECharts | null = null

const currentDate = computed(() => {
  const date = new Date()
  return date.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    weekday: 'long',
  })
})

// 仪表板数据
const summary = ref<DashboardSummaryDto>({
  bmi: null,
  heartRate: null,
  bloodSugar: null,
  sleep: null,
})
const recentAdvice = ref<HealthAdvice[]>([])
const weightTrend = ref<WeightTrendItemDto[]>([])

// 加载仪表板数据
const loadDashboardData = async () => {
  pageLoading.value = true
  try {
    const res = await getDashboardDataApi()
    if (res.data) {
      summary.value = res.data.summary
      recentAdvice.value = res.data.recentAdvice
      weightTrend.value = res.data.weightTrend
      // 数据加载完成后刷新图表
      await nextTick()
      initWeightChart()
    }
  } catch {
    ElMessage.error('Failed to load dashboard data, please refresh')
  } finally {
    pageLoading.value = false
  }
}

// 初始化/更新体重趋势图
const initWeightChart = () => {
  if (!weightChartRef.value) return

  if (!chartInstance) {
    chartInstance = echarts.init(weightChartRef.value)
  }

  const dates = weightTrend.value.map((item) => item.date)
  // weight 为 0 时代表当天无记录，用 null 使折线图显示为断开而非折到 0
  const weights = weightTrend.value.map((item) => (item.weight === 0 ? null : item.weight))

  // 动态计算 Y 轴范围（有效数据 ±2）
  const validWeights = weights.filter((w): w is number => w !== null)
  const minWeight = validWeights.length > 0 ? Math.floor(Math.min(...validWeights)) - 2 : 60
  const maxWeight = validWeights.length > 0 ? Math.ceil(Math.max(...validWeights)) + 2 : 80

  const option: echarts.EChartsOption = {
    tooltip: {
      trigger: 'axis',
      formatter: (params: any) => {
        const p = Array.isArray(params) ? params[0] : params
        return p.value != null ? `${p.name}<br/>Weight: ${p.value} kg` : `${p.name}<br/>No record`
      },
    },
    xAxis: {
      type: 'category',
      data: dates,
      boundaryGap: false,
    },
    yAxis: {
      type: 'value',
      name: 'Weight(kg)',
      min: minWeight,
      max: maxWeight,
    },
    series: [
      {
        name: 'Weight',
        type: 'line',
        smooth: true,
        connectNulls: false,
        data: weights,
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(64, 158, 255, 0.3)' },
            { offset: 1, color: 'rgba(64, 158, 255, 0.05)' },
          ]),
        },
        lineStyle: {
          color: '#409eff',
          width: 2,
        },
        itemStyle: {
          color: '#409eff',
        },
      },
    ],
  }

  chartInstance.setOption(option)
}

// 响应式处理
const handleResize = () => {
  chartInstance?.resize()
}

onMounted(async () => {
  ElMessageBox.confirm('This is a prototype and cannot be used for any medical diagnosis of physical or mental health. It is only for demonstrating programming capabilities.')

  window.addEventListener('resize', handleResize)
  await loadDashboardData()
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
  chartInstance?.dispose()
  chartInstance = null
})
</script>

<style scoped>
.dashboard {
  padding: 0;
}

.welcome-card {
  margin-bottom: 20px;
}

.welcome-card h2 {
  margin: 0 0 10px 0;
  color: #333;
  font-size: 24px;
}

.welcome-card p {
  margin: 0;
  color: #666;
  font-size: 14px;
}

.stats-row {
  margin-bottom: 20px;
}

.stat-card {
  cursor: pointer;
  transition: transform 0.3s;
}

.stat-card:hover {
  transform: translateY(-5px);
}

.stat-item {
  display: flex;
  align-items: center;
}

.stat-icon {
  width: 60px;
  height: 60px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  margin-right: 15px;
  flex-shrink: 0;
}

.stat-info {
  flex: 1;
}

.stat-value {
  font-size: 22px;
  font-weight: bold;
  color: #333;
  margin-bottom: 5px;
}

.stat-label {
  font-size: 14px;
  color: #999;
}

.card-header {
  font-size: 16px;
  font-weight: bold;
}

:deep(.el-timeline-item__content h4) {
  margin: 0 0 4px 0;
  font-size: 14px;
  color: #333;
}

:deep(.el-timeline-item__content p) {
  margin: 0;
  font-size: 13px;
  color: #666;
}
</style>
