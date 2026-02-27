<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-3 fw-bold">IT 04-1</div>
    
    <div class="card p-4 shadow-sm border-0">
      <form @submit.prevent="handleSave">
        <div class="row g-3">
          <div class="col-md-6">
            <label class="form-label">First Name</label>
            <input v-model="form.firstName" type="text" class="form-control" required>
          </div>
          <div class="col-md-6">
            <label class="form-label">Last Name</label>
            <input v-model="form.lastName" type="text" class="form-control" required>
          </div>

          <div class="col-md-6">
            <label class="form-label">Email</label>
            <input v-model="form.email" type="email" class="form-control" 
              :class="{'is-invalid': errors.email}" required>
            <div class="invalid-feedback">Please provide a valid Email</div>
          </div>
          <div class="col-md-6">
            <label class="form-label">Phone</label>
            <input v-model="form.phone" type="text" class="form-control" 
              :class="{'is-invalid': errors.phone}" placeholder="08xxxxxxxx" required>
            <div class="invalid-feedback">Please provide a valid Phone</div>
          </div>

          <div class="col-md-6">
            <label class="form-label">Profile</label>
            <div class="input-group">
              <input type="file" class="form-control" ref="fileInput" @change="onFileChange" accept="image/*" required>
              <button class="btn btn-outline-secondary" type="button">Browse</button>
            </div>
          </div>

          <div class="col-md-6">
            <label class="form-label">Birth Day</label>
            <input v-model="form.birthDay" type="date" class="form-control" required>
          </div>

          <div class="col-md-6">
            <label class="form-label">Occupation</label>
            <select v-model="form.occupation" class="form-select" required>
              <option value="">-- Select --</option>
              <option v-for="occ in occupations" :key="occ" :value="occ">{{ occ }}</option>
            </select>
          </div>

          <div class="col-md-6 d-flex align-items-end">
            <div class="mb-2">
              <label class="form-label me-3">Sex:</label>
              <div class="form-check form-check-inline">
                <input class="form-check-input" type="radio" v-model="form.sex" value="Male" id="male">
                <label class="form-check-label" for="male">Male</label>
              </div>
              <div class="form-check form-check-inline">
                <input class="form-check-input" type="radio" v-model="form.sex" value="Female" id="female">
                <label class="form-check-label" for="female">Female</label>
              </div>
            </div>
          </div>
        </div>

        <div class="mt-4 d-flex gap-2">
          <button type="submit" class="btn btn-success px-5">Save</button>
          <button type="button" class="btn btn-secondary px-5" @click="handleClear">Clear</button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import axios from 'axios'
import { useAuthStore } from '../stores/auth'
const fileInput = ref(null)

const authStore = useAuthStore()
const occupations = ['Developer', 'Banker', 'Engineer', 'Doctor'] 

const form = ref({
  firstName: '', lastName: '', email: '', phone: '',
  profileBase64: '', birthDay: '', occupation: '', sex: 'Male'
})

const errors = ref({ email: false, phone: false })

const onFileChange = (e) => {
  const file = e.target.files[0]
  if (file) {
    const reader = new FileReader()
    reader.onload = (f) => { form.value.profileBase64 = f.target.result }
    reader.readAsDataURL(file)
  }
}

const handleSave = async () => {
  errors.value.email = !/^\S+@\S+\.\S+$/.test(form.value.email)
  errors.value.phone = !/^\d{10}$/.test(form.value.phone)

  if (errors.value.email || errors.value.phone) return

  try {
    const res = await axios.post(`${import.meta.env.VITE_API_URL}/Profiles`, form.value, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    
    alert(`save data success! (Generated ID: ${res.data.id})`)
    handleClear() 
  } catch (err) {
    alert('Failed to save data')
  }
}

const handleClear = () => {
  form.value = { 
    firstName: '', lastName: '', email: '', phone: '',
    profileBase64: '', birthDay: '', occupation: '', sex: 'Male' 
  }
  errors.value = { email: false, phone: false }

  if (fileInput.value) {
    fileInput.value.value = '' 
  }
  }
</script>