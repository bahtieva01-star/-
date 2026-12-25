-- 1. Фильтрация и сортировка новых заявок
SELECT dr.number, dr.title, s.code AS status, dr.created_at
FROM downtime_requests AS dr
JOIN statuses AS s ON s.id = dr.status_id
WHERE s.code = 'New'
ORDER BY dr.created_at DESC;

-- 2. Объединение заявок с насосами и статусами
SELECT
    dr.number,
    dr.title,
    p.name AS pump_name,
    s.code AS status
FROM downtime_requests AS dr
JOIN pumps AS p ON p.id = dr.pump_id
JOIN statuses AS s ON s.id = dr.status_id
ORDER BY dr.created_at DESC;

-- 3. Подсчёт количества заявок по статусам
SELECT
    s.code AS status,
    COUNT(*) AS request_count
FROM downtime_requests AS dr
JOIN statuses AS s ON s.id = dr.status_id
GROUP BY s.code
ORDER BY s.code;
