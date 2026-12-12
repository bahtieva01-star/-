INSERT INTO pumps (name, description) VALUES
('Насос участка А', 'Основной насос участка А'),
('Насос участка Б', 'Резервный насос участка Б');

INSERT INTO users (full_name, role) VALUES
('Иванов Иван Иванович', 'Диспетчер'),
('Петров Петр Петрович', 'Механик');

INSERT INTO downtime_requests
(number, title, description, pump_id, status,
 created_at, created_by_user_id, assignee_user_id)
VALUES
('З-0001', 'Насос участка А не запускается',
 'Насос не запускается после включения оборудования',
 1, 'New', CURRENT_TIMESTAMP - INTERVAL '3 days', 1, NULL),

('З-0002', 'Повышенная вибрация насоса',
 'Во время работы насоса появилась повышенная вибрация',
 2, 'InProgress', CURRENT_TIMESTAMP - INTERVAL '2 days', 1, 2),

('З-0003', 'Утечка в насосном соединении',
 'Обнаружена утечка в области соединительного узла',
 1, 'Closed', CURRENT_TIMESTAMP - INTERVAL '1 day', 2, 2),

('З-0004', 'Проверка резервного насоса',
 'Требуется проверить работоспособность резервного оборудования',
 2, 'Cancelled', CURRENT_TIMESTAMP, 2, NULL);