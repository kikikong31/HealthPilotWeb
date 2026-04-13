<template>
  <div class="register-container">
    <!-- 左侧品牌区 -->
    <div class="brand-section">
      <div class="brand-content">
        <div class="logo">HealthSync</div>
        <h1 class="slogan">Start Your Health Journey</h1>
        <p class="subtitle">Smart Tracking · Deep Analysis · Personalized Advice</p>
      </div>
      <!-- 装饰图形 -->
      <div class="health-graphic wave-1"></div>
      <div class="health-graphic wave-2"></div>
      <div class="health-graphic circle"></div>
      <div class="health-graphic leaf"></div>
      <div class="health-graphic dna"></div>
    </div>

    <!-- 右侧表单区 -->
    <div class="form-section">
      <div class="form-header">
        <h1 class="form-title">Create Account</h1>
        <p class="form-subtitle">Just 1 minute to start smart health management</p>
      </div>

      <el-form :model="registerForm" :rules="rules" ref="registerFormRef" @submit.prevent="handleRegister">
        <!-- 用户名 -->
        <div class="form-group">
          <label class="form-label" for="username">Username</label>
          <div class="input-wrapper">
            <el-icon class="input-icon"><User /></el-icon>
            <el-form-item prop="username" style="margin: 0; width: 100%;">
              <el-input
                id="username"
                v-model="registerForm.username"
                class="form-input"
                placeholder="Enter username"
                autocomplete="username"
                :class="{ error: usernameError }"
              />
            </el-form-item>
          </div>
          <div v-if="usernameError" class="error-message show">{{ usernameError }}</div>
        </div>

        <!-- 邮箱 -->
        <div class="form-group">
          <label class="form-label" for="email">Email</label>
          <div class="input-wrapper">
            <el-icon class="input-icon"><Message /></el-icon>
            <el-form-item prop="email" style="margin: 0; width: 100%;">
              <el-input
                id="email"
                v-model="registerForm.email"
                class="form-input"
                placeholder="Enter your email"
                autocomplete="email"
                :class="{ error: emailError }"
              />
            </el-form-item>
          </div>
          <div v-if="emailError" class="error-message show">{{ emailError }}</div>
        </div>

        <!-- 密码 -->
        <div class="form-group">
          <label class="form-label" for="password">Password</label>
          <div class="input-wrapper">
            <el-icon class="input-icon"><Lock /></el-icon>
            <el-form-item prop="password" style="margin: 0; width: 100%;">
              <el-input
                id="password"
                v-model="registerForm.password"
                :type="showPassword ? 'text' : 'password'"
                class="form-input password-input"
                placeholder="Set your password"
                autocomplete="new-password"
                :class="{ error: passwordError }"
                @input="updatePasswordStrength"
              />
            </el-form-item>
            <button
              type="button"
              class="password-toggle"
              @click="showPassword = !showPassword"
            >
              <el-icon><View v-if="!showPassword" /><Hide v-else /></el-icon>
            </button>
          </div>

          <!-- 密码要求提示 -->
          <div class="password-requirements">
            <div class="requirement" :class="{ met: passwordRequirements.length }">
              <span class="requirement-icon">{{ passwordRequirements.length ? '✓' : '○' }}</span>
              <span>At least 8 characters</span>
            </div>
            <div class="requirement" :class="{ met: passwordRequirements.uppercase }">
              <span class="requirement-icon">{{ passwordRequirements.uppercase ? '✓' : '○' }}</span>
              <span>Include uppercase letter</span>
            </div>
            <div class="requirement" :class="{ met: passwordRequirements.number }">
              <span class="requirement-icon">{{ passwordRequirements.number ? '✓' : '○' }}</span>
              <span>Include number</span>
            </div>
          </div>

          <!-- 密码强度指示器 -->
          <div class="password-strength">
            <div class="strength-bars">
              <div class="strength-bar" :class="strengthClass.bar1"></div>
              <div class="strength-bar" :class="strengthClass.bar2"></div>
              <div class="strength-bar" :class="strengthClass.bar3"></div>
            </div>
            <div class="strength-text">Password strength: {{ strengthText }}</div>
          </div>

          <div v-if="passwordError" class="error-message show">{{ passwordError }}</div>
        </div>

        <!-- 确认密码 -->
        <div class="form-group">
          <label class="form-label" for="confirmPassword">Confirm Password</label>
          <div class="input-wrapper">
            <el-icon class="input-icon"><Lock /></el-icon>
            <el-form-item prop="confirmPassword" style="margin: 0; width: 100%;">
              <el-input
                id="confirmPassword"
                v-model="registerForm.confirmPassword"
                :type="showConfirmPassword ? 'text' : 'password'"
                class="form-input password-input"
                placeholder="Enter password again"
                autocomplete="new-password"
                :class="{ error: confirmPasswordError }"
              />
            </el-form-item>
            <button
              type="button"
              class="password-toggle"
              @click="showConfirmPassword = !showConfirmPassword"
            >
              <el-icon><View v-if="!showConfirmPassword" /><Hide v-else /></el-icon>
            </button>
          </div>
          <div v-if="confirmPasswordError" class="error-message show">{{ confirmPasswordError }}</div>
        </div>

        <!-- 同意条款 -->
        <div class="agreement-section">
          <label class="checkbox-wrapper">
            <el-checkbox v-model="registerForm.agreement" />
            <span>
              I have read and agree to <el-link type="primary" :underline="false">Terms of Service</el-link> and <el-link type="primary" :underline="false">Privacy Policy</el-link>
            </span>
          </label>
          <div v-if="agreementError" class="error-message show">{{ agreementError }}</div>
        </div>

        <!-- 提交按钮 -->
        <el-form-item>
          <button type="submit" class="submit-btn" :disabled="loading">
            <span v-if="!loading">Sign Up</span>
            <span v-else class="loading"></span>
          </button>
        </el-form-item>
      </el-form>

      <div class="form-footer">
        Already have an account? <el-link type="primary" @click="goToLogin" :underline="false">Sign In</el-link>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, type FormInstance, type FormRules } from 'element-plus'
import { User, Message, Lock, View, Hide } from '@element-plus/icons-vue'
import { registerApi } from '@/api/user'
import type { RegisterForm } from '@/types/user'

const router = useRouter()
const registerFormRef = ref<FormInstance>()
const loading = ref(false)
const showPassword = ref(false)
const showConfirmPassword = ref(false)
const usernameError = ref('')
const emailError = ref('')
const passwordError = ref('')
const confirmPasswordError = ref('')
const agreementError = ref('')

const registerForm = reactive<RegisterForm>({
  username: '',
  email: '',
  password: '',
  confirmPassword: '',
  agreement: false,
})

// 密码要求状态
const passwordRequirements = reactive({
  length: false,
  uppercase: false,
  number: false,
})

// 密码强度
const passwordStrength = ref(0)
const strengthText = computed(() => {
  if (registerForm.password.length === 0) return 'Not set'
  if (passwordStrength.value <= 2) return 'Weak'
  if (passwordStrength.value <= 4) return 'Medium'
  return 'Strong'
})

const strengthClass = computed(() => {
  const classes = { bar1: '', bar2: '', bar3: '' }
  if (registerForm.password.length === 0) return classes
  
  if (passwordStrength.value <= 2) {
    classes.bar1 = 'weak'
  } else if (passwordStrength.value <= 4) {
    classes.bar1 = 'medium'
    classes.bar2 = 'medium'
  } else {
    classes.bar1 = 'strong'
    classes.bar2 = 'strong'
    classes.bar3 = 'strong'
  }
  return classes
})

// 检查密码强度
const checkPasswordStrength = (password: string): number => {
  let strength = 0
  if (password.length >= 8) strength++
  if (password.length >= 12) strength++
  if (/[A-Z]/.test(password)) strength++
  if (/[a-z]/.test(password)) strength++
  if (/[0-9]/.test(password)) strength++
  if (/[^A-Za-z0-9]/.test(password)) strength++
  return strength
}

// 更新密码强度和要求
const updatePasswordStrength = () => {
  const password = registerForm.password
  passwordStrength.value = checkPasswordStrength(password)
  
  passwordRequirements.length = password.length >= 8
  passwordRequirements.uppercase = /[A-Z]/.test(password)
  passwordRequirements.number = /[0-9]/.test(password)
}

// 验证函数
const validateEmail = (email: string): boolean => {
  const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  return re.test(email)
}

const validateUsername = (username: string): boolean => {
  return username.length >= 3 && username.length <= 20
}

const validatePassword = (password: string): boolean => {
  return password.length >= 8 &&
         /[A-Z]/.test(password) &&
         /[0-9]/.test(password)
}

const validateConfirmPassword = (rule: any, value: string, callback: any) => {
  if (value !== registerForm.password) {
    callback(new Error('Passwords do not match'))
  } else {
    callback()
  }
}

const rules: FormRules = {
  username: [
    { required: true, message: 'Please enter username', trigger: 'blur' },
    {
      validator: (rule, value, callback) => {
        if (value && !validateUsername(value)) {
          callback(new Error('Username must be 3-20 characters'))
        } else {
          callback()
        }
      },
      trigger: 'blur',
    },
  ],
  email: [
    { required: true, message: 'Please enter email', trigger: 'blur' },
    {
      validator: (rule, value, callback) => {
        if (value && !validateEmail(value)) {
          callback(new Error('Please enter a valid email'))
        } else {
          callback()
        }
      },
      trigger: 'blur',
    },
  ],
  password: [
    { required: true, message: 'Please set password', trigger: 'blur' },
    {
      validator: (rule, value, callback) => {
        if (value && !validatePassword(value)) {
          callback(new Error('Password must be at least 8 characters with uppercase and number'))
        } else {
          callback()
        }
      },
      trigger: 'blur',
    },
  ],
  confirmPassword: [
    { required: true, message: 'Please enter password again', trigger: 'blur' },
    { validator: validateConfirmPassword, trigger: 'blur' },
  ],
}

const handleRegister = async () => {
  if (!registerFormRef.value) return

  // 清除之前的错误
  usernameError.value = ''
  emailError.value = ''
  passwordError.value = ''
  confirmPasswordError.value = ''
  agreementError.value = ''

  try {
    await registerFormRef.value.validate()
  } catch {
    // 验证失败，直接返回
    return
  }

  // 验证同意条款
  if (!registerForm.agreement) {
    agreementError.value = 'Please read and agree to Terms of Service and Privacy Policy'
    return
  }

  // 再次验证
  if (!validateUsername(registerForm.username)) {
    usernameError.value = 'Username must be 3-20 characters'
    return
  }
  if (!validateEmail(registerForm.email)) {
    emailError.value = 'Please enter a valid email'
    return
  }
  if (!validatePassword(registerForm.password)) {
    passwordError.value = 'Password must be at least 8 characters with uppercase and number'
    return
  }
  if (registerForm.confirmPassword !== registerForm.password) {
    confirmPasswordError.value = 'Passwords do not match'
    return
  }

  loading.value = true

  try {
    // 调用注册接口
    await registerApi({
      userName: registerForm.username,
      email: registerForm.email,
      password: registerForm.password,
    })

    ElMessage.success('Registration successful! Please sign in')
    loading.value = false
    router.push('/login')
  } catch (error: any) {
    loading.value = false
    // 错误信息已经在 request.ts 中统一处理并显示
    console.error('注册失败:', error)
  }
}

const goToLogin = () => {
  router.push('/login')
}

// 设置页面背景
onMounted(() => {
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
.register-container {
  width: 100%;
  max-width: 1200px;
  height: 100vh;
  max-height: 900px;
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
  background: linear-gradient(135deg, #E8F5F3 0%, #D4EAE8 100%);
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
  color: #4ECDC4;
  margin-bottom: 20px;
  letter-spacing: -0.5px;
}

.slogan {
  font-size: 28px;
  font-weight: 600;
  color: #2C3E50;
  margin-bottom: 12px;
  line-height: 1.4;
}

.subtitle {
  font-size: 16px;
  color: #7F8C8D;
  line-height: 1.6;
}

/* 装饰图形 */
.health-graphic {
  position: absolute;
  opacity: 0.3;
}

.wave-1 {
  width: 300px;
  height: 150px;
  bottom: 20%;
  left: -50px;
  border: 3px solid #4ECDC4;
  border-radius: 150px 150px 0 0;
  border-bottom: none;
}

.wave-2 {
  width: 250px;
  height: 125px;
  bottom: 25%;
  left: 20px;
  border: 2px solid #6DD5CD;
  border-radius: 125px 125px 0 0;
  border-bottom: none;
}

.circle {
  width: 80px;
  height: 80px;
  border: 3px solid #4ECDC4;
  border-radius: 50%;
  position: absolute;
  top: 15%;
  right: 15%;
}

.leaf {
  width: 60px;
  height: 60px;
  border: 2px solid #6DD5CD;
  border-radius: 50% 0 50% 0;
  position: absolute;
  top: 60%;
  right: 25%;
  transform: rotate(45deg);
}

.dna {
  width: 4px;
  height: 120px;
  background: linear-gradient(180deg, #4ECDC4 0%, #6DD5CD 50%, #4ECDC4 100%);
  position: absolute;
  top: 30%;
  right: 40%;
  transform: rotate(45deg);
}

.dna::before {
  content: '';
  position: absolute;
  width: 4px;
  height: 120px;
  background: linear-gradient(180deg, #6DD5CD 0%, #4ECDC4 50%, #6DD5CD 100%);
  transform: translateX(20px);
}

/* 右侧表单区 */
.form-section {
  flex: 1;
  padding: 60px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  overflow-y: auto;
}

.form-header {
  margin-bottom: 32px;
}

.form-title {
  font-size: 32px;
  font-weight: 700;
  color: #2C3E50;
  margin-bottom: 8px;
}

.form-subtitle {
  font-size: 16px;
  color: #7F8C8D;
}

.form-group {
  margin-bottom: 20px;
}

.form-label {
  display: block;
  font-size: 14px;
  font-weight: 600;
  color: #2C3E50;
  margin-bottom: 8px;
}

.input-wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.input-icon {
  position: absolute;
  left: 14px;
  z-index: 2;
  color: #95A5A6;
  font-size: 18px;
  pointer-events: none;
}

:deep(.form-input .el-input__wrapper) {
  box-shadow: none !important;
  padding: 0 !important;
  border: 2px solid #E0E0E0;
  border-radius: 10px;
  transition: all 0.3s ease;
}

:deep(.form-input .el-input__wrapper:hover) {
  border-color: #4ECDC4;
}

:deep(.form-input .el-input__wrapper.is-focus) {
  border-color: #4ECDC4 !important;
  box-shadow: 0 0 0 3px rgba(78, 205, 196, 0.1) !important;
}

:deep(.form-input.error .el-input__wrapper) {
  border-color: #E74C3C !important;
}

:deep(.form-input .el-input__inner) {
  padding: 14px 14px 14px 44px !important;
  font-size: 15px;
  height: auto;
  line-height: 1.5;
}

:deep(.form-input.password-input .el-input__inner) {
  padding-right: 48px !important;
}

.password-toggle {
  position: absolute;
  right: 14px;
  background: none;
  border: none;
  cursor: pointer;
  color: #95A5A6;
  font-size: 16px;
  padding: 4px;
  transition: color 0.3s;
  z-index: 1;
  display: flex;
  align-items: center;
  justify-content: center;
}

.password-toggle:hover {
  color: #4ECDC4;
}

/* 密码要求提示 */
.password-requirements {
  margin-top: 8px;
  padding: 12px;
  background: #F8F9FA;
  border-radius: 8px;
}

.requirement {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 12px;
  color: #7F8C8D;
  margin-bottom: 4px;
}

.requirement:last-child {
  margin-bottom: 0;
}

.requirement.met {
  color: #27AE60;
}

.requirement-icon {
  font-size: 14px;
}

/* 密码强度指示器 */
.password-strength {
  margin-top: 8px;
}

.strength-bars {
  display: flex;
  gap: 4px;
  margin-top: 6px;
}

.strength-bar {
  flex: 1;
  height: 4px;
  background: #E0E0E0;
  border-radius: 2px;
  transition: background 0.3s ease;
}

.strength-bar.weak {
  background: #E74C3C;
}

.strength-bar.medium {
  background: #F39C12;
}

.strength-bar.strong {
  background: #27AE60;
}

.strength-text {
  font-size: 12px;
  color: #7F8C8D;
  margin-top: 4px;
}

/* 同意条款 */
.agreement-section {
  margin-bottom: 24px;
}

.checkbox-wrapper {
  display: flex;
  align-items: flex-start;
  gap: 10px;
  cursor: pointer;
}

.checkbox-wrapper span {
  font-size: 14px;
  color: #7F8C8D;
  line-height: 1.5;
  cursor: pointer;
}

.checkbox-wrapper :deep(.el-link) {
  color: #4ECDC4;
  text-decoration: none;
  font-weight: 500;
}

.checkbox-wrapper :deep(.el-link:hover) {
  color: #3DBDB5;
}

.submit-btn {
  width: 100%;
  padding: 16px;
  font-size: 18px;
  font-weight: 600;
  color: white;
  background: linear-gradient(135deg, #4ECDC4 0%, #44B3AB 100%);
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
  color: #7F8C8D;
}

.form-footer :deep(.el-link) {
  color: #4ECDC4;
  text-decoration: none;
  font-weight: 600;
  transition: color 0.3s;
}

.form-footer :deep(.el-link:hover) {
  color: #3DBDB5;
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
  color: #E74C3C;
  font-size: 13px;
  margin-top: 6px;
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

  .register-container {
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
    font-size: 26px;
  }

  :deep(.form-input .el-input__inner) {
    padding: 12px 12px 12px 40px !important;
    font-size: 14px;
  }

  .submit-btn {
    padding: 14px;
    font-size: 16px;
  }
}
</style>
