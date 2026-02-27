import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import MainLayout from '../components/MainLayout.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', redirect: '/login' },
    { path: '/login', component: () => import('../views/LoginView.vue') },
    { path: '/register', component: () => import('../views/RegisterView.vue') },
    {
      path: '/app',
      component: MainLayout,
      meta: { requiresAuth: true },
      children: [
        { path: '', redirect: '/it01' },
        { path: '/it01', component: () => import('../views/IT01View.vue') },
        { path: '/it02', component: () => import('../views/IT02View.vue') }, 
        { path: '/it03', component: () => import('../views/IT03View.vue') }, 
        { path: '/it04', component: () => import('../views/IT04View.vue') }, 
        { path: '/it05', component: () => import('../views/IT05View.vue') }, 
        { path: '/it06', component: () => import('../views/IT06View.vue') }, 
        { path: '/it07', component: () => import('../views/IT07View.vue') }, 
        { path: '/it08', component: () => import('../views/IT08View.vue') }, 
        { path: '/it09', component: () => import('../views/IT09View.vue') }, 
        { path: '/it10', component: () => import('../views/IT10View.vue') }, 
      ]
    }
  ]
})

// Navigation Guard (ตามสไตล์ Dev ธนาคารที่ต้องเน้น Security)
router.beforeEach((to) => {
  const authStore = useAuthStore()
  if (to.meta.requiresAuth && !authStore.token) {
    return '/login'
  }
})

export default router