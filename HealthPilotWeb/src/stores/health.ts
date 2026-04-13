import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { HealthData, GetHealthRecordListInput, CreateOrUpdateHealthRecordDto } from '@/types/health'
import {
  getHealthRecordListApi,
  addHealthRecordApi,
  updateHealthRecordApi,
  deleteHealthRecordApi,
} from '@/api/health'

export const useHealthStore = defineStore('health', () => {
  // 当前页健康记录列表
  const healthDataList = ref<HealthData[]>([])
  // 总记录数（来自服务端，用于分页）
  const totalCount = ref(0)
  // 表格 loading 状态
  const loading = ref(false)

  // src/stores/health.ts — Paginated health record retrieval
  // Load the list of health records (server-side pagination + date filtering)
  const loadHealthData = async (params: GetHealthRecordListInput) => {
    loading.value = true
    try {
      const res = await getHealthRecordListApi(params)
      if (res.data) {
        healthDataList.value = res.data.items   // Current page records
        totalCount.value = res.data.totalCount  // Total for pagination
      }
    } finally {
      loading.value = false  // Always clears, even on error
    }
  }

  // 新增健康记录
  const addHealthData = async (data: CreateOrUpdateHealthRecordDto) => {
    await addHealthRecordApi(data)
  }

  // 更新健康记录
  const updateHealthData = async (id: string, data: CreateOrUpdateHealthRecordDto) => {
    await updateHealthRecordApi(id, data)
  }

  // 删除健康记录（软删除）
  const deleteHealthData = async (id: string) => {
    await deleteHealthRecordApi(id)
  }

  return {
    healthDataList,
    totalCount,
    loading,
    loadHealthData,
    addHealthData,
    updateHealthData,
    deleteHealthData,
  }
})
