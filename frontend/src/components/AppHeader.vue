<script setup>
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getCurrentUser, logout, currentUser } from '../services/auth.js'

const user = currentUser
const router = useRouter()
async function refreshUser() { try { await getCurrentUser() } catch { user.value = null } }
async function signOut() { await logout(); user.value = null; await router.push('/login') }
onMounted(refreshUser)
</script>

<template>
  <header class="app-header">
    <h1>Система учёта заявок</h1>
    <p v-if="user" class="user-info">{{ user.fullName }} · {{ user.role }}</p>
    <nav class="tabs">
      <router-link v-if="user" to="/" class="tab-btn">Список заявок</router-link>
      <router-link v-if="user?.role === 'Принимающий'" to="/new" class="tab-btn">Создать заявку</router-link>
      <router-link v-if="!user" to="/login" class="tab-btn">Вход</router-link>
      <button v-if="user" class="tab-btn" type="button" @click="signOut">Выйти</button>
    </nav>
  </header>
</template>

<style scoped>
.app-header { text-align: center; margin-bottom: 30px; }
h1 { font-size: 32px; color: #1a202c; margin-bottom: 10px; }
.user-info { color: #4a5568; margin: 0 0 18px; }
.tabs { display: flex; justify-content: center; gap: 12px; flex-wrap: wrap; }
.tab-btn { padding: 12px 20px; border: 1px solid #e2e8f0; background: white; border-radius: 10px; font-size: 15px; font-weight: 600; color: #4a5568; text-decoration: none; cursor: pointer; }
.router-link-active { background: #42b883; color: white; border-color: #42b883; }
</style>
