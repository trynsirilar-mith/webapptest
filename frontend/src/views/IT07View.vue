<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-4 fw-bold text-start">IT 07-1</div>

    <div class="row mb-4 align-items-center">
      <label class="col-auto form-label fw-bold">รหัสสินค้า</label>
      <div class="col-md-7">
        <input 
          v-model="inputCode" 
          @input="formatInput"
          type="text" 
          class="form-control" 
          placeholder="XXXXX-XXXXX-XXXXX-XXXXX-XXXXX-XXXXX"
          maxlength="35"
        >
      </div>
      <div class="col-auto">
        <button class="btn btn-primary px-4" @click="addProduct" :disabled="inputCode.length < 35">Add</button>
      </div>
    </div>

    <div class="table-responsive">
      <table class="table table-bordered text-center align-middle">
        <thead class="table-info">
          <tr>
            <th width="80">ID</th>
            <th>รหัสสินค้า (Product Code)</th>
            <th width="100">QR</th>
            <th width="100">ลบ</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="p in products" :key="p.id">
            <td>{{ p.id }}</td>
            <td class="text-start font-monospace px-3">{{ p.code }}</td>
            <td>
              <button class="btn btn-success btn-sm w-100" @click="openQRModal(p.code)">QR</button>
            </td>
            <td>
              <button class="btn btn-danger btn-sm w-100" @click="confirmDelete(p)">ลบ</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-if="showQRModal" class="modal fade show d-block" style="background: rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content text-center p-4">
          <div class="modal-body">
            <canvas ref="qrCanvas"></canvas>
            <p class="mt-3 text-muted">{{ currentQRData }}</p>
            <button class="btn btn-primary px-4 mt-3" @click="showQRModal = false">Close</button>
          </div>
        </div>
      </div>
    </div>

    <div v-if="showDeleteModal" class="modal fade show d-block" style="background: rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content text-center p-4">
          <div class="modal-body">
            <p class="fs-6">ต้องการลบข้อมูล รหัสสินค้า <br><b>{{ targetProduct?.code }}</b> หรือไม่ ?</p>
            <div class="mt-4">
              <button class="btn btn-primary me-2 px-4" @click="deleteProduct">ตกลง</button>
              <button class="btn btn-danger px-4" @click="showDeleteModal = false">ยกเลิก</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, nextTick } from 'vue'
import axios from 'axios'
import QRCode from 'qrcode'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()
const products = ref([])
const inputCode = ref('')
const showQRModal = ref(false)
const showDeleteModal = ref(false)
const targetProduct = ref(null)
const currentQRData = ref('')
const qrCanvas = ref(null)

// ฟอร์แมต XXXXX-XXXXX-XXXXX-XXXXX-XXXXX-XXXXX (30 หลัก)
const formatInput = () => {
  let val = inputCode.value.replace(/[^A-Z0-9]/gi, '').toUpperCase() 
  const parts = val.match(/.{1,5}/g)
  inputCode.value = parts ? parts.join('-').substring(0, 35) : val
}

const fetchProducts = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/ProductQRs`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  products.value = res.data
}

const addProduct = async () => {
  try {
    await axios.post(`${import.meta.env.VITE_API_URL}/ProductQRs`, { code: inputCode.value }, {
      headers: { Authorization: `Bearer ${authStore.token}` }
    })
    inputCode.value = ''
    fetchProducts()
  } catch (error) {
    alert(error.response?.data?.message || 'เกิดข้อผิดพลาด') // 
  }
}

const openQRModal = async (code) => {
  currentQRData.value = code
  showQRModal.value = true
  await nextTick()
  if (qrCanvas.value) {
    QRCode.toCanvas(qrCanvas.value, code, { width: 250 }, (error) => {
      if (error) console.error(error)
    })
  }
}

const confirmDelete = (p) => {
  targetProduct.value = p
  showDeleteModal.value = true
}

const deleteProduct = async () => {
  await axios.delete(`${import.meta.env.VITE_API_URL}/ProductQRs/${targetProduct.value.id}`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  showDeleteModal.value = false
  fetchProducts()
}

onMounted(fetchProducts)
</script>