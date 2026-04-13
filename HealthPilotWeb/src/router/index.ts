import { createRouter, createWebHistory } from 'vue-router'
import { useUserStore } from '@/stores/user'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: '/dashboard',
    },
    {
      path: '/login',
      name: 'Login',
      component: () => import('@/views/LoginView.vue'),
      meta: { requiresAuth: false },
    },
    {
      path: '/register',
      name: 'Register',
      component: () => import('@/views/RegisterView.vue'),
      meta: { requiresAuth: false },
    },
    {
      path: '/',
      component: () => import('@/components/common/LayoutView.vue'),
      children: [
        {
          path: 'dashboard',
          name: 'Dashboard',
          component: () => import('@/views/DashboardView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'profile',
          name: 'Profile',
          component: () => import('@/views/ProfileView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'health-data',
          name: 'HealthData',
          component: () => import('@/views/HealthDataView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'health-analysis',
          name: 'HealthAnalysis',
          component: () => import('@/views/HealthAnalysisView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'health-advice',
          name: 'HealthAdvice',
          component: () => import('@/views/HealthAdviceView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'scl90',
          name: 'SCL90List',
          component: () => import('@/views/SCL90ListView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'scl90/intro',
          name: 'SCL90Intro',
          component: () => import('@/views/SCL90IntroView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'scl90/test',
          name: 'SCL90Test',
          component: () => import('@/views/SCL90TestView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'scl90/result/:id',
          name: 'SCL90Result',
          component: () => import('@/views/SCL90ResultView.vue'),
          meta: { requiresAuth: true },
        },
      ],
    },
  ],
})

// 路由守卫
router.beforeEach((to, from, next) => {
  const userStore = useUserStore()

  // 初始化用户信息
  if (!userStore.isLoggedIn) {
    userStore.initUserInfo()
  }

  if (to.meta.requiresAuth && !userStore.isLoggedIn) {
    next('/login')
  } else if ((to.path === '/login' || to.path === '/register') && userStore.isLoggedIn) {
    next('/dashboard')
  } else {
    next()
  }
})

export default router
