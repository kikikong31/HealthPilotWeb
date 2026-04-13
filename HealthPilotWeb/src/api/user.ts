import request from '@/utils/request'
import type { UserInfo, UserInfoResponse, LoginRequest, RegisterRequest, UpdateUserInfoInput } from '@/types/user'

// 登录接口
export const loginApi = (data: LoginRequest) => {
  return request.post<string>('/app/User/CheckLogin', data)
}

// 注册接口
export const registerApi = (data: RegisterRequest) => {
  return request.post<string>('/app/User/RegistUser', data)
}

// 获取用户信息
export const getUserInfoApi = () => {
  return request.get<UserInfoResponse>('/app/User/GetUserInfo')
}

// 更新用户信息
export const updateUserInfoApi = (data: UpdateUserInfoInput) => {
  return request.put('/app/User/UpdateUserInfo', data)
}

