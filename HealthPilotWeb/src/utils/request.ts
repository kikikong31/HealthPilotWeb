import axios, { type AxiosInstance, type AxiosRequestConfig, type AxiosResponse } from 'axios'
import { useUserStore } from '@/stores/user'
import { ElMessage } from 'element-plus'
import router from '@/router'

// 定义后端返回的统一结构
export interface ApiResult {
  success: boolean
  code: string
  message: string
}

export interface ApiResultWithData<T = any> extends ApiResult {
  data?: T
}

// 创建 axios 实例
const service: AxiosInstance = axios.create({
  baseURL: 'http://localhost:5251/',
  timeout: 10000, // 请求超时时间
  headers: {
    'Content-Type': 'application/json',
  },
})

// src/utils/request.ts — Request Interceptor
service.interceptors.request.use(
  (config: AxiosRequestConfig) => {
    // Get the token from the store.
    const userStore = useUserStore()
    if (userStore.token) {
      if (!config.headers) {
        config.headers = {}
      }
      config.headers.Authorization = `Bearer ${userStore.token}`
    }
    return config
  },
  (error) => {
    console.error('Request error:', error)
    return Promise.reject(error)
  }
)

// Response Interceptor — Unified error handling
service.interceptors.response.use(
  (response: AxiosResponse<ApiResult | ApiResultWithData>) => {
    const res = response.data

    // code="0" Success
    if (res.code === '0') {
      return response.data
    }

    // code="403" Forbidden - Token expired or invalid
    if (res.code === '403') {
      ElMessage.error(res.message || 'Your login has expired. Please log in again.')
      const userStore = useUserStore()
      userStore.logout()
      // Redirect to login page
      router.push('/login')
      return Promise.reject(new Error(res.message || 'Your login has expired. Please log in again.'))
    }

    // 其他错误统一处理
    ElMessage.error(res.message || 'Request failed')
    return Promise.reject(new Error(res.message || 'Request failed'))
  },
  (error) => {
    console.error('响应错误:', error)

    // 处理网络错误
    if (error.message?.includes('timeout')) {
      ElMessage.error('Request timeout. Please try again later.')
    } else if (error.message?.includes('Network Error')) {
      ElMessage.error('Network error. Please check your internet connection.')
    } else {
      ElMessage.error(error.message || 'Request failed')
    }

    return Promise.reject(error)
  }
)

// 封装请求方法
export default {
  get<T = any>(url: string, config?: AxiosRequestConfig): Promise<ApiResultWithData<T>> {
    return service.get<ApiResultWithData<T>>(url, config)
  },

  post<T = any>(url: string, data?: any, config?: AxiosRequestConfig): Promise<ApiResultWithData<T>> {
    return service.post<ApiResultWithData<T>>(url, data, config)
  },

  put<T = any>(url: string, data?: any, config?: AxiosRequestConfig): Promise<ApiResultWithData<T>> {
    return service.put<ApiResultWithData<T>>(url, data, config)
  },

  delete<T = any>(url: string, config?: AxiosRequestConfig): Promise<ApiResultWithData<T>> {
    return service.delete<ApiResultWithData<T>>(url, config)
  },

  patch<T = any>(url: string, data?: any, config?: AxiosRequestConfig): Promise<ApiResultWithData<T>> {
    return service.patch<ApiResultWithData<T>>(url, data, config)
  },
}

