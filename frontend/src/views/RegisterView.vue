<template>
  <div class="container mt-5">
    <div class="row justify-content-center">
      <div class="col-md-5">
        <div class="card shadow-sm">
          <div class="card-header bg-success text-white text-center">
            <h4 class="mb-0">IT 02-2</h4>
          </div>
          <div class="card-body p-4">
            
            <form @submit.prevent="handleRegister">
              <div class="mb-3 row align-items-center">
                <label class="col-sm-4 col-form-label text-end">User</label>
                <div class="col-sm-8">
                  <input type="text" class="form-control" v-model="form.username" required>
                </div>
              </div>

              <div class="mb-3 row align-items-center">
                <label class="col-sm-4 col-form-label text-end">Password</label>
                <div class="col-sm-8">
                  <input type="password" class="form-control" v-model="form.password" required>
                </div>
              </div>

              <div class="mb-4 row align-items-center">
                <label class="col-sm-4 col-form-label text-end">Confirm Password</label>
                <div class="col-sm-8">
                  <input type="password" class="form-control" v-model="form.confirmPassword" required>
                </div>
              </div>

              <div v-if="errorMessage" class="alert alert-danger p-2 text-center" role="alert">
                {{ errorMessage }}
              </div>

              <div class="text-center">
                <button type="submit" class="btn btn-light border px-4">สมัครสมาชิก</button>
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
import axios from 'axios'

const router = useRouter()
const form = ref({
  username: '',
  password: '',
  confirmPassword: ''
})
const errorMessage = ref('')

const handleRegister = async () => {
  if (form.value.password !== form.value.confirmPassword) {
    errorMessage.value = 'Password และ Confirm Password ไม่ตรงกัน'
    return
  }

  try {
    await axios.post(`${import.meta.env.VITE_API_URL}/Auth/register`, form.value)
    
    alert('สมัครสมาชิกสำเร็จ! กรุณาเข้าสู่ระบบ')
    
    router.push('/login')
  } catch (error) {
    errorMessage.value = error.response?.data?.message || 'เกิดข้อผิดพลาดในการสมัครสมาชิก'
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