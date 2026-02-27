<template>
  <div class="d-flex" id="wrapper">
    <div class="bg-dark border-right text-white" id="sidebar-wrapper" style="min-width: 250px; min-height: 100vh;">
      <div class="sidebar-heading p-4 fs-4 border-bottom">WebApp Test</div>
      <div class="list-group list-group-flush">
        <RouterLink v-for="i in 10" :key="i" 
          :to="'/it' + String(i).padStart(2, '0')" 
          class="list-group-item list-group-item-action bg-dark text-white border-secondary p-3"
          active-class="bg-success">
          IT {{ String(i).padStart(2, '0') }}
        </RouterLink>
      </div>
    </div>

    <div id="page-content-wrapper" class="w-100 bg-light">
      <nav class="navbar navbar-expand-lg navbar-light bg-white border-bottom shadow-sm p-3">
        <div class="container-fluid">
          <span class="navbar-text">ยินดีต้อนรับ, {{ authStore.username }}</span>
          <button class="btn btn-outline-danger btn-sm" @click="handleLogout">ออกจากระบบ</button>
        </div>
      </nav>

      <div class="container-fluid p-4">
        <RouterView />
      </div>
    </div>
  </div>
</template>

<script setup>
import { useAuthStore } from '../stores/auth'
import { useRouter } from 'vue-router'

const authStore = useAuthStore()
const router = useRouter()

const handleLogout = () => {
  authStore.logout()
  router.push('/login')
}
</script>

<style scoped>
.list-group-item:hover {
  background-color: #343a40 !important;
  color: #28a745 !important;
}
</style>