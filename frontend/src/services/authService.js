
const API_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';

export async function login(username, password) {
    const response = await fetch(`${API_URL}/api/auth/login`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ username, password })
    });

    const data = await response.json();

    if (!response.ok) {
        throw new Error(data.message || 'Не удалось войти в систему');
    }

    sessionStorage.setItem('token', data.token);
    sessionStorage.setItem('username', data.username);
    sessionStorage.setItem('role', data.role);

    return data;
}

export function logout() {
    sessionStorage.removeItem('token');
    sessionStorage.removeItem('username');
    sessionStorage.removeItem('role');
}

export function getToken() {
    return sessionStorage.getItem('token');
}

export function getCurrentUser() {
    return {
        username: sessionStorage.getItem('username'),
        role: sessionStorage.getItem('role')
    };
}
