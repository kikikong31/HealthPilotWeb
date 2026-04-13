import request from '@/utils/request'
import type {
  SCL90TestData,
  SCL90TestListItem,
  SCL90SubmitResult,
  SCL90Question,
  SCL90Factor,
  SCL90Result,
} from '@/types/scl90'

/** 提交测评请求体（与后端 SCL90SubmitInput 一致） */
export interface SCL90SubmitInput {
  questionArr: SCL90Question[]
  groupedQues: SCL90Factor[]
  psyResult: SCL90Result
}

/**
 * 提交 SCL-90 测评
 * POST /app/SCL90/Submit
 */
export const submitScl90Api = (data: SCL90SubmitInput) => {
  return request.post<SCL90SubmitResult>('/app/Evaluations/Submit', data)
}

/**
 * 获取测评历史列表
 * GET /app/SCL90/GetTestList?page=1&pageSize=50
 */
export const getScl90TestListApi = (params?: { page?: number; pageSize?: number }) => {
  const query: Record<string, number> = {}
  if (params?.page != null) query.page = params.page
  if (params?.pageSize != null) query.pageSize = params.pageSize
  return request.get<SCL90TestListItem[]>('/app/Evaluations/GetTestList', {
    params: Object.keys(query).length ? query : undefined,
  })
}

/**
 * 获取单次测评详情（报告页）
 * GET /app/SCL90/GetTestResult?id=xxx
 */
export const getScl90TestResultApi = (id: string) => {
  return request.get<SCL90TestData>('/app/Evaluations/GetTestResult', { params: { id } })
}
