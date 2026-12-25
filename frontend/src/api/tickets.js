import { apiRequest } from './http.js'

export const getTickets = () => apiRequest('/api/tickets')
export const getTicket = (id) => apiRequest(`/api/tickets/${id}`)
export const createTicket = (body) => apiRequest('/api/tickets', { method: 'POST', body: JSON.stringify(body) })
export const assignTicket = (id, assigneeUserId) => apiRequest(`/api/tickets/${id}/assignee`, {
  method: 'PATCH', body: JSON.stringify({ assigneeUserId })
})
export const updateTicketStatus = (id, status) => apiRequest(`/api/tickets/${id}/status`, {
  method: 'PATCH', body: JSON.stringify({ status })
})
export const getExecutors = () => apiRequest('/api/users/executors')
