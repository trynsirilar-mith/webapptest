<template>
  <div class="container-fluid mt-2">
    <div class="bg-success text-white p-2 d-flex justify-content-between align-items-center mb-3">
      <span class="fw-bold">IT 01-1</span>
      <button class="btn btn-primary btn-sm px-4" @click="openAddModal">ADD</button>
    </div>

    <div class="table-responsive">
      <table class="table table-bordered text-center align-middle">
        <thead class="table-info"> <tr>
            <th width="50">ลำดับ</th>
            <th>ชื่อ-นามสกุล</th>
            <th>อายุ</th>
            <th>วันเกิด</th>
            <th>ที่อยู่</th>
            <th width="100">จัดการ</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(item, index) in persons" :key="item.id">
            <td>{{ index + 1 }}</td>
            <td>{{ item.firstName }} {{ item.lastName }}</td>
            <td>{{ calculateAge(item.birthDate) }} ปี</td>
            <td>{{ formatDate(item.birthDate) }}</td>
            <td class="text-start">{{ item.address }}</td>
            <td>
              <button class="btn btn-primary btn-sm w-100" @click="openViewModal(item.id)">View</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-if="showModal" class="modal fade show d-block" style="background: rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-lg">
        <div class="modal-content">
          <div class="modal-header bg-success text-white py-1">
            <h6 class="modal-title">{{ isViewMode ? 'IT 01-3' : 'IT 01-2' }}</h6>
          </div>
          <div class="modal-body p-4">
            <div class="row mb-3">
              <label class="col-sm-2 col-form-label">ชื่อ - สกุล</label>
              <div class="col-sm-5">
                <input v-model="form.firstName" :readonly="isViewMode" type="text" class="form-control">
              </div>
              <div class="col-sm-5">
                <input v-model="form.lastName" :readonly="isViewMode" type="text" class="form-control">
              </div>
            </div>

            <div class="row mb-3">
                <label class="col-sm-2 col-form-label">วันเกิด</label>
                <div class="col-sm-4">
                    <input 
                    v-model="form.birthDate" 
                    :readonly="isViewMode" 
                    type="date" 
                    class="form-control" 
                    @change="updateAge"
                    >
                </div>
                </div>

            <div class="row mb-3">
              <label class="col-sm-2 col-form-label">อายุ</label>
              <div class="col-sm-2">
                <div class="form-control bg-light">{{ computedAge }} ปี</div>
              </div>
            </div>

            <div class="row mb-3">
              <label class="col-sm-2 col-form-label">ที่อยู่</label>
              <div class="col-sm-10">
                <textarea v-model="form.address" :readonly="isViewMode" class="form-control" rows="3"></textarea>
              </div>
            </div>

            <div class="text-end mt-4">
              <template v-if="!isViewMode">
                <button class="btn btn-primary me-2 px-4" @click="savePerson">บันทึก</button>
                <button class="btn btn-danger px-4" @click="closeModal">ยกเลิก</button>
              </template>
              <template v-else>
                <button class="btn btn-danger px-4" @click="closeModal">ปิด</button>
              </template>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useAuthStore } from '../stores/auth'
import axios from 'axios'

const authStore = useAuthStore()
const persons = ref([])
const showModal = ref(false)
const isViewMode = ref(false)
const computedAge = ref(0)

const form = ref({
  firstName: '',
  lastName: '',
  address: '',
  birthDate: ''
})

const calculateAge = (dateStr) => {
  if (!dateStr) return 0
  const birthYear = new Date(dateStr).getFullYear()
  const currentYear = new Date().getFullYear()
  return currentYear - birthYear
}

const updateAge = () => {
  computedAge.value = calculateAge(form.value.birthDate)
}

const fetchPersons = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/Persons`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  persons.value = res.data
}

const savePerson = async () => {
  await axios.post(`${import.meta.env.VITE_API_URL}/Persons`, form.value, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  closeModal()
  fetchPersons()
}

const openAddModal = () => {
  isViewMode.value = false
  form.value = { firstName: '', lastName: '', address: '', birthDate: '' }
  computedAge.value = 0
  showModal.value = true
}

const openViewModal = async (id) => {
  try {
    const res = await axios.get(`${import.meta.env.VITE_API_URL}/Persons/${id}`, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    
    const data = res.data
    
    if (data.birthDate) {
      data.birthDate = data.birthDate.split('T')[0] 
    }
    
    form.value = data
    computedAge.value = calculateAge(form.value.birthDate)
    isViewMode.value = true
    showModal.value = true
  } catch (error) {
    alert('ไม่พบข้อมูลพนักงานท่านนี้')
  }
}

const closeModal = () => { showModal.value = false }
const formatDate = (d) => new Date(d).toLocaleDateString('th-TH')

onMounted(fetchPersons)
</script>