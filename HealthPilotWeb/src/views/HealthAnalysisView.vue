<template>
  <div class="health-analysis-page" v-loading="pageLoading">
    <!-- BMI分析 -->
    <el-card shadow="hover" class="analysis-card">
      <template #header>
        <div class="card-header">
          <span>BMI Body Mass Index Analysis</span>
        </div>
      </template>

      <el-row :gutter="20">
        <el-col :span="12">
          <div class="bmi-display">
            <div class="bmi-value">{{ currentBMI }}</div>
            <div class="bmi-label">Current BMI</div>
            <el-tag :type="bmiStatusType" size="large" class="bmi-tag">
              {{ bmiStatusText }}
            </el-tag>
          </div>
        </el-col>
        <el-col :span="12">
          <div class="bmi-chart" ref="bmiChartRef" style="height: 250px"></div>
        </el-col>
      </el-row>

      <el-divider />

      <div class="bmi-reference">
        <h4>BMI Reference:</h4>
        <el-row :gutter="10">
          <el-col :span="6">
            <div class="reference-item">
              <el-tag type="warning">Underweight</el-tag>
              <span>&lt; 18.5</span>
            </div>
          </el-col>
          <el-col :span="6">
            <div class="reference-item">
              <el-tag type="success">Normal</el-tag>
              <span>18.5 - 23.9</span>
            </div>
          </el-col>
          <el-col :span="6">
            <div class="reference-item">
              <el-tag type="warning">Overweight</el-tag>
              <span>24 - 27.9</span>
            </div>
          </el-col>
          <el-col :span="6">
            <div class="reference-item">
              <el-tag type="danger">Obese</el-tag>
              <span>≥ 28</span>
            </div>
          </el-col>
        </el-row>
      </div>
    </el-card>

    <!-- src/views/HealthAnalysisView.vue — Dynamic period selector -->
    <!-- Weight Trend Analysis -->
    <el-card shadow="hover" class="analysis-card">
      <template #header>
        <div class="card-header">
          <span>Weight Trend Analysis</span>
          <el-radio-group v-model="weightPeriod" @change="updateWeightChart">
            <el-radio-button value="7">Last 7 days</el-radio-button>
            <el-radio-button value="30">Last 30 days</el-radio-button>
            <el-radio-button value="90">Last 90 days</el-radio-button>
          </el-radio-group>
        </div>
      </template>
      <div ref="weightTrendChartRef" style="height: 350px"></div>
      <div class="trend-summary">
        <el-alert :title="weightTrendText" :type="weightTrendType" show-icon />
      </div>
    </el-card>

    <!-- 血压分析 -->
    <el-row :gutter="20">
      <el-col :span="12">
        <el-card shadow="hover" class="analysis-card">
          <template #header>
            <div class="card-header">
              <span>Blood Pressure Trend Analysis</span>
            </div>
          </template>
          <div ref="bloodPressureChartRef" style="height: 300px"></div>
          <div class="status-indicator">
            <el-tag :type="bloodPressureStatusType">{{ bloodPressureStatusText }}</el-tag>
          </div>
        </el-card>
      </el-col>

      <el-col :span="12">
        <el-card shadow="hover" class="analysis-card">
          <template #header>
            <div class="card-header">
              <span>Blood Sugar Trend Analysis</span>
            </div>
          </template>
          <div ref="bloodSugarChartRef" style="height: 300px"></div>
          <div class="status-indicator">
            <el-tag :type="bloodSugarStatusType">{{ bloodSugarStatusText }}</el-tag>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 心率和睡眠分析 -->
    <el-row :gutter="20">
      <el-col :span="12">
        <el-card shadow="hover" class="analysis-card">
          <template #header>
            <div class="card-header">
              <span>Heart Rate Analysis</span>
            </div>
          </template>
          <div ref="heartRateChartRef" style="height: 300px"></div>
          <div class="status-indicator">
            <el-tag :type="heartRateStatusType">{{ heartRateStatusText }}</el-tag>
          </div>
        </el-card>
      </el-col>

      <el-col :span="12">
        <el-card shadow="hover" class="analysis-card">
          <template #header>
            <div class="card-header">
              <span>Sleep Quality Analysis</span>
            </div>
          </template>
          <div ref="sleepChartRef" style="height: 300px"></div>
          <div class="sleep-summary">
            <p>Avg Sleep Duration: <strong>{{ avgSleepDuration }}h</strong></p>
            <p>Recommended: 7-9h</p>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 运动分析 -->
    <el-card shadow="hover" class="analysis-card">
      <template #header>
        <div class="card-header">
          <span>Exercise Analysis</span>
        </div>
      </template>
      <el-row :gutter="20">
        <el-col :span="16">
          <div ref="exerciseChartRef" style="height: 300px"></div>
        </el-col>
        <el-col :span="8">
          <div class="exercise-stats">
            <div class="stat-item">
              <div class="stat-label">Total Exercise Time</div>
              <div class="stat-value">{{ totalExerciseTime }} min</div>
            </div>
            <div class="stat-item">
              <div class="stat-label">Avg Daily</div>
              <div class="stat-value">{{ avgDailyExercise }} min</div>
            </div>
            <div class="stat-item">
              <div class="stat-label">Exercise Days</div>
              <div class="stat-value">{{ exerciseDays }} days</div>
            </div>
            <div class="stat-item">
              <div class="stat-label">Total Calories</div>
              <div class="stat-value">{{ totalCalories }} cal</div>
            </div>
          </div>
        </el-col>
      </el-row>
    </el-card>

    <!-- 健康报告 -->
    <el-card shadow="hover" class="analysis-card" v-loading="reportGenerating" element-loading-text="AI is generating comprehensive health report, please wait...">
      <template #header>
        <div class="card-header">
          <span>Comprehensive Health Report</span>
          <div class="card-header-right">
            <el-text v-if="healthReport" type="info" size="small" style="margin-right: 12px">
              Generated at: {{ healthReport.generatedAt }}
            </el-text>
            <el-button type="primary" :loading="reportGenerating" @click="generateReport">
              {{ healthReport ? 'Regenerate' : 'Generate Report' }}
            </el-button>
          </div>
        </div>
      </template>

      <div v-if="healthReport && !reportGenerating" class="health-report">
        <el-timeline>
          <el-timeline-item
            v-for="(item, index) in healthReport.sections"
            :key="index"
            :type="statusToTimelineType(item.status)"
          >
            <div class="report-item">
              <h4>{{ item.title }}</h4>
              <p>{{ item.content }}</p>
            </div>
          </el-timeline-item>
        </el-timeline>
      </div>
      <el-empty v-else-if="!reportGenerating" description="Click Generate Report to get AI analysis based on your health data" />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, nextTick } from 'vue'
import * as echarts from 'echarts'
import { ElMessage } from 'element-plus'
import { useUserStore } from '@/stores/user'
import { getHealthAnalysisDataApi, generateHealthReportApi } from '@/api/health'
import type { HealthData, HealthAnalysisSummaryDto, WeightTrendItemDto, HealthReportDto } from '@/types/health'

const userStore = useUserStore()

// 分析页数据（由 GetHealthAnalysisData 接口拉取）
const analysisSummary = ref<HealthAnalysisSummaryDto | null>(null)
const analysisWeightTrend = ref<WeightTrendItemDto[]>([])
const analysisRecords = ref<HealthData[]>([])
const pageLoading = ref(false)

const bmiChartRef = ref<HTMLElement>()
const weightTrendChartRef = ref<HTMLElement>()
const bloodPressureChartRef = ref<HTMLElement>()
const bloodSugarChartRef = ref<HTMLElement>()
const heartRateChartRef = ref<HTMLElement>()
const sleepChartRef = ref<HTMLElement>()
const exerciseChartRef = ref<HTMLElement>()

const weightPeriod = ref('30')
const healthReport = ref<HealthReportDto | null>(null)
const reportGenerating = ref(false)

// 当前 BMI：优先用接口返回的 summary.bmi，否则用最新记录体重 + 用户身高计算
const currentBMI = computed(() => {
  if (analysisSummary.value?.bmi != null) {
    return analysisSummary.value.bmi.toFixed(1)
  }
  const latestData = analysisRecords.value.find((item) => item.weight)
  const weight = latestData?.weight ?? userStore.userInfo?.weight
  const height = userStore.userInfo?.height
  if (weight && height) {
    const heightInMeters = height / 100
    const bmi = weight / (heightInMeters * heightInMeters)
    return bmi.toFixed(1)
  }
  return '-'
})

// BMI状态
const bmiStatusType = computed(() => {
  const bmi = parseFloat(currentBMI.value)
  if (isNaN(bmi)) return 'info'
  if (bmi < 18.5) return 'warning'
  if (bmi < 24) return 'success'
  if (bmi < 28) return 'warning'
  return 'danger'
})

const bmiStatusText = computed(() => {
  const bmi = parseFloat(currentBMI.value)
  if (isNaN(bmi)) return 'No Data'
  if (bmi < 18.5) return 'Underweight'
  if (bmi < 24) return 'Normal'
  if (bmi < 28) return 'Overweight'
  return 'Obese'
})

// 体重趋势（按 period 取最近 7/30/90 条）
const weightTrendForChart = computed(() => {
  const n = parseInt(weightPeriod.value) || 30
  return analysisWeightTrend.value.filter((item) => item.weight > 0).slice(-n)
})

const weightTrendText = computed(() => {
  const data = weightTrendForChart.value
  if (data.length < 2) return 'Insufficient data for trend analysis'

  const firstWeight = data[0].weight
  const lastWeight = data[data.length - 1].weight
  const diff = lastWeight - firstWeight

  if (Math.abs(diff) < 0.5) {
    return `Weight stable, fluctuation < 0.5kg in ${weightPeriod.value} days`
  } else if (diff > 0) {
    return `Weight increasing, +${diff.toFixed(1)}kg in ${weightPeriod.value} days`
  } else {
    return `Weight decreasing, -${Math.abs(diff).toFixed(1)}kg in ${weightPeriod.value} days`
  }
})

const weightTrendType = computed(() => {
  const data = weightTrendForChart.value
  if (data.length < 2) return 'info'
  const diff = data[data.length - 1].weight - data[0].weight
  if (Math.abs(diff) < 0.5) return 'success'
  return 'warning'
})

// 血压状态（优先 summary，否则从 records 取最新一条）
const bloodPressureStatusType = computed(() => {
  const s = analysisSummary.value
  if (s?.bloodPressureSystolic != null && s?.bloodPressureDiastolic != null) {
    if (s.bloodPressureSystolic < 90 || s.bloodPressureDiastolic < 60) return 'warning'
    if (s.bloodPressureSystolic >= 140 || s.bloodPressureDiastolic >= 90) return 'danger'
    return 'success'
  }
  const latestData = analysisRecords.value.find((item) => item.bloodPressure)
  if (!latestData?.bloodPressure) return 'info'
  const { systolic, diastolic } = latestData.bloodPressure
  if (systolic < 90 || diastolic < 60) return 'warning'
  if (systolic >= 140 || diastolic >= 90) return 'danger'
  return 'success'
})

const bloodPressureStatusText = computed(() => {
  const s = analysisSummary.value
  if (s?.bloodPressureSystolic != null && s?.bloodPressureDiastolic != null) {
    if (s.bloodPressureSystolic < 90 || s.bloodPressureDiastolic < 60) return 'Low BP'
    if (s.bloodPressureSystolic >= 140 || s.bloodPressureDiastolic >= 90) return 'High BP, Note'
    return 'Normal BP'
  }
  const latestData = analysisRecords.value.find((item) => item.bloodPressure)
  if (!latestData?.bloodPressure) return 'No Data'
  const { systolic, diastolic } = latestData.bloodPressure
  if (systolic < 90 || diastolic < 60) return 'Low BP'
  if (systolic >= 140 || diastolic >= 90) return 'High BP, Note'
  return 'Normal BP'
})

// 血糖状态
const bloodSugarStatusType = computed(() => {
  const value = analysisSummary.value?.bloodSugar
  if (value != null) {
    if (value < 3.9) return 'warning'
    if (value > 6.1) return 'danger'
    return 'success'
  }
  const latestData = analysisRecords.value.find((item) => item.bloodSugar)
  if (!latestData?.bloodSugar) return 'info'
  const v = latestData.bloodSugar
  if (v < 3.9) return 'warning'
  if (v > 6.1) return 'danger'
  return 'success'
})

const bloodSugarStatusText = computed(() => {
  const value = analysisSummary.value?.bloodSugar
  if (value != null) {
    if (value < 3.9) return 'Low Blood Sugar'
    if (value > 6.1) return 'High Blood Sugar, Note'
    return 'Normal Blood Sugar'
  }
  const latestData = analysisRecords.value.find((item) => item.bloodSugar)
  if (!latestData?.bloodSugar) return 'No Data'
  const v = latestData.bloodSugar
  if (v < 3.9) return 'Low Blood Sugar'
  if (v > 6.1) return 'High Blood Sugar, Note'
  return 'Normal Blood Sugar'
})

// 心率状态
const heartRateStatusType = computed(() => {
  const value = analysisSummary.value?.heartRate
  if (value != null) {
    if (value < 60) return 'warning'
    if (value > 100) return 'danger'
    return 'success'
  }
  const latestData = analysisRecords.value.find((item) => item.heartRate)
  if (!latestData?.heartRate) return 'info'
  const v = latestData.heartRate
  if (v < 60) return 'warning'
  if (v > 100) return 'danger'
  return 'success'
})

const heartRateStatusText = computed(() => {
  const value = analysisSummary.value?.heartRate
  if (value != null) {
    if (value < 60) return 'Low Heart Rate'
    if (value > 100) return 'High Heart Rate'
    return 'Normal Heart Rate'
  }
  const latestData = analysisRecords.value.find((item) => item.heartRate)
  if (!latestData?.heartRate) return 'No Data'
  const v = latestData.heartRate
  if (v < 60) return 'Low Heart Rate'
  if (v > 100) return 'High Heart Rate'
  return 'Normal Heart Rate'
})

// 睡眠统计（基于 analysisRecords）
const avgSleepDuration = computed(() => {
  const data = analysisRecords.value.filter((item) => item.sleep?.duration)
  if (data.length === 0) return '0'
  const total = data.reduce((sum, item) => sum + (item.sleep?.duration || 0), 0)
  return (total / data.length).toFixed(1)
})

// 运动统计（基于 analysisRecords）
const totalExerciseTime = computed(() => {
  return analysisRecords.value
    .filter((item) => item.exercise?.duration)
    .reduce((sum, item) => sum + (item.exercise?.duration || 0), 0)
})

const avgDailyExercise = computed(() => {
  const days = 30
  return Math.round(totalExerciseTime.value / Math.max(days, 1))
})

const exerciseDays = computed(() => {
  return analysisRecords.value.filter((item) => item.exercise?.duration && item.exercise.duration > 0).length
})

const totalCalories = computed(() => {
  return analysisRecords.value
    .filter((item) => item.exercise?.calories)
    .reduce((sum, item) => sum + (item.exercise?.calories || 0), 0)
})

// 初始化BMI图表
const initBMIChart = () => {
  if (!bmiChartRef.value) return

  const chart = echarts.init(bmiChartRef.value)
  const bmi = parseFloat(currentBMI.value)

  if (isNaN(bmi)) return

  const option = {
    series: [
      {
        type: 'gauge',
        startAngle: 180,
        endAngle: 0,
        min: 15,
        max: 35,
        splitNumber: 4,
        axisLine: {
          lineStyle: {
            width: 20,
            color: [
              [0.175, '#67C23A'],
              [0.45, '#E6A23C'],
              [0.65, '#F56C6C'],
              [1, '#909399'],
            ],
          },
        },
        pointer: {
          itemStyle: {
            color: 'auto',
          },
        },
        axisTick: {
          distance: -20,
          length: 5,
          lineStyle: {
            color: '#fff',
            width: 2,
          },
        },
        splitLine: {
          distance: -20,
          length: 20,
          lineStyle: {
            color: '#fff',
            width: 4,
          },
        },
        axisLabel: {
           distance: 25,
          color: 'auto',
          fontSize: 12,
        },
        detail: {
          valueAnimation: true,
          formatter: '{value}',
          color: 'auto',
          fontSize: 30
        },
        data: [
          {
            value: bmi,
          },
        ],
      },
    ],
  }

  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 初始化体重趋势图表
const initWeightTrendChart = () => {
  if (!weightTrendChartRef.value) return

  const chart = echarts.init(weightTrendChartRef.value)
  updateWeightChartData(chart)

  window.addEventListener('resize', () => chart.resize())
}

// 更新体重图表数据（使用 analysisWeightTrend 按 period 取最近 7/30/90）
const updateWeightChartData = (chart?: any) => {
  if (!weightTrendChartRef.value) return

  const chartInstance = chart || echarts.getInstanceByDom(weightTrendChartRef.value)
  if (!chartInstance) return

  const data = weightTrendForChart.value
  const dates = data.map((item) => item.date)
  const weights = data.map((item) => item.weight)

  const option = {
    tooltip: {
      trigger: 'axis',
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      data: dates,
      boundaryGap: false,
    },
    yAxis: {
      type: 'value',
      name: 'Weight(kg)',
    },
    series: [
      {
        name: 'Weight',
        type: 'line',
        smooth: true,
        data: weights,
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(64, 158, 255, 0.3)' },
            { offset: 1, color: 'rgba(64, 158, 255, 0.05)' },
          ]),
        },
        lineStyle: {
          color: '#409eff',
          width: 3,
        },
        itemStyle: {
          color: '#409eff',
        },
      },
    ],
  }

  chartInstance.setOption(option)
}

// 更新体重图表
const updateWeightChart = () => {
  nextTick(() => {
    updateWeightChartData()
  })
}

// 初始化血压图表（取 analysisRecords 中最近 14 条有血压的）
const initBloodPressureChart = () => {
  if (!bloodPressureChartRef.value) return

  const chart = echarts.init(bloodPressureChartRef.value)

  const data = analysisRecords.value
    .filter((item) => item.bloodPressure)
    .slice(0, 14)
    .reverse()

  const dates = data.map((item) => item.date.substring(5))
  const systolic = data.map((item) => item.bloodPressure?.systolic)
  const diastolic = data.map((item) => item.bloodPressure?.diastolic)

  const option = {
    tooltip: {
      trigger: 'axis',
    },
    legend: {
      data: ['Systolic', 'Diastolic'],
      left: 'left',      // 水平靠左，也可写 '5%' 或 10（像素）
      bottom: '90%',      // 贴底部，也可写 '2%' 留一点边距
      orient: 'horizontal',  // 水平排列（默认就是，可省略）
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      data: dates,
    },
    yAxis: {
      type: 'value',
      name: 'mmHg',
    },
    series: [
      {
        name: 'Systolic',
        type: 'line',
        data: systolic,
        smooth: true,
        lineStyle: { color: '#F56C6C' },
        itemStyle: { color: '#F56C6C' },
      },
      {
        name: 'Diastolic',
        type: 'line',
        data: diastolic,
        smooth: true,
        lineStyle: { color: '#409EFF' },
        itemStyle: { color: '#409EFF' },
      },
    ],
  }

  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 初始化血糖图表
const initBloodSugarChart = () => {
  if (!bloodSugarChartRef.value) return

  const chart = echarts.init(bloodSugarChartRef.value)

  const data = analysisRecords.value
    .filter((item) => item.bloodSugar)
    .slice(0, 14)
    .reverse()

  const dates = data.map((item) => item.date.substring(5))
  const values = data.map((item) => item.bloodSugar)

  const option = {
    tooltip: {
      trigger: 'axis',
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      data: dates,
    },
    yAxis: {
      type: 'value',
      name: 'mmol/L',
      min: 3,
      max: 8,
    },
    series: [
      {
        name: 'Blood Sugar',
        type: 'line',
        data: values,
        smooth: true,
        lineStyle: { color: '#E6A23C' },
        itemStyle: { color: '#E6A23C' },
        markLine: {
          data: [
            { yAxis: 3.9, name: 'Normal Lower', lineStyle: { color: '#67C23A' } },
            { yAxis: 6.1, name: 'Normal Upper', lineStyle: { color: '#67C23A' } },
          ],
        },
      },
    ],
  }

  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 初始化心率图表
const initHeartRateChart = () => {
  if (!heartRateChartRef.value) return

  const chart = echarts.init(heartRateChartRef.value)

  const data = analysisRecords.value
    .filter((item) => item.heartRate)
    .slice(0, 14)
    .reverse()

  const dates = data.map((item) => item.date.substring(5))
  const values = data.map((item) => item.heartRate)

  const option = {
    tooltip: {
      trigger: 'axis',
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      data: dates,
    },
    yAxis: {
      type: 'value',
      name: 'bpm',
      min: 50,
      max: 110,
    },
    series: [
      {
        name: 'Heart Rate',
        type: 'line',
        data: values,
        smooth: true,
        lineStyle: { color: '#F56C6C' },
        itemStyle: { color: '#F56C6C' },
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(245, 108, 108, 0.3)' },
            { offset: 1, color: 'rgba(245, 108, 108, 0.05)' },
          ]),
        },
      },
    ],
  }

  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 初始化睡眠图表
const initSleepChart = () => {
  if (!sleepChartRef.value) return

  const chart = echarts.init(sleepChartRef.value)

  const data = analysisRecords.value
    .filter((item) => item.sleep?.duration)
    .slice(0, 14)
    .reverse()

  const dates = data.map((item) => item.date.substring(5))
  const values = data.map((item) => item.sleep?.duration)

  const option = {
    tooltip: {
      trigger: 'axis',
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      data: dates,
    },
    yAxis: {
      type: 'value',
      name: 'Hours',
      min: 0,
      max: 12,
    },
    series: [
      {
        name: 'Sleep Duration',
        type: 'bar',
        data: values,
        itemStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: '#667eea' },
            { offset: 1, color: '#764ba2' },
          ]),
        },
        markLine: {
          data: [
            { yAxis: 7, name: 'Recommended Lower', lineStyle: { color: '#67C23A' } },
            { yAxis: 9, name: 'Recommended Upper', lineStyle: { color: '#67C23A' } },
          ],
        },
      },
    ],
  }

  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 初始化运动图表
const initExerciseChart = () => {
  if (!exerciseChartRef.value) return

  const chart = echarts.init(exerciseChartRef.value)

  const data = analysisRecords.value.filter((item) => item.exercise?.type)
  const exerciseTypeDisplayMap: Record<string, string> = {
    跑步: 'Running', 游泳: 'Swimming', 骑行: 'Cycling', 瑜伽: 'Yoga', 健身: 'Gym', 其他: 'Other',
  }

  const exerciseTypes: Record<string, number> = {}
  data.forEach((item) => {
    const type = item.exercise?.type
    if (type) {
      exerciseTypes[type] = (exerciseTypes[type] || 0) + 1
    }
  })

  const pieData = Object.keys(exerciseTypes).map((key) => ({
    name: exerciseTypeDisplayMap[key] || key,
    value: exerciseTypes[key],
  }))

  const option = {
    tooltip: {
      trigger: 'item',
    },
    legend: {
      orient: 'vertical',
      left: 'left',
    },
    series: [
      {
        name: 'Exercise Type',
        type: 'pie',
        radius: ['40%', '70%'],
        avoidLabelOverlap: false,
        itemStyle: {
          borderRadius: 10,
          borderColor: '#fff',
          borderWidth: 2,
        },
        label: {
          show: true,
          formatter: '{b}: {d}%',
        },
        emphasis: {
          label: {
            show: true,
            fontSize: 16,
            fontWeight: 'bold',
          },
        },
        data: pieData,
      },
    ],
  }

  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// status 映射到 el-timeline-item 的 type
const statusToTimelineType = (status: string) => {
  const map: Record<string, string> = {
    normal: 'success',
    warning: 'warning',
    danger: 'danger',
    info: 'primary',
  }
  return map[status] ?? 'primary'
}

// 调用 AI 生成综合健康报告
const generateReport = async () => {
  reportGenerating.value = true
  try {
    const res = await generateHealthReportApi()
    if (res.data) {
      healthReport.value = res.data
      ElMessage.success('Comprehensive health report has been generated')
    }
  } catch {
    ElMessage.error('Report generation failed, please try again later')
  } finally {
    reportGenerating.value = false
  }
}

// 拉取分析页数据并初始化图表
const loadAnalysisData = async () => {
  pageLoading.value = true
  try {
    const res = await getHealthAnalysisDataApi({ weightDays: 90, chartDays: 30 })
    if (res.data) {
      analysisSummary.value = res.data.summary
      analysisWeightTrend.value = res.data.weightTrend ?? []
      analysisRecords.value = res.data.records ?? []
    }
    await nextTick()
    initBMIChart()
    initWeightTrendChart()
    initBloodPressureChart()
    initBloodSugarChart()
    initHeartRateChart()
    initSleepChart()
    initExerciseChart()
  } catch {
    ElMessage.error('Failed to load health analysis data, please refresh and try again')
  } finally {
    pageLoading.value = false
  }
}

onMounted(() => {
  loadAnalysisData()
})
</script>

<style scoped>
.health-analysis-page {
  padding: 0;
}

.analysis-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 16px;
  font-weight: bold;
}

.bmi-display {
  text-align: center;
  padding: 40px 0;
}

.bmi-value {
  font-size: 72px;
  font-weight: bold;
  color: #409eff;
  line-height: 1;
  margin-bottom: 10px;
}

.bmi-label {
  font-size: 18px;
  color: #666;
  margin-bottom: 20px;
}

.bmi-tag {
  font-size: 16px;
  padding: 8px 20px;
}

.bmi-reference {
  padding: 20px;
  background-color: #f5f7fa;
  border-radius: 8px;
}

.bmi-reference h4 {
  margin: 0 0 15px 0;
  color: #333;
}

.reference-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
}

.reference-item span {
  color: #666;
  font-size: 14px;
}

.trend-summary {
  margin-top: 20px;
}

.status-indicator {
  margin-top: 15px;
  text-align: center;
}

.sleep-summary {
  margin-top: 20px;
  padding: 15px;
  background-color: #f5f7fa;
  border-radius: 8px;
  text-align: center;
}

.sleep-summary p {
  margin: 8px 0;
  color: #666;
}

.sleep-summary strong {
  color: #409eff;
  font-size: 18px;
}

.exercise-stats {
  display: flex;
  flex-direction: column;
  gap: 20px;
  padding: 20px;
}

.exercise-stats .stat-item {
  padding: 20px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 8px;
  text-align: center;
  color: #fff;
}

.exercise-stats .stat-label {
  font-size: 14px;
  opacity: 0.9;
  margin-bottom: 8px;
}

.exercise-stats .stat-value {
  font-size: 24px;
  font-weight: bold;
}

.health-report {
  padding: 20px 0;
}

.report-item h4 {
  margin: 0 0 8px 0;
  color: #333;
  font-size: 16px;
}

.report-item p {
  margin: 0;
  color: #666;
  line-height: 1.8;
  font-size: 14px;
}

.card-header-right {
  display: flex;
  align-items: center;
}
</style>

