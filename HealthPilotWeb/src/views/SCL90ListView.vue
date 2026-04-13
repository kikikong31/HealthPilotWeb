<template>
  <div class="scl90-list-page">
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <span>SCL-90 Psychological Assessment</span>
          <el-button type="primary" @click="goToIntro">
            <el-icon><Plus /></el-icon>
            Start New Assessment
          </el-button>
        </div>
      </template>

      <el-empty v-if="testHistory.length === 0 && !scl90Store.listLoading" description="No assessment records yet">
        <el-button type="primary" @click="goToIntro">Start First Assessment</el-button>
      </el-empty>

      <div v-else class="test-list" v-loading="scl90Store.listLoading">
        <el-card
          v-for="test in testHistory"
          :key="test.id"
          shadow="hover"
          class="test-item"
          @click="viewResult(test.id)"
        >
          <div class="test-header">
            <div class="test-info">
              <h3>SCL-90 Mental Health Assessment</h3>
              <el-text type="info" size="small">
                {{ formatDate(test.createdAt) }}
              </el-text>
            </div>
            <<<el-button type="primary" link @click.stop="viewResult(test.id)">
              View Report
            </el-button>
          </div>

          <el-divider />

          <el-row :gutter="20">
            <el-col :span="6">
              <div class="test-stat">
                <div class="stat-label">Total Score</div>
                <div class="stat-value">{{ test.totalPoint }}</div>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="test-stat">
                <div class="stat-label">Average Score</div>
                <div class="stat-value">{{ test.averageScore }}</div>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="test-stat">
                <div class="stat-label">Status</div>
                <div class="stat-value">
                  <el-tag :type="getTotalStatusType(test.totalPoint)" size="small">
                    {{ getTotalStatusText(test.totalPoint) }}
                  </el-tag>
                </div>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="test-stat">
                <div class="stat-label">Warning Factors</div>
                <div class="stat-value">
                  {{ test.warningFactorCount }} items
                </div>
              </div>
            </el-col>
          </el-row>
        </el-card>
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Plus } from '@element-plus/icons-vue'
import { useSCL90Store } from '@/stores/scl90'

const router = useRouter()
const scl90Store = useSCL90Store()

const testHistory = computed(() => scl90Store.getTestHistory())

const formatDate = (dateStr: string) => {
  const date = new Date(dateStr)
  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
}

const getTotalStatusType = (total: number) => {
  if (total < 160) return 'success'
  if (total < 250) return 'warning'
  return 'danger'
}

const getTotalStatusText = (total: number) => {
  if (total < 160) return 'Good'
  if (total < 250) return 'Needs Attention'
  return 'Requires Attention'
}

const goToIntro = () => {
  router.push('/scl90/intro')
}

const viewResult = (id: string) => {
  router.push(`/scl90/result/${id}`)
}

onMounted(() => {
  scl90Store.loadTestList()
})
</script>

<style scoped>
.scl90-list-page {
  padding: 0;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.test-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.test-item {
  cursor: pointer;
  transition: all 0.3s;
}

.test-item:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.test-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.test-info h3 {
  margin: 0 0 8px 0;
  color: #333;
  font-size: 18px;
}

.test-stat {
  text-align: center;
}

.stat-label {
  font-size: 14px;
  color: #999;
  margin-bottom: 8px;
}

.stat-value {
  font-size: 20px;
  font-weight: bold;
  color: #333;
}
</style>

