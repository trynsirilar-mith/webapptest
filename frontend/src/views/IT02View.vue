<template>
  <div class="card shadow-sm border-0 text-center py-5">
    <div class="card-body">
      <h1 class="display-4 text-success">ยินดีต้อนรับ!</h1>
      <p class="lead text-muted">คุณเข้าสู่ระบบสำเร็จในฐานะ: <strong>{{ authStore.username }}</strong></p>
      <hr class="my-4 mx-auto" style="width: 200px;">
    </div>
  </div>
</template>

<script setup>
import { useAuthStore } from '../stores/auth'
const authStore = useAuthStore()
</script>