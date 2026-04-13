<template>
  <div class="profile-container">
    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <span>Profile Management</span>
        </div>
      </template>

      <el-form
        :model="profileForm"
        :rules="rules"
        ref="profileFormRef"
        label-width="100px"
        class="profile-form"
      >
        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Username">
              <el-input v-model="profileForm.username" disabled />
            </el-form-item>
          </el-col>

          <el-col :span="12">
            <el-form-item label="Email" prop="email">
              <el-input v-model="profileForm.email" />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Name" prop="name">
              <el-input v-model="profileForm.name" placeholder="Enter your name" />
            </el-form-item>
          </el-col>

          <el-col :span="12">
            <el-form-item label="Phone" prop="phone">
              <el-input v-model="profileForm.phone" placeholder="Enter phone number" />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Gender" prop="gender">
              <el-radio-group v-model="profileForm.gender">
                <el-radio value="male">Male</el-radio>
                <el-radio value="female">Female</el-radio>
                <el-radio value="other">Other</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-col>

          <el-col :span="12">
            <el-form-item label="Age" prop="age">
              <el-input-number
                v-model="profileForm.age"
                :min="1"
                :max="120"
                placeholder="Enter age"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="Height" prop="height">
              <el-input v-model.number="profileForm.height" placeholder="Enter height">
                <template #append>cm</template>
              </el-input>
            </el-form-item>
          </el-col>

          <el-col :span="12">
            <el-form-item label="Weight" prop="weight">
              <el-input v-model.number="profileForm.weight" placeholder="Enter weight">
                <template #append>kg</template>
              </el-input>
            </el-form-item>
          </el-col>
        </el-row>

        <el-row>
          <el-col :span="24">
            <div class="bmi-info" v-if="calculatedBMI">
              <el-alert :title="`Your BMI: ${calculatedBMI}`" :type="bmiType" show-icon>
                <template #default>
                  <p>{{ bmiDescription }}</p>
                </template>
              </el-alert>
            </div>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="handleUpdate" :loading="loading">
            Save Changes
          </el-button>
          <el-button @click="handleReset">Reset</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, type FormInstance, type FormRules } from 'element-plus'
import { useUserStore } from '@/stores/user'
import { updateUserInfoApi } from '@/api/user'

const userStore = useUserStore()
const profileFormRef = ref<FormInstance>()
const loading = ref(false)

const profileForm = reactive({
  username: '',
  email: '',
  name: '',
  phone: '',
  gender: 'male' as 'male' | 'female' | 'other',
  age: undefined as number | undefined,
  height: undefined as number | undefined,
  weight: undefined as number | undefined,
})

const rules: FormRules = {
  email: [
    { required: true, message: 'Please enter email', trigger: 'blur' },
    { type: 'email', message: 'Please enter a valid email', trigger: 'blur' },
  ],
  name: [{ required: true, message: 'Please enter name', trigger: 'blur' }],
  phone: [
    { pattern: /^1[3-9]\d{9}$/, message: 'Please enter a valid phone number', trigger: 'blur' },
  ],
  age: [{ required: true, message: 'Please enter age', trigger: 'blur' }],
  height: [
    { required: true, message: 'Please enter height', trigger: 'blur' },
    { type: 'number', min: 50, max: 250, message: 'Height range: 50-250cm', trigger: 'blur' },
  ],
  weight: [
    { required: true, message: 'Please enter weight', trigger: 'blur' },
    { type: 'number', min: 20, max: 300, message: 'Weight range: 20-300kg', trigger: 'blur' },
  ],
}

// 计算BMI
const calculatedBMI = computed(() => {
  if (profileForm.height && profileForm.weight) {
    const heightInMeters = profileForm.height / 100
    const bmi = profileForm.weight / (heightInMeters * heightInMeters)
    return bmi.toFixed(1)
  }
  return null
})

// BMI等级
const bmiType = computed(() => {
  if (!calculatedBMI.value) return 'info'
  const bmi = parseFloat(calculatedBMI.value)
  if (bmi < 18.5) return 'warning'
  if (bmi < 24) return 'success'
  if (bmi < 28) return 'warning'
  return 'danger'
})

// BMI描述
const bmiDescription = computed(() => {
  if (!calculatedBMI.value) return ''
  const bmi = parseFloat(calculatedBMI.value)
  if (bmi < 18.5) return 'Underweight, consider increasing nutrient intake'
  if (bmi < 24) return 'Normal weight, maintain a healthy lifestyle'
  if (bmi < 28) return 'Overweight, consider diet control and more exercise'
  return 'Obese, consider consulting a doctor for a weight loss plan'
})

// 初始化表单数据
const initFormData = () => {
  const userInfo = userStore.userInfo
  if (userInfo) {
    profileForm.username = userInfo.username
    profileForm.email = userInfo.email || ''
    profileForm.name = userInfo.name || ''
    profileForm.phone = userInfo.phone || ''
    profileForm.gender = userInfo.gender || 'male'
    profileForm.age = userInfo.age
    profileForm.height = userInfo.height
    profileForm.weight = userInfo.weight
  }
}

const handleUpdate = async () => {
  if (!profileFormRef.value) return

  try {
    await profileFormRef.value.validate()
    loading.value = true

    await updateUserInfoApi({
      email: profileForm.email,
      name: profileForm.name,
      phone: profileForm.phone || undefined,
      gender: profileForm.gender,
      age: profileForm.age,
      height: profileForm.height,
      weight: profileForm.weight,
    })

    userStore.updateUserInfo({
      email: profileForm.email,
      name: profileForm.name,
      phone: profileForm.phone,
      gender: profileForm.gender,
      age: profileForm.age,
      height: profileForm.height,
      weight: profileForm.weight,
    })

    ElMessage.success('Profile updated successfully!')
  } catch (err) {
    if (err !== false) ElMessage.error('Update failed, please try again later')
  } finally {
    loading.value = false
  }
}

const handleReset = () => {
  initFormData()
  ElMessage.info('Reset to saved information')
}

onMounted(() => {
  initFormData()
})
</script>

<style scoped>
.profile-container {
  max-width: 900px;
  margin: 0 auto;
}

.card-header {
  font-size: 18px;
  font-weight: bold;
}

.profile-form {
  padding: 20px;
}

.bmi-info {
  margin-bottom: 20px;
}

:deep(.el-alert__description) {
  margin-top: 8px;
}
</style>

