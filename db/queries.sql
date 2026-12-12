-- 1. Фильтрация и сортировка новых заявок
SELECT number, title, status, created_at
FROM downtime_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. Объединение заявок с таблицей насосов
SELECT
    dr.number,
    dr.title,
    p.name AS pump_name,
    dr.status
FROM downtime_requests AS dr
JOIN pumps AS p ON p.id = dr.pump_id
ORDER BY dr.created_at DESC;

-- 3. Подсчёт количества заявок по статусам
SELECT
    status,
    COUNT(*) AS request_count
FROM downtime_requests
GROUP BY status
ORDER BY status;