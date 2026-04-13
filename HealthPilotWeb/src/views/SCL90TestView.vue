<template>
  <div class="scl90-test-page">
    <el-card shadow="hover" class="test-card">
      <template #header>
        <div class="card-header">
          <span>SCL-90 Symptom Checklist-90 Self-Report</span>
          <el-text type="info">Question {{ currentIndex + 1 }} / 90</el-text>
        </div>
      </template>

      <div class="card-body">
        <!-- 进度条 -->
        <div class="progress-container">
          <el-progress
            :percentage="progressPercentage"
            :stroke-width="20"
            :show-text="true"
            :format="() => `${answeredCount}/90`"
          />
          <div class="progress-text">
            <span>Completed {{ answeredCount }} / 90 questions</span>
          </div>
        </div>

        <!-- 题目区域 -->
        <div v-if="currentQuestion" class="question-container">
          <div class="question-title">
            {{ currentIndex + 1 }}. {{ currentQuestion.question }}
          </div>

          <div class="options-container">
            <div
              v-for="(option, index) in options"
              :key="index"
              class="option-item"
              :class="{ active: currentQuestion.point === option.value }"
              @click="selectOption(option.value, option.label)"
            >
              <div class="option-label">{{ option.label }}</div>
              <div class="option-text">{{ option.text }}</div>
            </div>
          </div>
        </div>

        <el-skeleton v-else :rows="6" animated />

        <!-- 操作按钮 -->
        <div class="action-buttons">
          <el-button
            :disabled="currentIndex === 0"
            @click="handlePrevious"
          >
            <el-icon><ArrowLeft /></el-icon>
            Previous
          </el-button>

          <el-button
            v-if="currentIndex < 89"
            type="primary"
            :disabled="!currentQuestion || !currentQuestion.point"
            @click="handleNext"
          >
            Next
            <el-icon><ArrowRight /></el-icon>
          </el-button>

          <el-button
            v-else
            type="primary"
            :disabled="!currentQuestion || !currentQuestion.point || submitting"
            :loading="submitting"
            @click="handleSubmit"
          >
            <el-icon><Check /></el-icon>
            Submit
          </el-button>
        </div>

        <!-- 提示信息 -->
        <el-alert
          v-if="currentQuestion && !currentQuestion.point"
          title="Please select your answer"
          type="warning"
          :closable="false"
          show-icon
          class="warning-alert"
        />
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowLeft, ArrowRight, Check } from '@element-plus/icons-vue'
import { useSCL90Store } from '@/stores/scl90'
import { useUserStore } from '@/stores/user'
import type { SCL90Question } from '@/types/scl90'

const router = useRouter()
const scl90Store = useSCL90Store()
const userStore = useUserStore()

const currentIndex = ref(0)
const submitting = ref(false)
const questionArr = ref<SCL90Question[]>([])

const options = [
  { value: 1, label: 'A', text: 'None: No such symptom' },
  { value: 2, label: 'B', text: 'Mild: Have the symptom but not frequent or severe' },
  { value: 3, label: 'C', text: 'Moderate: Have the symptom, mild to moderate severity' },
  { value: 4, label: 'D', text: 'Quite severe: Often have the symptom, moderate to severe' },
  { value: 5, label: 'E', text: 'Severe: High frequency and intensity of the symptom' },
]

// 当前题目
const currentQuestion = computed(() => {
  return questionArr.value[currentIndex.value]
})

// 已回答题目数
const answeredCount = computed(() => {
  return questionArr.value.filter((q) => q.point !== null).length
})

// 进度百分比（基于实际回答的题目数）
const progressPercentage = computed(() => {
  return Math.round((answeredCount.value / 90) * 100)
})

// 选择选项
const selectOption = (value: number, label: string) => {
  if (currentQuestion.value) {
    currentQuestion.value.point = value
    currentQuestion.value.options = label

    // 立即跳转到下一题（使用 nextTick 确保 DOM 更新后再跳转）
    nextTick(() => {
      if (currentIndex.value < 89) {
        currentIndex.value++
      }
    })
  }
}

// 上一题
const handlePrevious = () => {
  if (currentIndex.value > 0) {
    currentIndex.value--
  }
}

// 下一题
const handleNext = () => {
  if (!currentQuestion.value.point) {
    ElMessage.warning('Please select an answer first')
    return
  }

  if (currentIndex.value < 89) {
    currentIndex.value++
  }
}

// 提交测评
const handleSubmit = async () => {
  if (!currentQuestion.value.point) {
    ElMessage.warning('Please select an answer first')
    return
  }

  // 检查是否所有题目都已回答
  const unanswered = questionArr.value.filter((q) => q.point === null)
  if (unanswered.length > 0) {
    const result = await ElMessageBox.confirm(
      `${unanswered.length} questions unanswered. Submit anyway?`,
      'Confirm',
      {
        confirmButtonText: 'Submit',
        cancelButtonText: 'Continue',
        type: 'warning',
      }
    ).catch(() => false)

    if (!result) return
  }


  submitting.value = true

  try {
    // Step 1: Score all 90 questions on the front end
    const { questionArr: finalQuestions, groupedQues, psyResult } =
      scl90Store.calculateResult(questionArr.value)

    // Step 2: Submit computed result to back end for storage
    const result = await scl90Store.submitTestResult({
      userId: userStore.userInfo?.id || '',
      questionArr: finalQuestions,
      groupedQues,
      psyResult,
    })

    ElMessage.success('Assessment submitted successfully!')

   // Step 3: Navigate to result page using server-returned ID
    router.push(`/scl90/result/${result.id}`)
  } catch {
    ElMessage.error('Submission failed, please try again')
  } finally {
    submitting.value = false
  }
}

onMounted(() => {
  // 初始化题目
  questionArr.value = scl90Store.initQuestions()
})
</script>

<style scoped>
.scl90-test-page {
  height: calc(100vh - 120px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
  overflow: hidden;
}

.test-card {
  width: 100%;
  max-width: 900px;
  height: 100%;
  display: flex;
  flex-direction: column;
}

.test-card :deep(.el-card__header) {
  padding: 20px;
  flex-shrink: 0;
}

.test-card :deep(.el-card__body) {
  flex: 1;
  overflow: hidden;
  padding: 20px;
}

.card-body {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.progress-container {
  flex-shrink: 0;
  margin-bottom: 15px;
}

.progress-text {
  text-align: center;
  margin-top: 8px;
  color: #666;
  font-size: 14px;
}

.question-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  min-height: 0;
}

.question-title {
  font-size: 18px;
  font-weight: 500;
  color: #333;
  margin-bottom: 15px;
  line-height: 1.6;
  padding: 12px 15px;
  background-color: #f5f7fa;
  border-radius: 8px;
  border-left: 4px solid #409eff;
  flex-shrink: 0;
}

.options-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 10px;
  overflow-y: auto;
  padding-right: 5px;
}

.options-container::-webkit-scrollbar {
  width: 6px;
}

.options-container::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 3px;
}

.options-container::-webkit-scrollbar-thumb {
  background: #409eff;
  border-radius: 3px;
}

.options-container::-webkit-scrollbar-thumb:hover {
  background: #66b1ff;
}

.option-item {
  display: flex;
  align-items: center;
  padding: 12px 15px;
  border: 2px solid #e4e7ed;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.3s;
  background-color: #fff;
  flex-shrink: 0;
}

.option-item:hover {
  border-color: #409eff;
  background-color: #ecf5ff;
  transform: translateX(5px);
}

.option-item.active {
  border-color: #409eff;
  background-color: #ecf5ff;
  box-shadow: 0 2px 12px rgba(64, 158, 255, 0.2);
}

.option-label {
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #409eff;
  color: #fff;
  border-radius: 50%;
  font-weight: bold;
  font-size: 16px;
  margin-right: 12px;
  flex-shrink: 0;
}

.option-item.active .option-label {
  background-color: #67c23a;
}

.option-text {
  flex: 1;
  font-size: 14px;
  color: #333;
  line-height: 1.5;
}

.action-buttons {
  display: flex;
  justify-content: space-between;
  margin-top: 15px;
  padding-top: 15px;
  border-top: 1px solid #ebeef5;
  flex-shrink: 0;
}

.action-buttons .el-button {
  min-width: 120px;
}

.warning-alert {
  margin-top: 10px;
  flex-shrink: 0;
}
</style>

