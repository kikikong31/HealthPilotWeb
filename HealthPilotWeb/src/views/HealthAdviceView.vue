<template>
  <div class="health-advice-page">
    <!-- AI健康建议生成器 -->
    <el-card shadow="hover" class="advice-generator" v-loading="generating" element-loading-text="AI is analyzing your health data and generating advice, please wait...">
      <template #header>
        <div class="card-header">
          <span>AI Smart Health Advice</span>
          <el-button type="primary" @click="generateAIAdvice" :loading="generating">
            <el-icon><MagicStick /></el-icon>
            Generate Personalized Advice
          </el-button>
        </div>
      </template>

      <el-alert
        title="Smart Analysis Tips"
        type="info"
        :closable="false"
        show-icon
      >
        <template #default>
          <p>
            Based on your recent health data (blood pressure, blood sugar, heart rate, exercise, sleep, etc.), we will generate personalized health advice through AI analysis.
          </p>
        </template>
      </el-alert>

      <div v-if="latestAIAdvice" class="ai-advice-content">
        <el-divider content-position="left">Latest AI Advice</el-divider>
        <div class="advice-sections">
          <div v-for="(section, index) in latestAIAdvice.sections" :key="index" class="advice-section">
            <h3>
              <el-icon :color="section.color">
                <component :is="section.icon" />
              </el-icon>
              {{ section.title }}
            </h3>
            <p>{{ section.content }}</p>
          </div>
        </div>
        <div class="advice-footer">
          <el-text type="info" size="small">Generated at: {{ latestAIAdvice.generatedAt }}</el-text>
        </div>
      </div>
    </el-card>

    <!-- 健康建议列表 -->
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <span>Health Advice Records</span>
          <el-space>
            <el-select v-model="filterType" placeholder="Filter Type" style="width: 150px" @change="handleFilter">
              <el-option label="All" value="" />
              <el-option label="Diet" value="diet" />
              <el-option label="Exercise" value="exercise" />
              <el-option label="Lifestyle" value="lifestyle" />
              <el-option label="Health Warning" value="warning" />
            </el-select>
            <el-select v-model="filterPriority" placeholder="Filter Priority" style="width: 150px" @change="handleFilter">
              <el-option label="All" value="" />
              <el-option label="High Priority" value="high" />
              <el-option label="Medium Priority" value="medium" />
              <el-option label="Low Priority" value="low" />
            </el-select>
          </el-space>
        </div>
      </template>

      <div v-loading="loading">
      <el-empty v-if="!loading && filteredAdviceList.length === 0" description="No health advice yet" />

      <div v-else class="advice-list">
        <el-card
          v-for="advice in filteredAdviceList"
          :key="advice.id"
          shadow="hover"
          class="advice-item"
          :class="`priority-${advice.priority}`"
        >
          <div class="advice-header">
            <el-tag :type="getAdviceTypeTag(advice.type)" size="large">
              {{ getAdviceTypeText(advice.type) }}
            </el-tag>
            <el-tag :type="getPriorityType(advice.priority)">
              {{ getPriorityText(advice.priority) }}
            </el-tag>
          </div>

          <h3 class="advice-title">{{ advice.title }}</h3>
          <p class="advice-content">{{ advice.content }}</p>

          <div class="advice-footer">
            <el-text type="info" size="small">
              <el-icon><Clock /></el-icon>
              {{ advice.createdAt }}
            </el-text>
            <el-button type="danger" link @click="handleDeleteAdvice(advice.id)">
              Delete
            </el-button>
          </div>
        </el-card>
      </div>

      <el-pagination
        v-if="totalCount > 0"
        v-model:current-page="page"
        v-model:page-size="pageSize"
        :total="totalCount"
        :page-sizes="[10, 20, 50]"
        layout="total, sizes, prev, pager, next"
        class="advice-pagination"
        @current-change="handlePageChange"
        @size-change="handleSizeChange"
      />
      </div>
    </el-card>

    <!-- 健康知识库 -->
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <span>Health Knowledge Base</span>
        </div>
      </template>

      <el-collapse accordion>
        <el-collapse-item
          v-for="(item, index) in knowledgeBase"
          :key="index"
          :name="index"
        >
          <template #title>
            <div class="knowledge-title">
              <el-icon :color="item.color" :size="20">
                <component :is="item.icon" />
              </el-icon>
              <span>{{ item.title }}</span>
            </div>
          </template>
          <div class="knowledge-content">
            <p>{{ item.content }}</p>
            <ul v-if="item.tips">
              <li v-for="(tip, tipIndex) in item.tips" :key="tipIndex">{{ tip }}</li>
            </ul>
          </div>
        </el-collapse-item>
      </el-collapse>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { sendPostRequestApi, getHealthAdviceListApi, deleteHealthAdviceApi } from '@/api/health'
import type { HealthAdvice } from '@/types/health'

const generating = ref(false)
const latestAIAdvice = ref<any>(null)
const adviceList = ref<HealthAdvice[]>([])
const totalCount = ref(0)
const page = ref(1)
const pageSize = ref(10)
const loading = ref(false)
const filterType = ref('')
const filterPriority = ref('')

// 建议列表（由接口直接返回筛选后的数据）
const filteredAdviceList = computed(() => adviceList.value)

// 获取建议类型标签
const getAdviceTypeTag = (type: string) => {
  const map: Record<string, any> = {
    diet: 'success',
    exercise: 'warning',
    lifestyle: '',
    warning: 'danger',
  }
  return map[type] || ''
}

// 获取建议类型文本
const getAdviceTypeText = (type: string) => {
  const map: Record<string, string> = {
    diet: 'Diet',
    exercise: 'Exercise',
    lifestyle: 'Lifestyle',
    warning: 'Health Warning',
  }
  return map[type] || type
}

// 获取优先级类型
const getPriorityType = (priority: string) => {
  const map: Record<string, any> = {
    high: 'danger',
    medium: 'warning',
    low: 'info',
  }
  return map[priority] || ''
}

// 获取优先级文本
const getPriorityText = (priority: string) => {
  const map: Record<string, string> = {
    high: 'High Priority',
    medium: 'Medium Priority',
    low: 'Low Priority',
  }
  return map[priority] || priority
}

// 类型到图标、颜色的映射（用于 AI 建议展示）
const typeToSectionMeta: Record<string, { icon: string; color: string }> = {
  diet: { icon: 'Apple', color: '#67C23A' },
  exercise: { icon: 'Basketball', color: '#E6A23C' },
  lifestyle: { icon: 'Moon', color: '#409EFF' },
  warning: { icon: 'Warning', color: '#F56C6C' },
}

// Generate AI suggestion (call the app/Health/SendPostRequest interface, without setting timeout)
const generateAIAdvice = async () => {
  generating.value = true
  try {
    const res = await sendPostRequestApi()
    const list = res.data ?? []
    if (list.length === 0) {
      ElMessage.warning('No health advice available')
      return
    }

    const sections = list.map((item) => {
      const meta = typeToSectionMeta[item.type] ?? { icon: 'Document', color: '#909399' }
      return {
        title: item.title,
        content: item.content,
        icon: meta.icon,
        color: meta.color,
      }
    })

    latestAIAdvice.value = {
      sections,
      generatedAt: new Date().toLocaleString('zh-CN'),
    }

    const now = new Date().toLocaleString('zh-CN')
    ElMessage.success('AI health advice has been generated')
    // Refresh the advice list after generating new advice
    loadAdviceList()   // Refresh the advice list
  } catch {
    ElMessage.error('Generation failed, please try again later')
  } finally {
    generating.value = false
  }
}

// 加载建议列表（分页 + 类型/优先级筛选）
const loadAdviceList = async () => {
  loading.value = true
  try {
    const params: Record<string, string | number> = {
      page: page.value,
      pageSize: pageSize.value,
    }
    if (filterType.value) params.type = filterType.value
    if (filterPriority.value) params.priority = filterPriority.value
    const res = await getHealthAdviceListApi(params)
    if (res.data) {
      adviceList.value = res.data.items ?? []
      totalCount.value = res.data.totalCount ?? 0
    }
  } catch {
    adviceList.value = []
  } finally {
    loading.value = false
  }
}

// 筛选/分页变化时重新加载
const handleFilter = () => {
  page.value = 1
  loadAdviceList()
}

const handlePageChange = () => {
  loadAdviceList()
}

const handleSizeChange = () => {
  page.value = 1
  loadAdviceList()
}

// 删除建议
const handleDeleteAdvice = (id: string) => {
  ElMessageBox.confirm('Are you sure you want to delete this advice?', 'Confirm', {
    confirmButtonText: 'Confirm',
    cancelButtonText: 'Cancel',
    type: 'warning',
  })
    .then(async () => {
      await deleteHealthAdviceApi(id)
      ElMessage.success('Deleted successfully')
      loadAdviceList()
    })
    .catch(() => {})
}

// 健康知识库
const knowledgeBase = [
  {
    title: 'What is BMI? How to Calculate?',
    icon: 'TrendCharts',
    color: '#409EFF',
    content:
      'BMI (Body Mass Index) is the body mass index, an internationally used standard for measuring body fatness and health status.',
    tips: [
      'BMI = Weight(kg) / Height²(m²)',
      'BMI < 18.5: Underweight',
      '18.5 ≤ BMI < 24: Normal range',
      '24 ≤ BMI < 28: Overweight',
      'BMI ≥ 28: Obese',
    ],
  },
  {
    title: 'Normal Blood Pressure Range',
    icon: 'Timer',
    color: '#F56C6C',
    content: 'Blood pressure is the pressure exerted by blood on vessel walls. Normal adults should have blood pressure within certain standards.',
    tips: [
      'Normal: Systolic 90-139 mmHg, Diastolic 60-89 mmHg',
      'Hypertension: Systolic ≥ 140 mmHg or Diastolic ≥ 90 mmHg',
      'Hypotension: Systolic < 90 mmHg or Diastolic < 60 mmHg',
      'Monitor blood pressure regularly and maintain a healthy lifestyle',
    ],
  },
  {
    title: 'Normal Blood Sugar Levels',
    icon: 'Sugar',
    color: '#E6A23C',
    content: 'Blood sugar refers to the concentration of glucose in blood, an important energy source. Maintaining stable blood sugar is crucial for health.',
    tips: [
      'Fasting blood glucose: 3.9-6.1 mmol/L',
      '2-hour postprandial: < 7.8 mmol/L',
      'Diabetes diagnosis: Fasting ≥ 7.0 mmol/L',
      'Control diet, exercise moderately, and check regularly',
    ],
  },
  {
    title: 'Ideal Heart Rate Range',
    icon: 'Stopwatch',
    color: '#67C23A',
    content: 'Heart rate is the number of heartbeats per minute. Normal adults have a certain range at rest.',
    tips: [
      'Normal: 60-100 bpm',
      'Athletes: 50-60 bpm (lower heart rate)',
      'Watch for tachycardia (>100) or bradycardia (<60)',
      'Target heart rate during exercise: (220 - age) × 60-80%',
    ],
  },
  {
    title: 'Healthy Sleep Duration',
    icon: 'Moon',
    color: '#909399',
    content: 'Adequate sleep is essential for physical and mental health. Different age groups need different sleep durations.',
    tips: [
      'Adults (18-64): 7-9 hours',
      'Older adults (65+): 7-8 hours',
      'Sleep quality matters more than duration',
      'Maintain a regular sleep schedule and good sleep environment',
      'Avoid electronic devices before bed',
    ],
  },
  {
    title: 'Scientific Exercise Advice',
    icon: 'Basketball',
    color: '#409EFF',
    content: 'Regular exercise can improve cardiovascular function, control weight, and boost immunity.',
    tips: [
      'At least 150 min moderate aerobic exercise per week',
      'Or 75 min vigorous aerobic exercise per week',
      'Strength training 2-3 times per week',
      'Warm up before and stretch after exercise',
      'Progress gradually and avoid overexertion',
    ],
  },
]

onMounted(() => {
  loadAdviceList()
})
</script>

<style scoped>
.health-advice-page {
  padding: 0;
}

.advice-generator {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 16px;
  font-weight: bold;
}

.ai-advice-content {
  margin-top: 20px;
}

.advice-sections {
  display: grid;
  gap: 20px;
}

.advice-section {
  padding: 20px;
  background-color: #f5f7fa;
  border-radius: 8px;
  border-left: 4px solid #409eff;
}

.advice-section h3 {
  margin: 0 0 12px 0;
  color: #333;
  font-size: 18px;
  display: flex;
  align-items: center;
  gap: 8px;
}

.advice-section p {
  margin: 0;
  color: #666;
  line-height: 1.8;
  font-size: 14px;
}

.advice-footer {
  margin-top: 20px;
  text-align: right;
}

.advice-list {
  display: grid;
  gap: 16px;
}

.advice-pagination {
  margin-top: 16px;
  justify-content: flex-end;
}

.advice-item {
  transition: transform 0.3s;
}

.advice-item:hover {
  transform: translateY(-2px);
}

.advice-item.priority-high {
  border-left: 4px solid #f56c6c;
}

.advice-item.priority-medium {
  border-left: 4px solid #e6a23c;
}

.advice-item.priority-low {
  border-left: 4px solid #909399;
}

.advice-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.advice-title {
  margin: 0 0 12px 0;
  color: #333;
  font-size: 18px;
  font-weight: bold;
}

.advice-content {
  margin: 0 0 16px 0;
  color: #666;
  line-height: 1.8;
}

.advice-item .advice-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 16px;
  padding-top: 12px;
  border-top: 1px solid #ebeef5;
}

.knowledge-title {
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 16px;
  font-weight: 500;
}

.knowledge-content {
  padding: 16px;
  line-height: 1.8;
  color: #666;
}

.knowledge-content p {
  margin: 0 0 12px 0;
}

.knowledge-content ul {
  margin: 0;
  padding-left: 20px;
}

.knowledge-content li {
  margin: 8px 0;
}

:deep(.el-collapse-item__header) {
  font-size: 15px;
  padding: 16px 20px;
}
</style>

