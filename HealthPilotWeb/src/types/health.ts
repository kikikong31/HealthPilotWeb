// ==================== 健康记录相关 ====================

// 健康数据类型（与后端 HealthRecordDto 对齐）
export interface HealthData {
  id: string
  userId: string
  date: string
  bloodPressure?: {
    systolic: number
    diastolic: number
  }
  bloodSugar?: number
  heartRate?: number
  exercise?: {
    duration: number
    type: string
    calories?: number
  }
  sleep?: {
    duration: number
    quality: 'excellent' | 'good' | 'fair' | 'poor'
  }
  weight?: number
  notes?: string
  createdAt: string
}

// 后端 HealthRecordDto（与 HealthData 结构一致，分开定义语义更清晰）
export type HealthRecordDto = HealthData

// 新增/更新健康记录请求体（对应后端 CreateOrUpdateHealthRecordDto）
export interface CreateOrUpdateHealthRecordDto {
  date: string
  systolic?: number
  diastolic?: number
  bloodSugar?: number
  heartRate?: number
  exerciseType?: string
  exerciseDuration?: number
  sleepDuration?: number
  sleepQuality?: string
  weight?: number
  notes?: string
}

// 分页查询请求参数
export interface GetHealthRecordListInput {
  page: number
  pageSize: number
  startDate?: string
  endDate?: string
}

// 分页查询响应
export interface PagedHealthRecordDto {
  items: HealthData[]
  totalCount: number
}

// ==================== 健康分析相关 ====================

export interface HealthAnalysis {
  bmi?: number
  bmiLevel?: 'underweight' | 'normal' | 'overweight' | 'obese'
  bloodPressureStatus?: 'normal' | 'high' | 'low'
  bloodSugarStatus?: 'normal' | 'high' | 'low'
  heartRateStatus?: 'normal' | 'high' | 'low'
  trends?: {
    weight?: 'increasing' | 'decreasing' | 'stable'
    bloodPressure?: 'increasing' | 'decreasing' | 'stable'
    bloodSugar?: 'increasing' | 'decreasing' | 'stable'
  }
  warnings?: string[]
}

// ==================== 仪表板相关 ====================

// 仪表板摘要（对应后端 DashboardSummaryDto）
export interface DashboardSummaryDto {
  bmi?: number | null
  heartRate?: number | null
  bloodSugar?: number | null
  sleep?: number | null
}

// 体重趋势数据项（对应后端 WeightTrendItemDto）
export interface WeightTrendItemDto {
  date: string
  weight: number
}

// 健康建议（对应后端 HealthAdviceDto）
export interface HealthAdvice {
  id: string
  userId: string
  type: 'diet' | 'exercise' | 'lifestyle' | 'warning'
  title: string
  content: string
  priority: 'high' | 'medium' | 'low'
  createdAt: string
}

// ==================== 综合健康报告 ====================

/** 综合健康报告单项 */
export interface HealthReportSectionDto {
  title: string
  content: string
  /** normal | warning | danger | info */
  status: 'normal' | 'warning' | 'danger' | 'info'
}

/** AI 综合健康报告响应（对应后端 HealthReportDto） */
export interface HealthReportDto {
  sections: HealthReportSectionDto[]
  generatedAt: string
}

// ==================== 健康建议相关 ====================

/** 健康建议分页查询请求参数（对应后端 GetHealthAdviceListInput） */
export interface GetHealthAdviceListInput {
  page?: number
  pageSize?: number
  type?: string
  priority?: string
}

/** 健康建议分页查询响应（对应后端 PagedHealthAdviceDto） */
export interface PagedHealthAdviceDto {
  items: HealthAdvice[]
  totalCount: number
}

// 仪表板聚合数据（对应后端 DashboardDataDto）
export interface DashboardDataDto {
  summary: DashboardSummaryDto
  weightTrend: WeightTrendItemDto[]
  recentAdvice: HealthAdvice[]
}

// ==================== 健康分析页接口 ====================

/** 健康分析接口请求参数（Query） */
export interface GetHealthAnalysisInput {
  /** 体重趋势取最近几天，7 | 30 | 90，默认 90 */
  weightDays?: 7 | 30 | 90
  /** 图表用完整记录取最近几天，默认 30 */
  chartDays?: number
}


// src/types/health.ts — Health Analysis Response DTO

/** Summary metrics shown at the top of the Analysis page */
export interface HealthAnalysisSummaryDto {
  bmi?: number | null
  heartRate?: number | null
  bloodSugar?: number | null
  sleep?: number | null
  bloodPressureSystolic?: number | null
  bloodPressureDiastolic?: number | null
}

/** Full aggregated payload returned by GetHealthAnalysisData */
export interface HealthAnalysisDataDto {
  summary: HealthAnalysisSummaryDto    // Latest metric snapshot
  weightTrend: WeightTrendItemDto[]   // Weight trend data for charting
  records: HealthData[]              // Full health records for the chart period
}
