<template>
  <div class="login-container">
    <!-- 左侧品牌区 -->
    <div class="brand-section">
      <div class="brand-content">
        <div class="logo">HealthSync</div>
        <h1 class="slogan">Visualize Your Health Data</h1>
        <p class="subtitle">Smart Tracking · Deep Analysis · Personalized Advice</p>
      </div>
      <!-- 装饰图形 -->
      <div class="health-graphic wave-1"></div>
      <div class="health-graphic wave-2"></div>
      <div class="health-graphic circle"></div>
      <div class="health-graphic leaf"></div>
    </div>

    <!-- 右侧表单区 -->
    <div class="form-section">
      <div class="form-header">
        <h1 class="form-title">Welcome Back</h1>
        <p class="form-subtitle">Sign in to your account to continue your health journey</p>
      </div>

      <el-form :model="loginForm" :rules="rules" ref="loginFormRef" @submit.prevent="handleLogin">
        <!-- 邮箱输入 -->
        <div class="form-group">
          <label class="form-label" for="email">Email / Username</label>
          <div class="input-wrapper">
            <el-icon class="input-icon"><Message /></el-icon>
            <el-form-item prop="email" style="margin: 0; width: 100%">
              <el-input
                id="email"
                v-model="loginForm.email"
                class="form-input"
                placeholder="Enter your email"
                autocomplete="email"
                :class="{ error: emailError }"
              />
            </el-form-item>
          </div>
          <div v-if="emailError" class="error-message show">{{ emailError }}</div>
        </div>

        <!-- 密码输入 -->
        <div class="form-group">
          <label class="form-label" for="password">Password</label>
          <div class="input-wrapper">
            <el-icon class="input-icon"><Lock /></el-icon>
            <el-form-item prop="password" style="margin: 0; width: 100%">
              <el-input
                id="password"
                v-model="loginForm.password"
                :type="showPassword ? 'text' : 'password'"
                class="form-input password-input"
                placeholder="Enter your password"
                autocomplete="current-password"
                :class="{ error: passwordError }"
              />
            </el-form-item>
            <button type="button" class="password-toggle" @click="showPassword = !showPassword">
              <el-icon><View v-if="!showPassword" /><Hide v-else /></el-icon>
            </button>
          </div>
          <div v-if="passwordError" class="error-message show">{{ passwordError }}</div>
        </div>

        <!-- 记住我 & 忘记密码 -->
        <div class="form-options">
          <label class="remember-me">
            <el-checkbox v-model="loginForm.rememberMe" />
            <span>Remember me</span>
          </label>
          <el-link type="primary" class="forgot-password" :underline="false">Forgot password?</el-link>
        </div>

        <!-- 登录按钮 -->
        <el-form-item>
          <button type="submit" class="submit-btn" :disabled="loading">
            <span v-if="!loading">Sign In</span>
            <span v-else class="loading"></span>
          </button>
        </el-form-item>
      </el-form>

      <div class="form-footer">
        Don't have an account? <el-link type="primary" @click="goToRegister" :underline="false"
          >Sign Up</el-link
        >
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, type FormInstance, type FormRules } from 'element-plus'
import { Message, Lock, View, Hide } from '@element-plus/icons-vue'
import { useUserStore } from '@/stores/user'
import { loginApi } from '@/api/user'
import type { LoginForm, UserInfo } from '@/types/user'

const router = useRouter()
const userStore = useUserStore()
const loginFormRef = ref<FormInstance>()
const loading = ref(false)
const showPassword = ref(false)
const emailError = ref('')
const passwordError = ref('')

const loginForm = reactive<LoginForm>({
  email: '',
  password: '',
  rememberMe: false,
})

// 密码验证
const validatePassword = (password: string): boolean => {
  return password.length >= 6
}

const rules: FormRules = {
  email: [
    { required: true, message: 'Please enter email or username', trigger: 'blur' },
    { min: 6, message: 'At least 2 characters required', trigger: 'blur' },
  ],
  password: [
    { required: true, message: 'Please enter password', trigger: 'blur' },
    { min: 6, message: 'Password must be at least 6 characters', trigger: 'blur' },
  ],
}

const handleLogin = async () => {
  if (!loginFormRef.value) return

  // 清除之前的错误
  emailError.value = ''
  passwordError.value = ''

  try {
    await loginFormRef.value.validate()
  } catch {
    // 验证失败，直接返回
    return
  }

  if (!validatePassword(loginForm.password)) {
    passwordError.value = 'Password must be at least 6 characters'
    return
  }

  loading.value = true

  // 如果选择了记住我，保存邮箱
  if (loginForm.rememberMe) {
    localStorage.setItem('rememberedEmail', loginForm.email)
  } else {
    localStorage.removeItem('rememberedEmail')
  }

  try {
    // 调用登录接口
    // 注意：后端需要 userName 和 passWord，这里使用 email 作为 userName
    const response = await loginApi({
      userName: loginForm.email, // 使用邮箱作为用户名
      passWord: loginForm.password,
    })

    // 登录成功，获取 token
    const token = response.data || ''
    if (!token) {
      ElMessage.error('Login failed, token not received')
      loading.value = false
      return
    }

    // 先保存 token
    userStore.token = token
    userStore.isLoggedIn = true
    localStorage.setItem('token', token)

    // 获取完整的用户信息
    try {
      await userStore.fetchUserInfo()
      ElMessage.success('Login successful!')
      loading.value = false
      router.push('/dashboard')
    } catch (error) {
      // 如果获取用户信息失败，使用临时信息
      const user = {
        id: loginForm.email,
        username: loginForm.email.split('@')[0],
        email: loginForm.email,
      } as UserInfo
      userStore.login(user, token)
      ElMessage.success('Login successful!')
      loading.value = false
      router.push('/dashboard')
    }
  } catch (error: any) {
    loading.value = false
    // 错误信息已经在 request.ts 中统一处理并显示
    console.error('登录失败:', error)
  }
}

const goToRegister = () => {
  router.push('/register')
}

// 从本地存储恢复记住的邮箱
onMounted(() => {
  const rememberedEmail = localStorage.getItem('rememberedEmail')
  if (rememberedEmail) {
    loginForm.email = rememberedEmail
    loginForm.rememberMe = true
  }

  // 设置页面背景
  document.body.style.backgroundColor = '#f5f5f5'
  document.body.style.display = 'flex'
  document.body.style.alignItems = 'center'
  document.body.style.justifyContent = 'center'
  document.body.style.minHeight = '100vh'
})

onUnmounted(() => {
  // 恢复默认样式
  document.body.style.backgroundColor = ''
  document.body.style.display = ''
  document.body.style.alignItems = ''
  document.body.style.justifyContent = ''
  document.body.style.minHeight = ''
})
</script>

<style scoped>
.login-container {
  width: 100%;
  max-width: 1200px;
  height: 100vh;
  max-height: 800px;
  display: flex;
  background: white;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.1);
  overflow: hidden;
  margin: 0 auto;
  position: relative;
}

/* 左侧品牌区 */
.brand-section {
  flex: 1;
  background: linear-gradient(135deg, #e8f5f3 0%, #d4eae8 100%);
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  padding: 60px;
  position: relative;
  overflow: hidden;
}

.brand-section::before {
  content: '';
  position: absolute;
  top: -50%;
  left: -50%;
  width: 200%;
  height: 200%;
  background: radial-gradient(circle, rgba(78, 205, 196, 0.1) 0%, transparent 70%);
  animation: rotate 20s linear infinite;
}

@keyframes rotate {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}

.brand-content {
  position: relative;
  z-index: 1;
  text-align: center;
}

.logo {
  font-size: 48px;
  font-weight: 700;
  color: #4ecdc4;
  margin-bottom: 20px;
  letter-spacing: -0.5px;
}

.slogan {
  font-size: 28px;
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 12px;
  line-height: 1.4;
}

.subtitle {
  font-size: 16px;
  color: #7f8c8d;
  line-height: 1.6;
}

/* 抽象健康图形装饰 */
.health-graphic {
  position: absolute;
  opacity: 0.3;
}

.wave-1 {
  width: 300px;
  height: 150px;
  bottom: 20%;
  left: -50px;
  border: 3px solid #4ecdc4;
  border-radius: 150px 150px 0 0;
  border-bottom: none;
}

.wave-2 {
  width: 250px;
  height: 125px;
  bottom: 25%;
  left: 20px;
  border: 2px solid #6dd5cd;
  border-radius: 125px 125px 0 0;
  border-bottom: none;
}

.circle {
  width: 80px;
  height: 80px;
  border: 3px solid #4ecdc4;
  border-radius: 50%;
  position: absolute;
  top: 15%;
  right: 15%;
}

.leaf {
  width: 60px;
  height: 60px;
  border: 2px solid #6dd5cd;
  border-radius: 50% 0 50% 0;
  position: absolute;
  top: 60%;
  right: 25%;
  transform: rotate(45deg);
}

/* 右侧表单区 */
.form-section {
  flex: 1;
  padding: 60px;
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.form-header {
  margin-bottom: 40px;
}

.form-title {
  font-size: 32px;
  font-weight: 700;
  color: #2c3e50;
  margin-bottom: 8px;
}

.form-subtitle {
  font-size: 16px;
  color: #7f8c8d;
}

.form-group {
  margin-bottom: 24px;
}

.form-label {
  display: block;
  font-size: 14px;
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 8px;
}

.input-wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.input-icon {
  position: absolute;
  left: 16px;
  z-index: 2;
  color: #95a5a6;
  font-size: 20px;
  pointer-events: none;
}

:deep(.form-input .el-input__wrapper) {
  box-shadow: none !important;
  padding: 0 !important;
  border: 2px solid #e0e0e0;
  border-radius: 12px;
  transition: all 0.3s ease;
}

:deep(.form-input .el-input__wrapper:hover) {
  border-color: #4ecdc4;
}

:deep(.form-input .el-input__wrapper.is-focus) {
  border-color: #4ecdc4 !important;
  box-shadow: 0 0 0 3px rgba(78, 205, 196, 0.1) !important;
}

:deep(.form-input.error .el-input__wrapper) {
  border-color: #e74c3c !important;
}

:deep(.form-input .el-input__inner) {
  padding: 16px 48px 16px 48px !important;
  font-size: 16px;
  height: auto;
  line-height: 1.5;
}

:deep(.form-input.password-input .el-input__inner) {
  padding-right: 48px !important;
}

.password-toggle {
  position: absolute;
  right: 16px;
  background: none;
  border: none;
  cursor: pointer;
  color: #95a5a6;
  font-size: 18px;
  padding: 4px;
  transition: color 0.3s;
  z-index: 1;
  display: flex;
  align-items: center;
  justify-content: center;
}

.password-toggle:hover {
  color: #4ecdc4;
}

.form-options {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.remember-me {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}

.remember-me span {
  font-size: 14px;
  color: #7f8c8d;
  cursor: pointer;
}

.forgot-password {
  font-size: 14px;
  color: #4ecdc4;
  text-decoration: none;
  transition: color 0.3s;
}

.forgot-password:hover {
  color: #3dbdb5;
}

.submit-btn {
  width: 100%;
  padding: 16px;
  font-size: 18px;
  font-weight: 600;
  color: white;
  background: linear-gradient(135deg, #4ecdc4 0%, #44b3ab 100%);
  border: none;
  border-radius: 12px;
  cursor: pointer;
  transition: all 0.3s ease;
  box-shadow: 0 4px 15px rgba(78, 205, 196, 0.3);
}

.submit-btn:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(78, 205, 196, 0.4);
}

.submit-btn:active:not(:disabled) {
  transform: translateY(0);
}

.submit-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
  transform: none;
}

.form-footer {
  margin-top: 24px;
  text-align: center;
  font-size: 14px;
  color: #7f8c8d;
}

.form-footer :deep(.el-link) {
  color: #4ecdc4;
  text-decoration: none;
  font-weight: 600;
  transition: color 0.3s;
}

.form-footer :deep(.el-link:hover) {
  color: #3dbdb5;
}

/* 加载动画 */
.loading {
  display: inline-block;
  width: 20px;
  height: 20px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-radius: 50%;
  border-top-color: white;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

/* 错误提示 */
.error-message {
  color: #e74c3c;
  font-size: 14px;
  margin-top: 8px;
  display: none;
}

.error-message.show {
  display: block;
}

/* 响应式设计 */
@media (max-width: 900px) {
  .brand-section {
    display: none;
  }

  .form-section {
    flex: 1;
    padding: 40px;
  }

  .login-container {
    height: auto;
    min-height: 100vh;
    max-height: none;
  }
}

@media (max-width: 480px) {
  .form-section {
    padding: 24px;
  }

  .form-title {
    font-size: 28px;
  }

  :deep(.form-input .el-input__inner) {
    padding: 14px 14px 14px 44px !important;
    font-size: 15px;
  }

  .submit-btn {
    padding: 14px;
    font-size: 16px;
  }
}
</style>

