<template>
  <div class="container-fluid text-center mt-2">
    <div class="bg-success text-white p-2 mb-4 fw-bold text-start">IT 05</div>

    <div v-if="step === 1" class="py-5 mt-5">
      <button class="btn btn-primary btn-lg p-5 fs-1 rounded-4 shadow mb-5" @click="getQueue">
        รับบัตรคิว
      </button>
      <br>
      <button class="btn btn-secondary px-5 py-2" @click="resetQueue">ล้างคิว</button>
    </div>

    <div v-else-if="step === 2" class="py-5">
      <p class="fs-5">หมายเลขคิว</p>
      <h1 class="display-1 fw-bold mb-4">{{ currentQueue }}</h1>
      <p class="text-muted">วันที่ : {{ queueDate }} เวลา {{ queueTime }}</p>
      <button class="btn btn-primary px-5 py-2 mt-4" @click="step = 1">กลับไปหน้ารับบัตรคิว</button>
    </div>

    <div v-else-if="step === 3" class="py-5">
      <button class="btn btn-primary btn-sm px-4 mb-4">ล้างคิว</button>
      <p class="fs-5">หมายเลขคิวปัจจุบัน</p>
      <h1 class="display-1 fw-bold mb-4">00</h1>
      <button class="btn btn-primary px-5 py-2 mt-4" @click="step = 1">กลับไปหน้ารับบัตรคิว</button>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import axios from 'axios'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()
const step = ref(1)
const currentQueue = ref('')
const queueDate = ref('')
const queueTime = ref('')


const getQueue = async () => {
  try {
    const res = await axios.post(`${import.meta.env.VITE_API_URL}/Queue/generate`, {}, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    currentQueue.value = res.data.queueNumber
    queueDate.value = res.data.date
    queueTime.value = res.data.time
    step.value = 2 
  } catch (error) {
    alert('เกิดข้อผิดพลาดในการรับคิว')
  }
}

const resetQueue = async () => {
  try {
    await axios.post(`${import.meta.env.VITE_API_URL}/Queue/reset`, {}, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    step.value = 3 
  } catch (error) {
    alert('ล้างคิวไม่สำเร็จ')
  }
}
</script>

<style scoped>
.btn-primary { background-color: #5c7fbd; border-color: #5c7fbd; }
</style>