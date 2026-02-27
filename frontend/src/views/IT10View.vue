<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-4 fw-bold">
      {{ isSubmitted ? 'IT 10-2' : 'IT 10-1' }}
    </div>

    <div class="card shadow-sm border-0 p-4 mx-auto" style="max-width: 800px;">
      <div v-if="!isSubmitted">
        <div class="mb-4 row align-items-center">
          <label class="col-sm-2 fw-bold">ชื่อ-สกุล</label>
          <div class="col-sm-10">
            <input v-model="studentName" type="text" class="form-control" placeholder="ระบุชื่อผู้สอบ">
          </div>
        </div>

        <div v-for="exam in exams" :key="exam.id" class="mb-4">
          <h6 class="fw-bold">{{ exam.orderNumber }}. {{ exam.questionText }}</h6>
          <div class="ms-3">
            <div v-for="n in 4" :key="n" class="form-check mb-2">
              <input 
                class="form-check-input" 
                type="radio" 
                :name="'exam-'+exam.id" 
                :id="'q'+exam.id+'c'+n"
                :value="n"
                v-model="userAnswers[exam.id]"
              >
              <label class="form-check-label" :for="'q'+exam.id+'c'+n">
                {{ exam['choice' + n] }}
              </label>
            </div>
          </div>
        </div>

        <button class="btn btn-primary px-5 mt-3" @click="submitExam" :disabled="!studentName">ส่งข้อสอบ</button>
      </div>

      <div v-else class="text-start py-4">
        <div class="mb-4 row align-items-center">
          <label class="col-sm-2 fw-bold">ชื่อ-สกุล</label>
          <div class="col-sm-10">
            <div class="form-control bg-light">{{ studentName }}</div>
          </div>
        </div>

        <div v-for="exam in exams" :key="exam.id" class="mb-3 opacity-75">
          <p class="mb-1">{{ exam.orderNumber }}. {{ exam.questionText }}</p>
          <div class="ms-3">
             <i v-if="userAnswers[exam.id] === exam.correctAnswer" class="bi bi-check-circle-fill text-success"></i>
             <i v-else class="bi bi-x-circle-fill text-danger"></i>
             คำตอบที่เลือก: {{ exam['choice' + userAnswers[exam.id]] || 'ไม่ได้ตอบ' }}
          </div>
        </div>

        <div class="mt-5 border-top pt-4">
          <button class="btn btn-primary px-4 me-3" @click="resetExam">สอบอีกครั้ง</button>
          <span class="fs-5 fw-bold">คุณ {{ studentName }} สอบได้คะแนน : {{ finalScore }} / {{ exams.length }}</span>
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
const exams = ref([])
const studentName = ref('')
const userAnswers = ref({}) // เก็บคำตอบ 
const isSubmitted = ref(false)
const finalScore = ref(0)

const fetchExams = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/Exams`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  exams.value = res.data
}

const submitExam = async () => {
  // 1. คำนวณคะแนน 
  let score = 0
  exams.value.forEach(exam => {
    if (userAnswers.value[exam.id] === exam.correctAnswer) {
      score++
    }
  })
  finalScore.value = score

  // 2. บันทึกลงฐานข้อมูล 
  try {
    await axios.post(`${import.meta.env.VITE_API_URL}/ExamResults`, {
      studentName: studentName.value,
      score: score,
      totalQuestions: exams.value.length
    }, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    
    isSubmitted.value = true // สลับหน้าไป IT 10-2 
  } catch (error) {
    alert('บันทึกคะแนนไม่สำเร็จ')
  }
}

const resetExam = () => {
  // เคลียร์ข้อมูลเพื่อเริ่มสอบใหม่ 
  studentName.value = ''
  userAnswers.value = {}
  finalScore.value = 0
  isSubmitted.value = false
}

onMounted(fetchExams)
</script>