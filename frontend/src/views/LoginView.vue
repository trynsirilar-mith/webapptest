<template>
  <div class="container mt-5">
    <div class="row justify-content-center">
      <div class="col-md-5">
        <div class="card shadow-sm">
          <div class="card-header bg-success text-white text-center">
            <h4 class="mb-0">IT 02-1</h4>
          </div>
          <div class="card-body p-4">
            
            <form @submit.prevent="handleLogin">
              <div class="mb-3 row align-items-center">
                <label class="col-sm-3 col-form-label text-end">User</label>
                <div class="col-sm-9">
                  <input type="text" class="form-control" v-model="form.username" required>
                </div>
              </div>

              <div class="mb-4 row align-items-center">
                <label class="col-sm-3 col-form-label text-end">Password</label>
                <div class="col-sm-9">
                  <input type="password" class="form-control" v-model="form.password" required>
                </div>
              </div>

              <div v-if="errorMessage" class="alert alert-danger p-2 text-center" role="alert">
                {{ errorMessage }}
              </div>

              <div class="text-center">
                <button type="submit" class="btn btn-light border px-4 mb-3">ลงชื่อเข้าใช้งาน</button>
                <br>
                <RouterLink to="/register" class="text-primary text-decoration-none">สมัครสมาชิก</RouterLink>
              </div>
            </form>

          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const authStore = useAuthStore()

const form = ref({
  username: '',
  password: ''
})
const errorMessage = ref('')

const handleLogin = async () => {
  errorMessage.value = '' 
  const result = await authStore.login(form.value) 
  
  if (result.success) {
    router.push('/app')
  } else {
    errorMessage.value = result.message 
  }
}
</script>

<style scoped>
.btn-light {
  background-color: #f8f9fa;
  border-color: #ced4da;
  border-radius: 4px;
}
</style>