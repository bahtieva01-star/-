
-- ЛР9. Тестовые данные системы учёта заявок
-- Пароли пользователей представлены хешами PasswordHasher.
-- Перед запуском должна быть создана структура из schema.sql.

-- 1. Роли
INSERT INTO roles (id, code) VALUES
(1, 'Диспетчер'),
(2, 'Механик');

-- 2. Статусы
INSERT INTO statuses (id, code) VALUES
(1, 'New'),
(2, 'InProgress'),
(3, 'Closed'),
(4, 'Cancelled');

-- 3. Насосное оборудование
INSERT INTO pumps (id, name, description) VALUES
(1, 'Насос участка А', 'Основной насос участка А'),
(2, 'Насос участка Б', 'Резервный насос участка Б');

-- 4. Пользователи
-- Поля входа: username (логин) и password_hash (хеш, не открытый пароль).
INSERT INTO users
(id, full_name, role_id, username, password_hash)
VALUES
(
    1,
    'Иванов Иван Иванович',
    1,
    'dispatcher',
    'AQAAAAIAAYagAAAAEO66WsulgC8Ou5l98QHiFSqlAIh9uDAttIhX5URxfXNztthBU/mfdoBiIfQrHgjhPw=='
),
(
    2,
    'Петров Петр Петрович',
    2,
    'mechanic',
    'AQAAAAIAAYagAAAAEHOXlKDuVKSVU8+2PaQMqdOjapcXsQkQniR4dAZne7OKiOR7LK3k3llSCGkB6vw08w=='
);

-- 5. Заявки
INSERT INTO downtime_requests
(number, title, description, pump_id, status_id,
 created_at, created_by_user_id, assignee_user_id)
VALUES
(
    'З-0001',
    'Насос участка А не запускается',
    'Насос не запускается после включения оборудования',
    1, 1,
    CURRENT_TIMESTAMP - INTERVAL '3 days',
    1, NULL
),
(
    'З-0002',
    'Повышенная вибрация насоса',
    'Во время работы насоса появилась повышенная вибрация',
    2, 2,
    CURRENT_TIMESTAMP - INTERVAL '2 days',
    1, 2
),
(
    'З-0003',
    'Утечка в насосном соединении',
    'Обнаружена утечка в области соединительного узла',
    1, 3,
    CURRENT_TIMESTAMP - INTERVAL '1 day',
    2, 2
),
(
    'З-0004',
    'Проверка резервного насоса',
    'Требуется проверить работоспособность резервного оборудования',
    2, 4,
    CURRENT_TIMESTAMP,
    2, NULL
);

-- Синхронизация последовательностей после явного задания ID
SELECT setval(pg_get_serial_sequence('roles', 'id'),
              (SELECT MAX(id) FROM roles));
SELECT setval(pg_get_serial_sequence('statuses', 'id'),
              (SELECT MAX(id) FROM statuses));
SELECT setval(pg_get_serial_sequence('pumps', 'id'),
              (SELECT MAX(id) FROM pumps));
SELECT setval(pg_get_serial_sequence('users', 'id'),
              (SELECT MAX(id) FROM users));
