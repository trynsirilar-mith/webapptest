<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-4 fw-bold">IT 06-1</div>

    <div class="row mb-4 align-items-center">
      <label class="col-auto form-label fw-bold">รหัสสินค้า</label>
      <div class="col-md-5">
        <input 
          v-model="inputCode" 
          @input="formatInput"
          type="text" 
          class="form-control" 
          placeholder="XXXX-XXXX-XXXX-XXXX"
          maxlength="19"
        >
      </div>
      <div class="col-auto">
        <button class="btn btn-primary px-4" @click="addProduct" :disabled="inputCode.length < 19">Add</button>
      </div>
    </div>

    <div class="table-responsive">
      <table class="table table-bordered text-center align-middle">
        <thead class="table-info">
          <tr>
            <th width="80">ID</th>
            <th>รหัสสินค้า (Product Code)</th>
            <th>บาร์โค้ด (Barcode)</th>
            <th width="100">จัดการ</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="p in products" :key="p.id">
            <td>{{ p.id }}</td>
            <td class="fw-bold">{{ p.productCode }}</td>
            <td>
              <svg :id="'barcode-' + p.id"></svg>
            </td>
            <td>
              <button class="btn btn-danger btn-sm w-100" @click="confirmDelete(p)">ลบ</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-if="showModal" class="modal fade show d-block" style="background: rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content text-center p-4">
          <div class="modal-body">
            <p class="fs-5">ต้องการลบข้อมูล รหัสสินค้า {{ targetProduct?.productCode }} หรือไม่ ?</p>
            <div class="mt-4">
              <button class="btn btn-primary me-2 px-4" @click="deleteProduct">ตกลง</button>
              <button class="btn btn-danger px-4" @click="showModal = false">ยกเลิก</button>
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
import JsBarcode from 'jsbarcode'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()
const products = ref([])
const inputCode = ref('')
const showModal = ref(false)
const targetProduct = ref(null)

// จัดการ Format XXXX-XXXX-XXXX-XXXX และตัวพิมพ์ใหญ่
const formatInput = () => {
  let val = inputCode.value.replace(/[^A-Z0-9]/gi, '').toUpperCase() // เฉพาะ A-Z 0-9 
  const parts = val.match(/.{1,4}/g)
  inputCode.value = parts ? parts.join('-').substring(0, 19) : val
}

const fetchProducts = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/Products`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  products.value = res.data
  // วาดบาร์โค้ด
  await nextTick()
  products.value.forEach(p => {
    JsBarcode(`#barcode-${p.id}`, p.productCode, {
      format: "CODE39", // 
      width: 1.5,
      height: 40,
      displayValue: false
    })
  })
}

const addProduct = async () => {
  await axios.post(`${import.meta.env.VITE_API_URL}/Products`, { productCode: inputCode.value }, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  inputCode.value = ''
  fetchProducts()
}

const confirmDelete = (p) => {
  targetProduct.value = p
  showModal.value = true
}

const deleteProduct = async () => {
  await axios.delete(`${import.meta.env.VITE_API_URL}/Products/${targetProduct.value.id}`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  showModal.value = false
  fetchProducts()
}

onMounted(fetchProducts)
</script>