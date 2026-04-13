<template>
  <el-container class="layout-container">
    <el-header class="header">
      <div class="header-content">
        <div class="logo">
          <el-icon :size="28" class="logo-icon">
            <House />
          </el-icon>
          <span class="title">HealthPilot</span>
        </div>

        <!-- PC nav menu -->
        <el-menu
          :default-active="activeMenu"
          mode="horizontal"
          :ellipsis="false"
          @select="handleMenuSelect"
          class="header-menu pc-menu"
        >
          <el-menu-item index="/dashboard">Dashboard</el-menu-item>
          <el-menu-item index="/health-data">Health Data</el-menu-item>
          <el-menu-item index="/health-analysis">Data Analysis</el-menu-item>
          <el-menu-item index="/health-advice">Health Advice</el-menu-item>
          <el-menu-item index="/scl90">Psychological Assessment</el-menu-item>
        </el-menu>

        <!-- Mobile menu button -->
        <el-button
          class="mobile-menu-btn"
          text
          @click="drawerVisible = true"
        >
          <el-icon :size="24"><Menu /></el-icon>
        </el-button>

        <!-- PC user info -->
        <div class="user-info pc-user-info">
          <el-dropdown @command="handleCommand">
            <span class="user-dropdown">
              <el-avatar :size="32" :src="userStore.userInfo?.avatar" :icon="UserFilled" />
              <span class="username">{{ userStore.userInfo?.name || userStore.userInfo?.username || 'User' }}</span>
              <el-icon><ArrowDown /></el-icon>
            </span>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item command="profile">
                  <el-icon><User /></el-icon>
                  Profile
                </el-dropdown-item>
                <el-dropdown-item command="logout" divided>
                  <el-icon><SwitchButton /></el-icon>
                  Log Out
                </el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>

        <!-- Mobile user avatar -->
        <div class="mobile-user-avatar" @click="drawerVisible = true">
          <el-avatar :size="32" :src="userStore.userInfo?.avatar" :icon="UserFilled" />
        </div>
      </div>
    </el-header>

    <!-- Mobile drawer menu -->
    <el-drawer
      v-model="drawerVisible"
      title="Menu"
      direction="rtl"
      size="280px"
      class="mobile-drawer"
    >
      <div class="drawer-user-info">
        <el-avatar :size="48" :src="userStore.userInfo?.avatar" :icon="UserFilled" />
        <div class="drawer-username">{{ userStore.userInfo?.name || userStore.userInfo?.username || 'User' }}</div>
      </div>

      <el-menu
        :default-active="activeMenu"
        mode="vertical"
        @select="handleDrawerMenuSelect"
      >
        <el-menu-item index="/dashboard">
          <el-icon><Odometer /></el-icon>
          <span>Dashboard</span>
        </el-menu-item>
        <el-menu-item index="/health-data">
          <el-icon><DataLine /></el-icon>
          <span>Health Data</span>
        </el-menu-item>
        <el-menu-item index="/health-analysis">
          <el-icon><TrendCharts /></el-icon>
          <span>Data Analysis</span>
        </el-menu-item>
        <el-menu-item index="/health-advice">
          <el-icon><ChatLineRound /></el-icon>
          <span>Health Advice</span>
        </el-menu-item>
        <el-menu-item index="/scl90">
          <el-icon><DocumentChecked /></el-icon>
          <span>Psychological Assessment</span>
        </el-menu-item>
      </el-menu>

      <div class="drawer-actions">
        <el-button @click="handleProfile" style="width: 100%; margin-bottom: 10px">
          <el-icon><User /></el-icon>
          Profile
        </el-button>
        <el-button type="danger" @click="handleLogout" style="width: 100%">
          <el-icon><SwitchButton /></el-icon>
          Log Out
        </el-button>
      </div>
    </el-drawer>

    <el-main class="main-content">
      <router-view />
    </el-main>
  </el-container>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import {
  UserFilled,
  ArrowDown,
  Menu,
  User,
  SwitchButton,
  House,
  Odometer,
  DataLine,
  TrendCharts,
  ChatLineRound,
  DocumentChecked,
} from '@element-plus/icons-vue'
import { useUserStore } from '@/stores/user'

const router = useRouter()
const route = useRoute()
const userStore = useUserStore()

const drawerVisible = ref(false)

const activeMenu = computed(() => {
  const path = route.path
  // Handle SCL90 sub-routes
  if (path.startsWith('/scl90')) {
    return '/scl90'
  }
  return path
})

const handleMenuSelect = (index: string) => {
  router.push(index)
}

const handleDrawerMenuSelect = (index: string) => {
  router.push(index)
  drawerVisible.value = false
}

const handleProfile = () => {
  router.push('/profile')
  drawerVisible.value = false
}

const handleLogout = () => {
  ElMessageBox.confirm('Are you sure you want to log out?', 'Notice', {
    confirmButtonText: 'OK',
    cancelButtonText: 'Cancel',
    type: 'warning',
  }).then(() => {
    userStore.logout()
    ElMessage.success('Logged out successfully')
    router.push('/login')
  })
}

const handleCommand = (command: string) => {
  if (command === 'profile') {
    router.push('/profile')
  } else if (command === 'logout') {
    ElMessageBox.confirm('Are you sure you want to log out?', 'Notice', {
      confirmButtonText: 'OK',
      cancelButtonText: 'Cancel',
      type: 'warning',
    }).then(() => {
      userStore.logout()
      ElMessage.success('Logged out successfully')
      router.push('/login')
    })
  }
}
</script>

<style scoped>
.layout-container {
  min-height: 100vh;
}

.header {
  background-color: #fff;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 0;
  position: sticky;
  top: 0;
  z-index: 1000;
}

.header-content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 100%;
  padding: 0 20px;
}

.logo {
  display: flex;
  align-items: center;
  font-size: 20px;
  font-weight: bold;
  color: #409eff;
  cursor: pointer;
  flex-shrink: 0;
}

.logo-icon {
  margin-right: 8px;
}

.title {
  white-space: nowrap;
}

.header-menu {
  flex: 1;
  margin: 0 40px;
  border-bottom: none;
}

.user-info {
  display: flex;
  align-items: center;
}

.user-dropdown {
  display: flex;
  align-items: center;
  cursor: pointer;
  padding: 8px 12px;
  border-radius: 4px;
  transition: background-color 0.3s;
}

.user-dropdown:hover {
  background-color: #f5f7fa;
}

.username {
  margin: 0 8px;
  color: #333;
  white-space: nowrap;
}

.main-content {
  background-color: #f5f7fa;
  padding: 20px;
}

/* Mobile styles */
.mobile-menu-btn,
.mobile-user-avatar {
  display: none;
}

.mobile-drawer {
  display: none;
}

.drawer-user-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 20px;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 20px;
}

.drawer-username {
  margin-top: 10px;
  font-size: 16px;
  font-weight: 500;
  color: #333;
}

.drawer-actions {
  padding: 20px;
  border-top: 1px solid #ebeef5;
  margin-top: auto;
}

/* Responsive */
@media screen and (max-width: 768px) {
  .header-content {
    padding: 0 15px;
  }

  .logo {
    font-size: 18px;
  }

  .logo-icon {
    font-size: 24px !important;
  }

  .pc-menu,
  .pc-user-info {
    display: none !important;
  }

  .mobile-menu-btn,
  .mobile-user-avatar {
    display: flex;
    align-items: center;
    cursor: pointer;
  }

  .mobile-menu-btn {
    margin-right: 10px;
  }

  .main-content {
    padding: 15px;
  }
}

@media screen and (max-width: 480px) {
  .header-content {
    padding: 0 10px;
  }

  .logo {
    font-size: 16px;
  }

  .title {
    display: none;
  }

  .main-content {
    padding: 10px;
  }
}
</style>

