<script setup>
import { ref, onMounted } from 'vue'
import { getTickets, getExecutors, assignTicket, updateTicketStatus } from '../api/tickets.js'
import { currentUser, getCurrentUser } from '../services/auth.js'

const tickets = ref([])
const executors = ref([])
const loading = ref(true)
const errorMessage = ref('')
const actionMessage = ref('')
const selectedExecutor = ref({})

const isReceiver = () => currentUser.value?.role === 'Принимающий'
const isExecutor = () => currentUser.value?.role === 'Исполнитель'

async function loadTickets() {
  loading.value = true
  errorMessage.value = ''
  try {
    try { await getCurrentUser() } catch { /* router handles expired session */ }
    tickets.value = await getTickets()
    if (isReceiver()) executors.value = await getExecutors()
  } catch {
    errorMessage.value = 'Не удалось загрузить заявки. Проверьте подключение к API и вход в систему.'
  } finally {
    loading.value = false
  }
}

async function assign(item) {
  actionMessage.value = ''
  const assigneeUserId = Number(selectedExecutor.value[item.id])
  if (!assigneeUserId) return
  try {
    await assignTicket(item.id, assigneeUserId)
    actionMessage.value = `Для ${item.number} назначен исполнитель.`
    await loadTickets()
  } catch (error) {
    actionMessage.value = error.status === 403 ? 'Недостаточно прав для назначения.' : 'Не удалось назначить исполнителя.'
  }
}

async function startWork(item) {
  actionMessage.value = ''
  try {
    await updateTicketStatus(item.id, 'InProgress')
    actionMessage.value = `Статус ${item.number} изменён на «В работе».`
    await loadTickets()
  } catch (error) {
    actionMessage.value = error.status === 403 ? 'Можно менять статус только своей назначенной заявки.' : 'Не удалось изменить статус.'
  }
}

onMounted(loadTickets)
</script>

<template>
  <section class="content-card">
    <h2>Все заявки</h2>
    <p v-if="actionMessage" class="notice" role="status">{{ actionMessage }}</p>
    <div v-if="loading" class="state-msg">Загрузка...</div>
    <div v-else-if="errorMessage" class="state-msg error-text">
      {{ errorMessage }}
      <button @click="loadTickets" class="retry-btn">Повторить</button>
    </div>
    <div v-else-if="tickets.length === 0" class="state-msg">Записей пока нет</div>
    <div v-else class="table-responsive">
      <table class="styled-table">
        <thead>
          <tr>
            <th>Номер</th><th>Тема</th><th>Описание</th><th>Оборудование</th><th>Статус</th><th v-if="isReceiver() || isExecutor()">Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in tickets" :key="item.id">
            <td class="nowrap"><strong>{{ item.number }}</strong><small>id: {{ item.id }}</small></td>
            <td>{{ item.title }}</td>
            <td class="description-cell">{{ item.description }}</td>
            <td>{{ item.equipmentId }}</td>
            <td>{{ item.status === 'New' ? 'Новая' : item.status === 'InProgress' ? 'В работе' : item.status === 'Closed' ? 'Закрыта' : 'Отменена' }}</td>
            <td v-if="isReceiver()">
              <template v-if="!item.assigneeUserId">
                <select v-model="selectedExecutor[item.id]" aria-label="Исполнитель">
                  <option value="">Выбрать исполнителя</option>
                  <option v-for="executor in executors" :key="executor.id" :value="executor.id">{{ executor.fullName }}</option>
                </select>
                <button class="action-btn" @click="assign(item)" :disabled="!selectedExecutor[item.id]">Назначить</button>
              </template>
              <span v-else>Исполнитель ID {{ item.assigneeUserId }}</span>
            </td>
            <td v-else-if="isExecutor()">
              <button v-if="item.assigneeUserId === Number(currentUser?.id) && item.status === 'New'" class="action-btn" @click="startWork(item)">Взять в работу</button>
              <span v-else-if="item.assigneeUserId === Number(currentUser?.id)">Назначена мне</span>
              <span v-else>—</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>

<style scoped>
.content-card { background: white; padding: 28px; border-radius: 16px; box-shadow: 0 10px 25px rgba(0,0,0,.05); border: 1px solid #edf2f7; }
h2 { margin: 0 0 22px; text-align: center; color: #2d3748; }
.state-msg { text-align: center; padding: 36px; color: #4a5568; }
.error-text { color: #c53030; }
.notice { padding: 10px 14px; border-radius: 8px; background: #edfdf5; color: #276749; }
.retry-btn, .action-btn { padding: 8px 12px; border: 0; border-radius: 7px; cursor: pointer; background: #42b883; color: white; margin: 4px; }
.action-btn:disabled { opacity: .5; cursor: not-allowed; }
.table-responsive { overflow-x: auto; }
.styled-table { width: 100%; border-collapse: collapse; }
th, td { padding: 12px; border-bottom: 1px solid #edf2f7; text-align: left; vertical-align: top; }
th { background: #f7fafc; color: #4a5568; font-size: 13px; }
.description-cell { min-width: 180px; max-width: 260px; overflow-wrap: anywhere; }
.nowrap { white-space: nowrap; }
small { display: block; color: #718096; }
select { max-width: 170px; padding: 7px; border: 1px solid #cbd5e0; border-radius: 6px; }
</style>
