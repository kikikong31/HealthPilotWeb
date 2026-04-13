<template>
  <div class="scl90-result-page" v-loading="pageLoading">
    <template v-if="testData">
    <div ref="reportRef" class="report-content">
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <h2>SCL-90 Mental Health Report - {{ userStore.userInfo?.name || 'User' }}</h2>
          <div class="header-actions">
            <el-button type="primary" @click="downloadReport" :loading="downloading">
              <el-icon><Download /></el-icon>
              Download Report
            </el-button>
            <el-button @click="goBack">
              <el-icon><ArrowLeft /></el-icon>
              Back
            </el-button>
          </div>
        </div>
      </template>

      <!-- 总体得分 -->
      <div class="summary-section">
        <el-row :gutter="20">
          <el-col :span="8">
            <div class="score-card">
              <div class="score-label">Total Score</div>
              <div class="score-value">{{ testData.psyResult.totalPoint }}</div>
              <div class="score-tip">Max: 450 pts</div>
            </div>
          </el-col>
          <el-col :span="8">
            <div class="score-card">
              <div class="score-label">Average Score</div>
              <div class="score-value">{{ testData.psyResult.averageScore }}</div>
              <div class="score-tip">Mean per item</div>
            </div>
          </el-col>
          <el-col :span="8">
            <div class="score-card" :class="getTotalStatusClass()">
              <div class="score-label">Assessment Result</div>
              <div class="score-value status-text">{{ getTotalStatusText() }}</div>
              <div class="score-tip">{{ getTotalTip() }}</div>
            </div>
          </el-col>
        </el-row>
      </div>

      <!-- 总体分析 -->
      <el-card shadow="never" class="analysis-card">
        <template #header>
          <span class="section-title">Overall Analysis</span>
        </template>
        
        <div class="analysis-section">
          <el-alert
            :title="getOverallStatusTitle()"
            :type="getTotalStatusType(testData.psyResult.totalPoint)"
            :closable="false"
            show-icon
          >
            <p>
              Per Chinese norms: total score &gt; 160 and mean score &gt; 2 suggest further evaluation.
              Standard score &gt; 200 indicates significant psychological issues, consider counseling.
              Score &gt; 250 is more severe, medical evaluation and treatment recommended.
            </p>
          </el-alert>
          
          <div class="analysis-text">
            <p v-if="testData.psyResult.totalPoint < 160">
              Good mental health. Rarely physical discomfort from psychological causes, or obsessive thoughts/behaviors.
              Generally positive attitude, good coping with stress, well-adapted to social life,
              able to derive joy and fulfillment from work and life. Continue maintaining a calm, optimistic mindset and psychological balance.
            </p>
            <p v-else>
              Mental health attention needed. Possible somatic symptoms, anxiety, sadness, low self-esteem, social avoidance,
              hostility, paranoia; severe cases may show phobic, depressive or psychotic features; insomnia, loss of appetite.
              Assessment indicates recent difficulties that may affect daily life and require attention.
            </p>
            
            <div class="advice-box">
              <h4>Recommendations</h4>
              <p v-if="testData.psyResult.totalPoint < 160">
                Continue maintaining a calm, optimistic mindset and psychological balance.
              </p>
              <p v-else>
                Pay attention to your mental health. Cultivate a positive outlook and self-confidence.
                Learn stress management and interpersonal skills. Stay motivated and competitive;
                build a supportive social network; acquire mental health knowledge and self-regulation skills.
                Seek professional help if self-help is insufficient.
              </p>
            </div>
          </div>
        </div>
      </el-card>

      <!-- 图表 -->
      <el-card shadow="never" class="chart-card">
        <template #header>
          <span class="section-title">Factor Score Trend</span>
        </template>
        <div ref="chartRef" style="height: 400px"></div>
      </el-card>

      <!-- 因子得分表格 -->
      <el-card shadow="never" class="factor-card">
        <template #header>
          <span class="section-title">Factor Analysis</span>
        </template>
        <el-table :data="testData.groupedQues" stripe border>
          <el-table-column prop="name" label="Factor" width="150" />
          <el-table-column prop="total" label="Total" width="100" align="center" />
          <el-table-column prop="averageScore" label="Mean" width="100" align="center">
            <template #default="{ row }">
              {{ row.averageScore.toFixed(2) }}
            </template>
          </el-table-column>
          <el-table-column prop="intro" label="Result" min-width="200" />
          <el-table-column label="Status" width="120" align="center">
            <template #default="{ row }">
              <el-tag :type="getFactorStatusType(row.state)">
                {{ getFactorStatusText(row.state) }}
              </el-tag>
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <!-- 各因子详细说明（默认全部展开，便于下载报告） -->
      <el-card shadow="never" class="detail-card">
        <template #header>
          <span class="section-title">Factor Details</span>
        </template>
        <el-collapse v-model="expandedFactorNames">
          <el-collapse-item
            v-for="(factor, index) in testData.groupedQues"
            :key="index"
            :name="index"
          >
            <template #title>
              <div class="factor-collapse-header">
                <span>{{ factor.name }}</span>
                <el-tag
                  :type="getFactorStatusType(factor.state)"
                  size="small"
                  style="margin-left: 10px"
                >
                  {{ getFactorStatusText(factor.state) }}
                </el-tag>
                <span style="margin-left: auto; color: #999; font-size: 14px">
                  Total: {{ factor.total }}, Mean: {{ factor.averageScore.toFixed(2) }}
                </span>
              </div>
            </template>
            
            <div class="factor-detail-content">
              <div class="analysis-subsection">
                <h4>Description</h4>
                <p>{{ getFactorDescription(factor.name) }}</p>
                <p>{{ getFactorStatusDescription(factor) }}</p>
              </div>
              
              <div class="analysis-subsection">
                <h4>Recommendations</h4>
                <p>{{ getFactorAdvice(factor) }}</p>
              </div>
            </div>
          </el-collapse-item>
        </el-collapse>
      </el-card>

      <!-- 答题记录 -->
      <el-card shadow="never" class="answer-card">
        <template #header>
          <span class="section-title">Answer Record</span>
        </template>
        <div class="answer-grid">
          <div
            v-for="(item, index) in testData.questionArr"
            :key="index"
            class="answer-item"
            :title="item.question"
          >
            <span class="answer-number">{{ index + 1 }}</span>
            <span class="answer-option">{{ item.options || '-' }}</span>
          </div>
        </div>
      </el-card>

      <!-- 说明 -->
      <el-alert
        title="Important Notice"
        type="warning"
        :closable="false"
        show-icon
        style="margin-top: 20px"
      >
        <template #default>
          <p>
            1. Total score &gt;= 180: mild symptoms, mental health attention needed.
          </p>
          <p>2. 5+ factors with mild symptoms: report marked as mild.</p>
          <p>3. Any factor in severe range: report marked as severe.</p>
          <p>4. Otherwise: good report.</p>
          <p>5. Higher scores indicate more issues requiring attention.</p>
          <p style="margin-top: 10px; font-weight: bold">
            Note: This result is for reference only, not clinical diagnosis. Seek professional help for serious mental health concerns.
          </p>
        </template>
      </el-alert>
    </el-card>
    </div>
    </template>
    <el-empty v-else-if="!pageLoading" description="Test result not found" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, nextTick, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import * as echarts from 'echarts'
import html2canvas from 'html2canvas'
import { ArrowLeft, Download } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { useUserStore } from '@/stores/user'
import { getScl90TestResultApi } from '@/api/scl90'
import type { SCL90TestData } from '@/types/scl90'

const route = useRoute()
const router = useRouter()
const userStore = useUserStore()

const chartRef = ref<HTMLElement>()
const reportRef = ref<HTMLElement>()
const downloading = ref(false)
/** 测评详情（从接口加载） */
const testData = ref<SCL90TestData | null>(null)
/** 详情加载状态 */
const pageLoading = ref(false)
/** 各因子折叠面板：默认全部展开（0～9），便于下载报告时包含全部内容 */
const expandedFactorNames = ref<number[]>([])

// 获取总分状态
const getTotalStatusClass = () => {
  if (!testData.value) return ''
  const total = testData.value.psyResult.totalPoint
  if (total < 160) return 'status-good'
  if (total < 250) return 'status-warning'
  return 'status-danger'
}

const getTotalStatusText = () => {
  if (!testData.value) return ''
  const total = testData.value.psyResult.totalPoint
  if (total < 160) return 'Good'
  if (total < 250) return 'Needs Attention'
  return 'Requires Attention'
}

const getTotalTip = () => {
  if (!testData.value) return ''
  const total = testData.value.psyResult.totalPoint
  if (total < 160) return 'Good mental health'
  if (total < 250) return 'Further evaluation recommended'
  return 'Professional help recommended'
}

// 获取总分状态类型
const getTotalStatusType = (totalPoint: number) => {
  if (totalPoint < 160) return 'success'
  if (totalPoint < 250) return 'warning'
  return 'danger'
}

// 获取因子状态
const getFactorStatusType = (state: number) => {
  const types: any[] = ['success', 'warning', 'danger']
  return types[state] || 'info'
}

const getFactorStatusText = (state: number) => {
  const texts = ['Normal', 'Mild Warning', 'Severe Warning']
  return texts[state] || 'Unknown'
}

// 初始化图表
const initChart = () => {
  if (!chartRef.value || !testData.value) return

  const chart = echarts.init(chartRef.value)

  const factorNames = testData.value.groupedQues.map((f) => f.name)
  const scores = testData.value.groupedQues.map((f) => f.averageScore)
  const warningLine = [1.86, 2.21, 2.17, 2.1, 1.83, 2.05, 1.67, 2.01, 1.72, 2.01]
  const dangerLine = [3.51, 3.51, 3.51, 3.51, 3.51, 3.51, 3.51, 3.51, 3.51, 3.51]

  const option = {
    tooltip: {
      trigger: 'axis',
    },
    legend: {
      data: ['Score', 'Mild Warning', 'Severe Warning'],
    },
    grid: {
      left: '5%',
      right: '8%',
      bottom: '15%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      data: factorNames,
      axisLabel: {
        rotate: 45,
        interval: 0,
      },
      name: 'Factor',
    },
    yAxis: {
      type: 'value',
      name: 'Score',
    },
    series: [
      {
        name: 'Score',
        type: 'line',
        smooth: false,
        symbolSize: 10,
        data: scores,
        itemStyle: {
          color: '#409eff',
        },
        lineStyle: {
          color: '#409eff',
          width: 3,
        },
      },
      {
        name: 'Mild Warning',
        type: 'line',
        data: warningLine,
        itemStyle: {
          color: '#ffc100',
        },
        lineStyle: {
          color: '#ffc100',
          width: 2,
          type: 'dashed',
        },
      },
      {
        name: 'Severe Warning',
        type: 'line',
        data: dangerLine,
        itemStyle: {
          color: '#ff2500',
        },
        lineStyle: {
          color: '#ff2500',
          width: 2,
          type: 'dashed',
        },
      },
    ],
  }

  chart.setOption(option)

  window.addEventListener('resize', () => {
    chart.resize()
  })
}

// 获取总体状态标题
const getOverallStatusTitle = () => {
  if (!testData.value) return ''
  const total = testData.value.psyResult.totalPoint
  if (total < 160) return 'Good Mental Health'
  if (total < 250) return 'Mental Health Attention Needed'
  return 'Mental Health Requires Attention'
}

// 获取因子描述
const getFactorDescription = (factorName: string) => {
  const descriptions: Record<string, string> = {
    Somatization: 'Somatization mainly reflects subjective physical discomfort, including cardiovascular, gastrointestinal, respiratory discomfort, headache, back pain, muscle soreness, and other somatic manifestations of anxiety.',
    'Obsessive-Compulsive': 'Obsessive-compulsive dimension refers to unwanted thoughts, impulses, or behaviors that are difficult to control, and some general perceptual disturbances.',
    'Interpersonal Sensitivity': 'Interpersonal sensitivity refers to feelings of unease and inferiority, especially when comparing with others. High scorers often have inferiority, distress, and poor interpersonal relationships.',
    Depression: 'Depression reflects depressive feelings and mood, with reduced interest in life, lack of motivation, and loss of energy, including disappointment, pessimism, and related somatic complaints.',
    Anxiety: 'Anxiety includes clinically significant anxiety-related symptoms, such as restlessness, nervousness, tension and somatic reactions.',
    Hostility: 'Hostility reflects hostile manifestations in thought, feeling and behavior, from irritation and argument to physical aggression and outbursts.',
    'Phobic Anxiety': 'Phobic anxiety reflects traditional phobic states or agoraphobia, fear of travel, open spaces, crowds, or public places and transportation, as well as social phobia.',
    'Paranoid Ideation': 'Paranoid ideation mainly refers to thinking aspects such as projective thinking, hostility, suspicion, delusions, and passive experiences.',
    Psychoticism: 'Psychoticism mainly manifests as hallucinations, thought diffusion, feelings of being controlled, and other psychotic features.',
    Other: 'This dimension mainly reflects sleep, diet and guilt-related aspects.',
  }
  return descriptions[factorName] || ''
}

// 获取因子状态描述
const getFactorStatusDescription = (factor: any) => {
  if (factor.state === 0) {
    return 'This factor score is within normal range, no significant symptoms.'
  } else if (factor.state === 1) {
    return 'This factor score is slightly elevated, mild symptoms possible, attention recommended.'
  } else {
    return 'This factor score is elevated, significant symptoms present, attention required.'
  }
}

// 获取因子建议
const getFactorAdvice = (factor: any) => {
  const adviceMap: Record<string, Record<number, string>> = {
    Somatization: {
      0: 'Monitor stress levels and address accumulated tension early. Maintain positive attitude and healthy lifestyle: balanced diet, exercise, regular medical checkups.',
      1: 'If you often feel physical discomfort, determine whether it is physiological or psychological. Consider a full physical exam. For mild symptoms, increase exercise and learn relaxation techniques.',
      2: 'Determine whether physical discomfort is physiological or psychological. Seek a full physical exam. For severe symptoms, consider professional counseling and treatment.',
    },
    'Obsessive-Compulsive': {
      0: 'Maintain your current state. Face life with a calm attitude, accept imperfection, avoid excessive demands on self and others, keep appropriate stress levels.',
      1: 'Learn basic psychological knowledge. Avoid excessive self-control and perfectionism. Do not over-worry or over-focus on details.',
      2: 'Avoid excessive self-control, perfectionism and rumination. If self-help is insufficient, seek professional help.',
    },
    'Interpersonal Sensitivity': {
      0: 'Maintain current state. Stay optimistic and confident in relationships. Broaden and deepen social connections. Strong relationships provide value and belonging.',
      1: 'Learn interpersonal skills to improve relationships. Seek professional help if needed.',
      2: 'Step out of your comfort zone and try to make more friends. Seek professional help if needed.',
    },
    Depression: {
      0: 'Maintain a positive mindset. Recognize and regulate emotions, use healthy coping strategies to overcome low mood and face life challenges.',
      1: 'Learn to express and release emotions. Develop positive thinking. Give yourself relaxation and opportunities to talk and express feelings. Do things that bring joy.',
      2: 'Consider professional counseling. Develop positive thinking, seek support and venting, engage in enjoyable activities, set goals to enrich life.',
    },
    Anxiety: {
      0: 'Moderate anxiety when facing stress is normal and can motivate problem-solving. Learn anxiety control methods such as muscle relaxation and deep breathing.',
      1: 'If often anxious, learn relaxation techniques and venting methods. Consider talking to a counselor.',
      2: 'If often anxious, consider professional counseling. Learn relaxation and venting techniques.',
    },
    Hostility: {
      0: 'Your friendly and open attitude earns trust and support. Maintain this mindset for a harmonious and joyful life.',
      1: 'When hostile feelings arise, regulate emotions. Remind yourself to stay calm, take deep breaths before reacting. Learn appropriate venting and regulation methods.',
      2: 'Regulate and control hostile emotions. Try self-adjustment: focus on others\' positives, practice tolerance. Seek professional help if self-help is insufficient.',
    },
    'Phobic Anxiety': {
      0: 'Feeling fear in frightening situations is normal. Occasional fear of heights or water is fine if it does not severely affect life.',
      1: 'Focus energy on meaningful and achievable goals. Join group activities to reduce tension, build resilience and a positive character.',
      2: 'Focus energy on meaningful goals. Join group activities to reduce tension and build resilience. Seek professional help if fear persists despite self-efforts.',
    },
    'Paranoid Ideation': {
      0: 'Maintain trust in self and others. Exchange views with others, understand different perspectives, correct extreme views.',
      1: 'Avoid being overly sensitive and suspicious. Reduce vigilance and tension. Be more tolerant, think positively, trust others.',
      2: 'Avoid being overly sensitive and suspicious. Adjust paranoid thinking with psychological knowledge. Be tolerant, trust others. Seek professional help if needed.',
    },
    Psychoticism: {
      0: 'Continue maintaining these attitudes and practices for mental health.',
      1: 'If psychotic features appear, consult a counselor soon. Refer to mental health facility if needed.',
      2: 'If psychotic features appear, consult a counselor soon. Refer to mental health facility if needed.',
    },
    Other: {
      0: 'No abnormality in sleep, diet or guilt. Maintain good sleep and diet habits.',
      1: 'Ensure adequate sleep and rest. Develop healthy eating habits. Contact counselor for insomnia or guilt issues.',
      2: 'Balance work and rest. Ensure good sleep to avoid fatigue and poor concentration. Maintain healthy diet. Contact counselor promptly for insomnia or guilt issues.',
    },
  }

  const factorAdvice = adviceMap[factor.name]
  if (factorAdvice) {
    return factorAdvice[factor.state] || ''
  }
  return ''
}

// 下载报告
const downloadReport = async () => {
  if (!reportRef.value) return

  downloading.value = true
  try {
    // 等待图表渲染完成
    await nextTick()
    await new Promise((resolve) => setTimeout(resolve, 500))

    const canvas = await html2canvas(reportRef.value, {
      backgroundColor: '#ffffff',
      scale: 2, // 提高清晰度
      useCORS: true,
      logging: false,
    })

    // 创建下载链接
    const link = document.createElement('a')
    const fileName = `SCL90_Mental_Health_Report_${userStore.userInfo?.name || 'User'}_${new Date().toISOString().split('T')[0]}.png`
    link.download = fileName
    link.href = canvas.toDataURL('image/png')
    
    // 触发下载
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)

    ElMessage.success('Report downloaded successfully!')
  } catch (error) {
    console.error('下载失败:', error)
    ElMessage.error('Report download failed, please try again')
  } finally {
    downloading.value = false
  }
}

const goBack = () => {
  router.push('/scl90')
}

/** 根据路由 id 加载测评详情 */
const loadTestResult = async () => {
  const id = route.params.id as string
  if (!id) return

  pageLoading.value = true
  testData.value = null
  try {
    const res = await getScl90TestResultApi(id)
    if (res.data) {
      testData.value = res.data
      // 默认展开全部因子说明，便于下载报告
      expandedFactorNames.value = res.data.groupedQues?.map((_, i) => i) ?? []
      await nextTick()
      initChart()
    }
  } catch {
    ElMessage.error('Failed to load test report, please try again')
  } finally {
    pageLoading.value = false
  }
}

onMounted(() => {
  loadTestResult()
})

watch(() => route.params.id, () => {
  loadTestResult()
})
</script>

<style scoped>
.scl90-result-page {
  padding: 0;
}

.report-content {
  background-color: #fff;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.card-header h2 {
  margin: 0;
  color: #333;
  font-size: 20px;
}

.summary-section {
  margin-bottom: 30px;
}

.score-card {
  text-align: center;
  padding: 30px 20px;
  background: linear-gradient(135deg, #4b5f35 0%, #9dc2d1 100%);
  border-radius: 8px;
  color: #fff;
}

.score-card.status-good {
  background: linear-gradient(135deg, #67c23a 0%, #85ce61 100%);
}

.score-card.status-warning {
  background: linear-gradient(135deg, #e6a23c 0%, #f0a020 100%);
}

.score-card.status-danger {
  background: linear-gradient(135deg, #f56c6c 0%, #f78989 100%);
}

.score-label {
  font-size: 14px;
  opacity: 0.9;
  margin-bottom: 10px;
}

.score-value {
  font-size: 36px;
  font-weight: bold;
  margin-bottom: 8px;
}

.status-text {
  font-size: 36px;
}

.score-tip {
  font-size: 12px;
  opacity: 0.8;
}

.section-title {
  font-size: 18px;
  font-weight: bold;
  color: #333;
}

.analysis-card,
.chart-card,
.factor-card,
.detail-card,
.answer-card {
  margin-top: 20px;
}

.analysis-section {
  padding: 20px 0;
}

.analysis-text {
  margin-top: 20px;
  line-height: 1.8;
  color: #666;
}

.analysis-text p {
  margin-bottom: 15px;
  text-indent: 2em;
}

.advice-box {
  margin-top: 20px;
  padding: 20px;
  background-color: #ecf5ff;
  border-left: 4px solid #409eff;
  border-radius: 4px;
}

.advice-box h4 {
  margin: 0 0 10px 0;
  color: #409eff;
  font-size: 16px;
}

.advice-box p {
  margin: 0;
  color: #666;
  line-height: 1.8;
}

.factor-collapse-header {
  display: flex;
  align-items: center;
  width: 100%;
  font-size: 16px;
  font-weight: 500;
}

.factor-detail-content {
  padding: 20px;
  background-color: #fafafa;
}

.analysis-subsection {
  margin-bottom: 20px;
}

.analysis-subsection:last-child {
  margin-bottom: 0;
}

.analysis-subsection h4 {
  margin: 0 0 10px 0;
  color: #409eff;
  font-size: 15px;
  font-weight: 600;
}

.analysis-subsection p {
  margin: 0;
  color: #666;
  line-height: 1.8;
  text-align: justify;
}

.answer-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(80px, 1fr));
  gap: 10px;
}

.answer-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 10px;
  background-color: #f5f7fa;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.3s;
}

.answer-item:hover {
  background-color: #ecf5ff;
  transform: translateY(-2px);
}

.answer-number {
  font-size: 12px;
  color: #999;
  margin-bottom: 5px;
}

.answer-option {
  font-size: 16px;
  font-weight: bold;
  color: #409eff;
}
</style>

