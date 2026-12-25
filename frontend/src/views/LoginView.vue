<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { login } from '../services/auth.js'

const email = ref('receiver@ris.local')
const password = ref('')
const error = ref('')
const busy = ref(false)
const route = useRoute()
const router = useRouter()

async function submit() {
  error.value = ''
  busy.value = true
  try {
    await login(email.value, password.value)
    await router.replace(typeof route.query.redirect === 'string' ? route.query.redirect : '/')
  } catch (e) {
    error.value = e.status === 401 ? 'Неверный логин или пароль.' : 'Не удалось выполнить вход. Проверьте соединение с сервером.'
  } finally { busy.value = false }
}
</script>

<template>
  <section class="content-card">
    <h2>Вход в систему</h2>
    <p v-if="error" class="error-text" role="alert">{{ error }}</p>
    <form @submit.prevent="submit" class="modern-form">
      <div class="form-group">
        <label for="email">Логин (email)</label>
        <input id="email" v-model.trim="email" type="email" autocomplete="username" required placeholder="Введите email" />
      </div>
      <div class="form-group">
        <label for="password">Пароль</label>
        <input id="password" v-model="password" type="password" autocomplete="current-password" required placeholder="Введите пароль" />
      </div>
      <button type="submit" class="btn-primary" :disabled="busy">{{ busy ? 'Входим…' : 'Войти' }}</button>
    </form>
  </section>
</template>

<style scoped>
.content-card { background: white; padding: 35px; border-radius: 16px; box-shadow: 0 10px 25px rgba(0,0,0,.05); border: 1px solid #edf2f7; }
h2 { margin: 0 0 25px; font-size: 24px; color: #2d3748; text-align: center; }
.modern-form { max-width: 500px; margin: 0 auto; }
.form-group { margin-bottom: 20px; display: flex; flex-direction: column; }
label { margin-bottom: 8px; font-weight: 600; font-size: 14px; color: #4a5568; }
input { padding: 14px; border: 1px solid #cbd5e0; border-radius: 10px; font-size: 15px; font-family: inherit; background: #f8fafc; }
.btn-primary { padding: 14px 24px; background: #42b883; color: white; border: 0; border-radius: 10px; font-size: 16px; font-weight: 600; cursor: pointer; width: 100%; }
.btn-primary:disabled { opacity: .6; cursor: wait; }
.error-text { color: #c53030; text-align: center; }
</style>
