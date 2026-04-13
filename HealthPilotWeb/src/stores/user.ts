import { defineStore } from 'pinia'
import { ref } from 'vue'
import { getUserInfoApi } from '@/api/user'
import type { UserInfo, UserInfoResponse } from '@/types/user'

// 将后端返回的用户信息转换为前端使用的格式
const transformUserInfo = (response: UserInfoResponse): UserInfo => {
  return {
    id: response.id,
    username: response.userName,
    email: response.email,
    isActive: response.isActive,
    avatar: response.headUrl,
    name: response.profile.name || undefined,
    age: response.profile.age || undefined,
    gender: response.profile.gender || undefined,
    phone: response.profile.phone || undefined,
    height: response.profile.height || undefined,
    weight: response.profile.weight || undefined,
  }
}

export const useUserStore = defineStore('user', () => {
  const userInfo = ref<UserInfo | null>(null)
  const token = ref<string>('')
  const isLoggedIn = ref<boolean>(false)

// src/stores/user.ts — Session management
// login(): called after successful API response

  const login = (user: UserInfo, authToken: string) => {
    userInfo.value = user
    token.value = authToken
    isLoggedIn.value = true
    localStorage.setItem('token', authToken)
    localStorage.setItem('userInfo', JSON.stringify(user))
  }

  // 登出
  const logout = () => {
    userInfo.value = null
    token.value = ''
    isLoggedIn.value = false
    localStorage.removeItem('token')
    localStorage.removeItem('userInfo')
  }

  // 更新用户信息
  const updateUserInfo = (info: Partial<UserInfo>) => {
    if (userInfo.value) {
      userInfo.value = { ...userInfo.value, ...info }
      localStorage.setItem('userInfo', JSON.stringify(userInfo.value))
    }
  }

  // initUserInfo(): called by Router guard on every navigation
  const initUserInfo = () => {
    const storedToken = localStorage.getItem('token')
    const storedUserInfo = localStorage.getItem('userInfo')
    if (storedToken && storedUserInfo) {
      token.value = storedToken
      userInfo.value = JSON.parse(storedUserInfo)
      isLoggedIn.value = true
    }
  }

  // 从服务器获取用户信息
  const fetchUserInfo = async () => {
    try {
      const response = await getUserInfoApi()
      if (response.data) {
        const transformedInfo = transformUserInfo(response.data)
        userInfo.value = transformedInfo
        localStorage.setItem('userInfo', JSON.stringify(transformedInfo))
        return transformedInfo
      }
    } catch (error) {
      console.error('获取用户信息失败:', error)
      throw error
    }
  }

  return {
    userInfo,
    token,
    isLoggedIn,
    login,
    logout,
    updateUserInfo,
    initUserInfo,
    fetchUserInfo,
  }
})

