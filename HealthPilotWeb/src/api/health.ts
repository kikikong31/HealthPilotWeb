import request from '@/utils/request'
import type {
  DashboardDataDto,
  GetHealthRecordListInput,
  PagedHealthRecordDto,
  HealthRecordDto,
  CreateOrUpdateHealthRecordDto,
  GetHealthAnalysisInput,
  HealthAnalysisDataDto,
  HealthAdvice,
  GetHealthAdviceListInput,
  PagedHealthAdviceDto,
  HealthReportDto,
} from '@/types/health'

// 获取仪表板聚合数据（摘要 + 7天体重趋势 + 最近健康建议）
export const getDashboardDataApi = () => {
  return request.get<DashboardDataDto>('/app/Health/GetDashboardData')
}

// 分页获取健康记录列表（支持日期范围筛选）
// 后端为 [HttpGet] + [FromQuery]，参数需通过 URL 查询字符串传递
export const getHealthRecordListApi = (data: GetHealthRecordListInput) => {
  const params: Record<string, string | number> = {
    page: data.page,
    pageSize: data.pageSize,
  }
  if (data.startDate) params.startDate = data.startDate
  if (data.endDate) params.endDate = data.endDate
  return request.get<PagedHealthRecordDto>('/app/Health/GetHealthRecordList', { params })
}

// 新增健康记录
export const addHealthRecordApi = (data: CreateOrUpdateHealthRecordDto) => {
  return request.post<HealthRecordDto>('/app/Health/AddHealthRecord', data)
}

// 更新健康记录
export const updateHealthRecordApi = (id: string, data: CreateOrUpdateHealthRecordDto) => {
  return request.put<HealthRecordDto>(`/app/Health/UpdateHealthRecord/${id}`, data)
}

// 删除健康记录
export const deleteHealthRecordApi = (id: string) => {
  return request.delete(`/app/Health/DeleteHealthRecord/${id}`)
}

// 获取健康分析页数据（体重趋势 7/30/90 天 + 近期完整记录，用于图表与报告）
export const getHealthAnalysisDataApi = (params?: GetHealthAnalysisInput) => {
  const query: Record<string, string | number> = {}
  if (params?.weightDays) query.weightDays = params.weightDays
  if (params?.chartDays) query.chartDays = params.chartDays
  return request.get<HealthAnalysisDataDto>('/app/Health/GetHealthAnalysisData', {
    params: Object.keys(query).length ? query : undefined,
  })
}


// src/api/health.ts — AI Health Advice & Report Generation

/** Trigger Qianwen LLM to generate personalised exercise goals.
 *  timeout: 0 disables the default 10s limit — LLM responses
 *  can take 15–30 seconds depending on prompt complexity. */

export const sendPostRequestApi = () => {
  return request.post<HealthAdvice[]>('/app/Health/SendPostRequest', {}, { timeout: 0 })
}

/** 分页获取健康建议列表（支持类型、优先级筛选） */
export const getHealthAdviceListApi = (params: GetHealthAdviceListInput) => {
  const query: Record<string, string | number> = {}
  if (params.page != null) query.page = params.page
  if (params.pageSize != null) query.pageSize = params.pageSize
  if (params.type) query.type = params.type
  if (params.priority) query.priority = params.priority
  return request.get<PagedHealthAdviceDto>('/app/Health/GetHealthAdviceList', {
    params: Object.keys(query).length ? query : undefined,
  })
}

/** 删除健康建议 */
export const deleteHealthAdviceApi = (id: string) => {
  return request.delete(`/app/Health/DeleteHealthAdvice/${id}`)
}

/** Trigger Qianwen LLM to generate a comprehensive health report. */
export const generateHealthReportApi = () => {
  return request.post<HealthReportDto>('/app/Health/GenerateHealthReport', {}, { timeout: 0 })
}
