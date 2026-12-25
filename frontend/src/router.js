import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './views/LoginView.vue'
import { getCurrentUser } from './services/auth.js'

const routes = [
  { path: '/', component: TicketList, meta: { requiresAuth: true } },
  { path: '/new', component: TicketNew, meta: { requiresAuth: true, roles: ['Принимающий'] } },
  { path: '/login', component: Login, meta: { guestOnly: true } }
]

const router = createRouter({ history: createWebHistory(), routes })
router.beforeEach(async (to) => {
  let user = null
  try { user = await getCurrentUser() } catch { /* not authenticated */ }
  if (to.meta.requiresAuth && !user) return { path: '/login', query: { redirect: to.fullPath } }
  if (to.meta.guestOnly && user) return '/'
  if (to.meta.roles && user && !to.meta.roles.includes(user.role)) return '/'
  return true
})

export default router
