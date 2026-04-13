// 用户档案信息
export interface UserProfile {
  id: string
  name?: string | null
  age?: number | null
  gender?: 'male' | 'female' | 'other' | null
  phone?: string | null
  height?: number | null // 身高（cm）
  weight?: number | null // 体重（kg）
}

// 后端返回的用户信息
export interface UserInfoResponse {
  id: string
  userName: string
  email: string
  isActive: boolean
  headUrl?: string
  profile: UserProfile
}

// 前端使用的用户信息（扁平化处理）
export interface UserInfo {
  id: string
  username: string
  email: string
  isActive?: boolean
  avatar?: string
  phone?: string
  name?: string
  age?: number
  gender?: 'male' | 'female' | 'other'
  height?: number // 身高（cm）
  weight?: number // 体重（kg）
  createdAt?: string
}

// 登录表单（前端使用）
export interface LoginForm {
  email: string
  password: string
  rememberMe?: boolean
}

// 登录请求（发送给后端）
export interface LoginRequest {
  userName: string
  passWord: string
}

// 注册表单（前端使用）
export interface RegisterForm {
  username: string
  email: string
  password: string
  confirmPassword: string
  agreement?: boolean
}

// 注册请求（发送给后端）
export interface RegisterRequest {
  userName: string
  email: string
  password: string
}

// 更新用户信息请求（对应后端 UpdateUserInfoRequest）
export interface UpdateUserInfoInput {
  email?: string
  name?: string
  phone?: string
  gender?: 'male' | 'female' | 'other'
  age?: number
  height?: number
  weight?: number
}

