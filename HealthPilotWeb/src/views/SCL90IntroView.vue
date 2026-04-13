<template>
  <div class="scl90-intro-page">
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <h2>SCL-90 Symptom Checklist-90 Self-Report</h2>
        </div>
      </template>

      <div class="intro-content">
        <el-alert
          title="Assessment Instructions"
          type="info"
          :closable="false"
          show-icon
          style="margin-bottom: 20px"
        >
          <template #default>
            <p>
              SCL-90 (Symptom Checklist-90) is one of the most well-known mental health assessment scales in the world and the most widely used outpatient screening instrument for psychiatric and psychological disorders.
            </p>
          </template>
        </el-alert>

        <el-divider content-position="left">Scale Introduction</el-divider>
        <div class="intro-section">
          <p>
            <strong>SCL-90 Symptom Checklist-90</strong> (SCL-90) was developed by L.R.Derogatis in 1975. It is one of the most well-known mental health assessment scales in the world and the most widely used outpatient screening instrument for psychiatric and psychological disorders.
          </p>
          <p>
            This scale assesses whether an individual has certain psychological symptoms and their severity from multiple dimensions including sensation, emotion, thinking, consciousness, behavior, lifestyle, interpersonal relationships, diet and sleep. It has good discriminative validity for individuals with psychological symptoms (i.e., those who may be at or near the edge of psychological disorders).
          </p>
        </div>

        <el-divider content-position="left">Assessment Content</el-divider>
        <div class="intro-section">
          <p>This scale contains 90 items covering the following 10 factors:</p>
          <el-row :gutter="20">
            <el-col :span="12">
              <ul class="factor-list">
                <li><strong>Somatization</strong>: Reflects subjective physical discomfort</li>
                <li><strong>Obsessive-Compulsive</strong>: Unwanted thoughts, impulses, or behaviors</li>
                <li><strong>Interpersonal Sensitivity</strong>: Feelings of unease and inferiority</li>
                <li><strong>Depression</strong>: Depressive feelings and mood</li>
                <li><strong>Anxiety</strong>: Restlessness, nervousness, tension and somatic reactions</li>
              </ul>
            </el-col>
            <el-col :span="12">
              <ul class="factor-list">
                <li><strong>Hostility</strong>: Hostility in thought, feeling and behavior</li>
                <li><strong>Phobic Anxiety</strong>: Fear of travel, open spaces, crowds, etc.</li>
                <li><strong>Paranoid Ideation</strong>: Projective thinking, hostility, suspicion, etc.</li>
                <li><strong>Psychoticism</strong>: Hallucinations, thought diffusion, feelings of being controlled</li>
                <li><strong>Other</strong>: Sleep, diet, guilt and other aspects</li>
              </ul>
            </el-col>
          </el-row>
        </div>

        <el-divider content-position="left">Scoring Method</el-divider>
        <div class="intro-section">
          <p>This assessment uses a 5-point scale:</p>
          <el-table :data="scoreTable" border style="margin-top: 15px">
            <el-table-column prop="score" label="Score" width="100" align="center" />
            <el-table-column prop="meaning" label="Meaning" />
          </el-table>
        </div>

        <el-divider content-position="left">Duration</el-divider>
        <div class="intro-section">
          <p>This assessment has 90 questions and takes approximately <strong>15-20 minutes</strong> to complete.</p>
          <p>Please answer each question honestly based on your situation in the past week.</p>
        </div>

        <el-divider content-position="left">Result Interpretation</el-divider>
        <div class="intro-section">
          <p>
            <strong>Scoring Criteria:</strong>
          </p>
          <ul class="result-list">
            <li>Total score > 160 and mean score > 2: further evaluation recommended</li>
            <li>Standard score > 200: significant psychological issues, consider counseling</li>
            <li>Standard score > 250: severe, medical evaluation and treatment recommended</li>
          </ul>
          <p style="margin-top: 15px">
            <strong>Note:</strong> This result is for reference only and cannot replace clinical diagnosis. Seek professional help if you have serious mental health concerns.
          </p>
        </div>

        <div class="action-buttons">
          <el-button type="primary" size="large" @click="startTest">
            <el-icon><Right /></el-icon>
            Start Assessment
          </el-button>
        </div>
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import { Right } from '@element-plus/icons-vue'

const router = useRouter()

const scoreTable = [
  { score: '1 pt', meaning: 'None: No such symptom' },
  { score: '2 pts', meaning: 'Mild: Have the symptom but not frequent or severe' },
  { score: '3 pts', meaning: 'Moderate: Have the symptom, mild to moderate severity' },
  { score: '4 pts', meaning: 'Quite severe: Often have the symptom, moderate to severe' },
  { score: '5 pts', meaning: 'Severe: High frequency and intensity of the symptom' },
]
  import { ElMessageBox } from 'element-plus'

const startTest = () => {
  ElMessageBox.confirm('This is a prototype and cannot be used for any medical diagnosis of physical or mental health. It is only for demonstrating programming capabilities.', '提示', {
    confirmButtonText: 'yes',
    cancelButtonText: 'no',
    type: 'warning',
  })
    .then(() => {
      // 只有点击“确定”才会执行这里
      router.push('/scl90/test')
    })
    .catch(() => {
      // 点击“取消”或关闭弹窗执行这里
      console.log('用户取消了操作')
    })
}
</script>

<style scoped>
.scl90-intro-page {
  padding: 0;
}

.card-header h2 {
  margin: 0;
  color: #333;
  font-size: 24px;
  text-align: center;
}

.intro-content {
  padding: 20px 0;
}

.intro-section {
  margin-bottom: 30px;
  line-height: 1.8;
  color: #666;
}

.intro-section p {
  margin-bottom: 12px;
}

.factor-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.factor-list li {
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.factor-list li:last-child {
  border-bottom: none;
}

.result-list {
  padding-left: 20px;
  margin: 10px 0;
}

.result-list li {
  margin: 8px 0;
  line-height: 1.6;
}

.action-buttons {
  text-align: center;
  margin-top: 40px;
  padding-top: 30px;
  border-top: 1px solid #ebeef5;
}

:deep(.el-divider__text) {
  font-weight: bold;
  color: #409eff;
  font-size: 16px;
}
</style>

