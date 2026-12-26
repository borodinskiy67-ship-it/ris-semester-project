# Матрица требований (Requirements Traceability Matrix)

| ID | Требование | Источник | Реализация | Статус | Проверка |
|---|---|---|---|---|---|
| REQ-01 | Аутентификация и разграничение ролей (Принимающий, Исполнитель, Гость) | ТЗ / ЛР-11 | `AuthController.cs`, `DemoUserSeeder.cs`, `LoginView.vue` | Реализовано | Postman / ручной вход |
| REQ-02 | Создание заявки с валидацией полей на DTO и проверкой оборудования | ТЗ / ЛР-08 | `CreateTicketRequest.cs`, `TicketsController.cs`, `TicketService.cs` | Реализовано | `POST /api/tickets` (201 / 400) |
| REQ-03 | Просмотр списка и карточки заявки | ТЗ / ЛР-12 | `TicketsController.cs`, `TicketList.vue`, `TicketTable.vue` | Реализовано | `GET /api/tickets`, `GET /api/tickets/{id}` |
| REQ-04 | Назначение исполнителя на заявку | ТЗ / ЛР-09 | `TicketsController.cs`, `UpdateAssigneeRequest.cs` | Реализовано | `PATCH /api/tickets/{id}/assignee` |
| REQ-05 | Контроль переходов статусов (`New`, `InProgress`, `Closed`, `Cancelled`) | ТЗ / ЛР-09 | `TicketService.cs`, `UpdateStatusRequest.cs`, `db/schema.sql` | Реализовано | `PATCH /api/tickets/{id}/status` |
| REQ-06 | Начальное наполнение БД с примерами всех статусов, включая `Cancelled` | ТЗ / ЛР-09 | `db/seed.sql` | Реализовано | SQL-проверка `SELECT status` |
| REQ-07 | Контроль памяти и liveness-проверки стенда | ЛР-07 | `README.md`, `docs/reports/LAB-07.md` | Задокументировано | Проверка эндпоинтов и логов |
| REQ-08 | Шаблон конфигурации разработки без секретов | ЛР-10 | `backend/appsettings.Development.json.example` | Реализовано | Проверка репозитория |
