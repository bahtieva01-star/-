
import { getToken, logout } from './authService'

const API_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function apiRequest(path, options = {}) {
  const token = getToken()

  const headers = {
    ...options.headers,
  }

  if (options.body && !headers['Content-Type']) {
    headers['Content-Type'] = 'application/json'
  }

  if (token) {
    headers.Authorization = `Bearer ${token}`
  }

  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers,
  })

  if (response.status === 401) {
    logout()
    window.location.href = '/login'
    throw new Error('Необходимо войти в систему')
  }

  if (!response.ok) {
  const data = await response.json().catch(() => ({}))
  const error = new Error(
    data.message || `Ошибка запроса: ${response.status}`,
  )
  error.status = response.status
  throw error
}

  if (response.status === 204) {
    return null
  }

  return response.json()
}
