import { ref } from 'vue'
import { defineStore } from 'pinia'
import axios from 'axios'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || '')
  const username = ref(localStorage.getItem('username') || '')

  const login = async (credentials) => {
    try {
      const res = await axios.post(`${import.meta.env.VITE_API_URL}/Auth/login`, credentials)
      token.value = res.data.token
      username.value = res.data.username
      
      localStorage.setItem('token', token.value)
      localStorage.setItem('username', username.value)
      
      return { success: true }
    }  catch (error) {
      const errorMsg = error.response?.data?.message || 'ล็อกอินล้มเหลว (เชื่อมต่อเซิร์ฟเวอร์ไม่ได้)'
      
      alert(errorMsg) 
      
      return { success: false, message: errorMsg }
    }
  }

  const logout = () => {
    token.value = ''
    username.value = ''
    localStorage.removeItem('token')
    localStorage.removeItem('username')
  }

  return { token, username, login, logout }
})