-- 1. Фильтр и сортировка: новые заявки сначала.
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN: выводим название оборудования вместо одного equipment_id.
SELECT t.number, t.title, e.name AS equipment_name, t.status
FROM tickets AS t
JOIN equipment AS e ON e.id = t.equipment_id
ORDER BY t.created_at DESC;

-- 3. GROUP BY: количество заявок по каждому статусу.
-- Учебный seed содержит все четыре допустимых статуса.
SELECT status, COUNT(*) AS ticket_count
FROM tickets
GROUP BY status
ORDER BY status;

-- 4. Дополнительный JOIN: автор и назначенный исполнитель.
SELECT t.number, creator.full_name AS created_by,
       assignee.full_name AS assignee, t.status
FROM tickets AS t
JOIN users AS creator ON creator.id = t.created_by_user_id
LEFT JOIN users AS assignee ON assignee.id = t.assignee_user_id
ORDER BY t.created_at DESC;

-- 5. Проверка CHECK (раскомментировать и выполнить отдельно).
-- Ожидается ошибка check constraint violation: статус Done запрещён.
-- INSERT INTO tickets
--   (number, title, description, equipment_id, status, created_by_user_id)
-- VALUES
--   ('REQ-INVALID', 'Тест неверного статуса', 'Проверка ограничения статуса', 1, 'Done', 1);

-- 6. Сквозная проверка одной заявки по ID из ответа POST /api/tickets.
-- Подставьте фактический ID, который вернул API (пример 17 — только пример).
SELECT id, number, title, status, assignee_user_id
FROM tickets
WHERE id = 17;
