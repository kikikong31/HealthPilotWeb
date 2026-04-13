// SCL90 心理测评类型定义

export interface SCL90Question {
  index: number
  question: string
  point: number | null
  options?: string
}

export interface SCL90Factor {
  name: string
  quesIndexArr: number[]
  total: number
  averageScore: number
  analysis: string
  state: 0 | 1 | 2 // 0:正常 1:轻微 2:严重
  intro: string
  result: Array<{
    point: number
    result: string
    intro: string
  }>
}

export interface SCL90Result {
  totalPoint: number
  averageScore: string
  analysis: string
  avgAnalysis: string
}

export interface SCL90TestData {
  id: string
  userId: string
  questionArr: SCL90Question[]
  groupedQues: SCL90Factor[]
  psyResult: SCL90Result
  createdAt: string
}

/** 测评列表项（接口返回，列表页使用） */
export interface SCL90TestListItem {
  id: string
  createdAt: string
  totalPoint: number
  averageScore: number
  warningFactorCount: number
}

/** 提交测评接口返回 */
export interface SCL90SubmitResult {
  id: string
  createdAt: string
  totalPoint: number
}

