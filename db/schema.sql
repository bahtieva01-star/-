
-- ЛР9. Структура базы данных системы учёта заявок
-- Скрипт создаёт структуру с нуля и удаляет прежние таблицы и данные.

DROP TABLE IF EXISTS downtime_requests;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS pumps;
DROP TABLE IF EXISTS roles;
DROP TABLE IF EXISTS statuses;

-- Справочник ролей
CREATE TABLE roles (
    id SERIAL PRIMARY KEY,
    code VARCHAR(50) NOT NULL UNIQUE
);

-- Справочник статусов заявок
CREATE TABLE statuses (
    id SERIAL PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE
);

-- Насосное оборудование
CREATE TABLE pumps (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT
);

-- Пользователи системы
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    role_id INTEGER NOT NULL REFERENCES roles(id) ON DELETE RESTRICT,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash TEXT NOT NULL
);

-- Заявки на устранение простоев
CREATE TABLE downtime_requests (
    id SERIAL PRIMARY KEY,
    number VARCHAR(20) NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL,
    description VARCHAR(500) NOT NULL,
    pump_id INTEGER NOT NULL REFERENCES pumps(id) ON DELETE RESTRICT,
    status_id INTEGER NOT NULL REFERENCES statuses(id) ON DELETE RESTRICT,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    assignee_user_id INTEGER REFERENCES users(id) ON DELETE RESTRICT
);

-- Индексы (как в миграциях EF)
CREATE INDEX "IX_users_role_id"
    ON users(role_id);

CREATE INDEX downtime_requests_status_id_idx
    ON downtime_requests(status_id);

CREATE INDEX downtime_requests_pump_id_idx
    ON downtime_requests(pump_id);

CREATE INDEX downtime_requests_created_by_user_id_idx
    ON downtime_requests(created_by_user_id);

CREATE INDEX downtime_requests_assignee_user_id_idx
    ON downtime_requests(assignee_user_id);
