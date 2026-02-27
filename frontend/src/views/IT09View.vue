<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-4 fw-bold">IT 09-1</div>

    <div class="card shadow-sm border-0 mx-auto" style="max-width: 700px;">
      <div class="card-body p-4">
        <div class="d-flex align-items-center mb-3">
          <div class="avatar-circle bg-primary text-white me-3">C</div>
          <div>
            <h6 class="mb-0 fw-bold">Change can</h6>
            <small class="text-muted">16 October 2021 16:00</small>
          </div>
        </div>

        <div class="mb-4 text-center">
          <img src="https://images.unsplash.com/photo-1583511655857-d19b40a7a54e?ixlib=rb-1.2.1&auto=format&fit=crop&w=800&q=80" 
               class="img-fluid rounded" alt="Post Image">
        </div>

        <div class="d-flex align-items-center mb-4">
          <div class="avatar-circle-sm bg-primary text-white me-3">B</div>
          <div class="flex-grow-1">
            <input 
              v-model="newComment" 
              @keyup.enter="postComment" 
              type="text" 
              class="form-control rounded-pill bg-light border-0 px-4" 
              placeholder="Comment"
            >
          </div>
        </div>

        <div v-for="c in comments" :key="c.id" class="d-flex align-items-start mb-3">
          <div class="avatar-circle-sm bg-primary text-white me-3">B</div>
          <div class="bg-light p-2 px-3 rounded-4" style="min-width: 150px;">
            <div class="fw-bold small">{{ c.userName }}</div>
            <div class="text-dark">{{ c.message }}</div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()
const comments = ref([])
const newComment = ref('')

const fetchComments = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/Comments`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  comments.value = res.data
}

const postComment = async () => {
  if (!newComment.value.trim()) return
  
  try {
    await axios.post(`${import.meta.env.VITE_API_URL}/Comments`, {
      userName: 'Blend 285', // ล็อกชื่อตามโจทย์ 
      message: newComment.value
    }, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    
    newComment.value = '' // ล้างค่าหลังกด ENTER 
    fetchComments()
  } catch (error) {
    alert('ส่งคอมเมนต์ไม่สำเร็จ')
  }
}

onMounted(fetchComments)
</script>

<style scoped>
.avatar-circle {
  width: 50px;
  height: 50px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: bold;
  font-size: 1.2rem;
}
.avatar-circle-sm {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: bold;
}
.rounded-4 {
  border-radius: 1rem !important;
}
</style>