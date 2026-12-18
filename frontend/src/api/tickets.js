
import { mockGetTickets, mockCreateTicket } from './mockTickets.js'
import { apiRequest } from '../services/api.js'

// false — используем настоящий ASP.NET Core API
const USE_MOCK = false

export async function getTickets() {
  if (USE_MOCK) {
    const result = await mockGetTickets()

    if (!result.ok) {
      throw new Error(result.data?.message || `Ошибка ${result.status}`)
    }

    return result.data
  }

  return apiRequest('/api/downtime-requests')
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const result = await mockCreateTicket(body)

    if (!result.ok) {
      const error = new Error(
        result.data?.message || `Ошибка ${result.status}`,
      )
      error.status = result.status
      throw error
    }

    return result.data
  }

  return apiRequest('/api/downtime-requests', {
    method: 'POST',
    body: JSON.stringify(body),
  })
}
