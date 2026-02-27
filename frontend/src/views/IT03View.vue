<template>
  <div class="container-fluid">
    <div class="bg-success text-white p-2 mb-3">IT 03-1</div>
    
    <div class="mb-3">
      <button class="btn btn-success me-2" :disabled="!selectedIds.length" @click="openModal('อนุมัติ')">อนุมัติ</button>
      <button class="btn btn-danger" :disabled="!selectedIds.length" @click="openModal('ไม่อนุมัติ')">ไม่อนุมัติ</button>
    </div>

    <table class="table table-bordered text-center">
      <thead class="table-primary text-white">
        <tr>
          <th width="50"><input type="checkbox" @change="selectAll($event)"></th>
          <th>รายการ</th>
          <th>จำนวนเงิน</th>
          <th>สถานะเอกสาร</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>
            <input type="checkbox" :value="item.id" v-model="selectedIds" :disabled="item.status === 'อนุมัติ'">
          </td>
          <td>{{ item.name }}</td>
          <td>{{ item.amount.toLocaleString() }}</td>
          <td :class="statusColor(item.status)">{{ item.status }}</td>
        </tr>
      </tbody>
    </table>

    <div v-if="showModal" class="modal fade show d-block" style="background: rgba(0,0,0,0.5)">
      <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header bg-primary text-white py-1">
            <h6 class="modal-title">ยืนยันการ{{ modalStatus }}</h6>
          </div>
          <div class="modal-body">
            <label class="form-label">เหตุผล :</label>
            <textarea v-model="reason" class="form-control" rows="4"></textarea>
          </div>
          <div class="modal-footer">
            <button class="btn btn-primary btn-sm" @click="submitStatus">{{ modalStatus }}</button>
            <button class="btn btn-danger btn-sm" @click="showModal = false">ยกเลิก</button>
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
const items = ref([])
const selectedIds = ref([])
const showModal = ref(false)
const modalStatus = ref('')
const reason = ref('')

const fetchItems = async () => {
  const res = await axios.get(`${import.meta.env.VITE_API_URL}/Items`, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  items.value = res.data
}

const selectAll = (e) => {
  if (e.target.checked) {
    // เลือกเฉพาะรายการที่ยังไม่ได้อนุมัติ 
    selectedIds.value = items.value.filter(i => i.status !== 'อนุมัติ').map(i => i.id)
  } else {
    selectedIds.value = []
  }
}

const openModal = (status) => {
  modalStatus.value = status
  reason.value = ''
  showModal.value = true
}

const submitStatus = async () => {
  await axios.post(`${import.meta.env.VITE_API_URL}/Items/update-status`, {
    ids: selectedIds.value,
    status: modalStatus.value,
    reason: reason.value
  }, {
    headers: { Authorization: `Bearer ${authStore.token}` }
  })
  showModal.value = false
  selectedIds.value = []
  fetchItems()
}

const statusColor = (s) => {
  if (s === 'อนุมัติ') return 'text-success fw-bold'
  if (s === 'ไม่อนุมัติ') return 'text-danger fw-bold'
  return 'text-muted'
}

onMounted(fetchItems)
</script>