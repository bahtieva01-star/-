
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login as loginUser } from '../services/authService'

const router = useRouter()

const username = ref('')
const password = ref('')
const errorMessage = ref('')
const loading = ref(false)

async function login() {
  errorMessage.value = ''
  loading.value = true

  try {
    await loginUser(username.value, password.value)
    await router.push('/')
  } catch (error) {
    errorMessage.value = error.message || 'Не удалось войти в систему'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="page">
    <h1>Вход в систему</h1>
    <p>Введи логин и пароль для доступа к системе учёта заявок.</p>

    <form @submit.prevent="login">
      <label for="username">Логин</label>
      <input
        id="username"
        v-model="username"
        type="text"
        placeholder="Введи логин"
        autocomplete="username"
        required
      />

      <label for="password">Пароль</label>
      <input
        id="password"
        v-model="password"
        type="password"
        placeholder="Введи пароль"
        autocomplete="current-password"
        required
      />

      <p v-if="errorMessage" class="error">
        {{ errorMessage }}
      </p>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Вход...' : 'Войти' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.page {
  max-width: 500px;
  margin: 0 auto;
  padding: 32px 20px;
}

h1 {
  color: #183153;
}

p {
  color: #586579;
}

form {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin-top: 24px;
}

label {
  font-weight: 600;
  margin-top: 8px;
}

input {
  padding: 11px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font: inherit;
}

button {
  margin-top: 12px;
  padding: 12px;
  border: none;
  border-radius: 6px;
  background: #183153;
  color: white;
  font: inherit;
  cursor: pointer;
}

button:disabled {
  opacity: 0.6;
  cursor: wait;
}

.error {
  color: #c62828;
}
</style>
