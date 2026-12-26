-- Учебные данные. Пароли представлены хешами ASP.NET Core Identity V3 (PBKDF2-HMAC-SHA512).
INSERT INTO user_roles(code, name) VALUES
 ('Принимающий', 'Принимающий'),
 ('Исполнитель', 'Исполнитель'),
 ('Guest', 'Гость');

INSERT INTO ticket_statuses(code, name) VALUES
 ('New', 'Новая'),
 ('InProgress', 'В работе'),
 ('Closed', 'Закрыта'),
 ('Cancelled', 'Отменена');

INSERT INTO users (id, full_name, email, login, role, password_hash) VALUES
 (1, 'Иванов Иван Иванович', 'receiver@example.local', 'receiver', 'Принимающий', 'AQAAAAIAAYagAAAAEAABAgMEBQYHCAkKCwwNDg/J6/Pex39R/XDx4cSsYpojg6fPmis4TbsNHE13oKl3dw=='),
 (2, 'Петров Пётр Сергеевич', 'executor@example.local', 'executor', 'Исполнитель', 'AQAAAAIAAYagAAAAEBAREhMUFRYXGBkaGxwdHh83nZ1Kimla1md7OfqrRxgC8NVyX9XefDAHWOdxJAyN9w==');

INSERT INTO equipment (id, name, inventory_number, location) VALUES
 (1, 'Монитор Dell', 'MON-001', 'Кабинет 201'),
 (2, 'Проектор Epson', 'PRJ-002', 'Актовый зал'),
 (3, 'Системный блок Lenovo', 'PC-003', 'Кабинет 105');

INSERT INTO tickets
 (id, number, title, description, equipment_id, status, created_at, created_by_user_id, assignee_user_id)
VALUES
 (1, 'REQ-2026-001', 'Не включается монитор', 'При включении нет изображения на экране', 1, 'New', CURRENT_TIMESTAMP - INTERVAL '3 days', 1, NULL),
 (2, 'REQ-2026-002', 'Не работает проектор', 'Проектор включается, но не выводит изображение', 2, 'InProgress', CURRENT_TIMESTAMP - INTERVAL '2 days', 1, 2),
 (3, 'REQ-2026-003', 'Шумит системный блок', 'Во время работы слышен сильный шум вентилятора', 3, 'Closed', CURRENT_TIMESTAMP - INTERVAL '5 days', 1, 2);

SELECT setval(pg_get_serial_sequence('users', 'id'), (SELECT MAX(id) FROM users));
SELECT setval(pg_get_serial_sequence('equipment', 'id'), (SELECT MAX(id) FROM equipment));
SELECT setval(pg_get_serial_sequence('tickets', 'id'), (SELECT MAX(id) FROM tickets));

-- Учебные учётные данные: receiver / Demo-Receiver-2026!; executor / Demo-Executor-2026!,
 (4, 'REQ-2026-004', 'Дублирующая заявка на принтер', 'Заявка отменена по запросу пользователя', 3, 'Cancelled', CURRENT_TIMESTAMP - INTERVAL '1 day', 1, NULL);
