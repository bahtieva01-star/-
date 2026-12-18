-- ЛР9. Создание структуры базы данных

DROP TABLE IF EXISTS downtime_requests;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS pumps;

CREATE TABLE pumps (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    role VARCHAR(50) NOT NULL
);

CREATE TABLE downtime_requests (
    id SERIAL PRIMARY KEY,
    number VARCHAR(20) NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL,
    description VARCHAR(500) NOT NULL,
    pump_id INTEGER NOT NULL REFERENCES pumps(id),
    status VARCHAR(20) NOT NULL
        CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INTEGER NOT NULL REFERENCES users(id),
    assignee_user_id INTEGER REFERENCES users(id)
);

-- Индекс для поиска заявок по статусу
CREATE INDEX downtime_requests_status_idx
ON downtime_requests(status);

-- Индекс для поиска заявок по насосу
CREATE INDEX downtime_requests_pump_id_idx
ON downtime_requests(pump_id);