<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-4 fw-bold">IT 08</div>

    <div v-if="!showAddForm">
      <button class="btn btn-success mb-4 px-4" @click="showAddForm = true">เพิ่มข้อสอบ</button>

      <div v-for="(exam, index) in exams" :key="exam.id" class="card mb-4 shadow-sm border-0 bg-light p-3">
        <div class="d-flex justify-content-between align-items-start">
          <div>
            <h5 class="fw-bold">{{ exam.orderNumber }}. {{ exam.questionText }}</h5>
            <div class="ms-3 mt-3">
              <div class="form-check mb-2">
                <input class="form-check-input" type="radio" :name="'exam-'+exam.id" :id="'c1-'+exam.id">
                <label class="form-check-label" :for="'c1-'+exam.id">{{ exam.choice1 }}</label>
              </div>
              <div class="form-check mb-2">
                <input class="form-check-input" type="radio" :name="'exam-'+exam.id" :id="'c2-'+exam.id">
                <label class="form-check-label" :for="'c2-'+exam.id">{{ exam.choice2 }}</label>
              </div>
              <div class="form-check mb-2">
                <input class="form-check-input" type="radio" :name="'exam-'+exam.id" :id="'c3-'+exam.id">
                <label class="form-check-label" :for="'c3-'+exam.id">{{ exam.choice3 }}</label>
              </div>
              <div class="form-check mb-2">
                <input class="form-check-input" type="radio" :name="'exam-'+exam.id" :id="'c4-'+exam.id">
                <label class="form-check-label" :for="'c4-'+exam.id">{{ exam.choice4 }}</label>
              </div>
            </div>
          </div>
          <button class="btn btn-danger btn-sm px-3" @click="deleteExam(exam.id)">ลบ</button>
        </div>
      </div>
      <div v-if="exams.length === 0" class="text-center text-muted py-5">ยังไม่มีข้อสอบในระบบ</div>
    </div>

    <div v-else class="card p-4 shadow-sm border-0 mx-auto" style="max-width: 800px;">
      <h5 class="mb-4 text-center">เพิ่มข้อสอบ (IT 08-2)</h5>
      <div class="mb-3 row">
        <label class="col-sm-2 col-form-label">คำถาม</label>
        <div class="col-sm-10"><input v-model="form.questionText" class="form-control" type="text"></div>
      </div>
      <div class="mb-3 row">
        <label class="col-sm-2 col-form-label">คำตอบ 1</label>
        <div class="col-sm-10"><input v-model="form.choice1" class="form-control" type="text"></div>
      </div>
      <div class="mb-3 row">
        <label class="col-sm-2 col-form-label">คำตอบ 2</label>
        <div class="col-sm-10"><input v-model="form.choice2" class="form-control" type="text"></div>
      </div>
      <div class="mb-3 row">
        <label class="col-sm-2 col-form-label">คำตอบ 3</label>
        <div class="col-sm-10"><input v-model="form.choice3" class="form-control" type="text"></div>
      </div>
      <div class="mb-3 row">
        <label class="col-sm-2 col-form-label">คำตอบ 4</label>
        <div class="col-sm-10"><input v-model="form.choice4" class="form-control" type="text"></div>
      </div>
      <div class="mb-3 row">
        <label class="col-sm-2 col-form-label text-success fw-bold">เฉลยข้อที่</label>
        <div class="col-sm-4">
            <select v-model="form.correctAnswer" class="form-select border-success">
            <option value="1">คำตอบ 1</option>
            <option value="2">คำตอบ 2</option>
            <option value="3">คำตอบ 3</option>
            <option value="4">คำตอบ 4</option>
            </select>
        </div>
        </div>

      <div class="text-center mt-4">
        <button class="btn btn-primary px-5 me-2" @click="saveExam">บันทึก</button>
        <button class="btn btn-danger px-5" @click="showAddForm = false">ยกเลิก</button>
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
const showAddForm = ref(false)
const form = ref({ questionText: '', choice1: '', choice2: '', choice3: '', choice4: '',correctAnswer: 1 })

const fetchExams = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/Exams`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  exams.value = res.data
}

const saveExam = async () => {
  if (!form.value.questionText) return alert('กรุณากรอกคำถาม')
  await axios.post(`${import.meta.env.VITE_API_URL}/Exams`, form.value, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  showAddForm.value = false
  form.value = { questionText: '', choice1: '', choice2: '', choice3: '', choice4: '' }
  fetchExams()
}

const deleteExam = async (id) => {
  if (!confirm('ยืนยันการลบข้อสอบ?')) return
  await axios.delete(`${import.meta.env.VITE_API_URL}/Exams/${id}`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  fetchExams()
}

onMounted(fetchExams)
</script>