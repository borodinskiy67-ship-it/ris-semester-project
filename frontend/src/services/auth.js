import { ref } from 'vue'
import { apiRequest } from '../api/http.js'

export const currentUser = ref(null)

export const login = async (email, password) => {
  currentUser.value = await apiRequest('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password })
  })
  return currentUser.value
}

export const getCurrentUser = async () => {
  try {
    currentUser.value = await apiRequest('/api/auth/me')
    return currentUser.value
  } catch (error) {
    currentUser.value = null
    throw error
  }
}

export const logout = async () => {
  await apiRequest('/api/auth/logout', { method: 'POST' })
  currentUser.value = null
}
