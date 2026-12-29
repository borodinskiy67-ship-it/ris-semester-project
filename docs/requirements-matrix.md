# Матрица требований (Requirements Traceability Matrix)

| Требование ЛР1 | Поле или сущность | Запрос | Критерий |
|---|---|---|---|
| Создание заявки (POST 201, валидация полей) | `Ticket` (`title`, `description`, `equipmentId`, `status`) | `POST /api/tickets` | HTTP 201 с `id` и `number`, `status = New`; при невалидных данных или неизвестном `equipmentId` — HTTP 400 |
| Назначение исполнителя | `Ticket` (`assigneeUserId`, `assignee_user_id`) | `PATCH /api/tickets/{id}/assignee` | HTTP 200, поле `assignee_user_id` обновлено в БД; для несуществующей заявки — HTTP 404 |
| Перевод заявки в работу | `Ticket` (`status`) | `PATCH /api/tickets/{id}/status` | HTTP 200, статус изменён на `InProgress`; при недопустимом переходе — HTTP 409 |

## Сводка реализации и проверки

| ID | Требование | Источник | Реализация | Статус | Проверка |
|---|---|---|---|---|---|
| REQ-01 | Аутентификация и разграничение ролей (Принимающий, Исполнитель, Гость) | ТЗ / ЛР-11 | `AuthController.cs`, `DemoUserSeeder.cs`, `LoginView.vue` | Реализовано | Postman / ручной вход |
| REQ-02 | Создание заявки с валидацией полей на DTO и проверкой оборудования | ТЗ / ЛР-08 | `CreateTicketRequest.cs`, `TicketsController.cs`, `TicketService.cs` | Реализовано | `POST /api/tickets` (201 / 400) |
| REQ-03 | Просмотр списка и карточки заявки | ТЗ / ЛР-12 | `TicketsController.cs`, `TicketList.vue`, `TicketTable.vue` | Реализовано | `GET /api/tickets`, `GET /api/tickets/{id}` |
| REQ-04 | Назначение исполнителя на заявку | ТЗ / ЛР-09 | `TicketsController.cs`, `UpdateAssigneeRequest.cs` | Реализовано | `PATCH /api/tickets/{id}/assignee` |
| REQ-05 | Контроль переходов статусов (`New`, `InProgress`, `Closed`, `Cancelled`) | ТЗ / ЛР-09 | `TicketService.cs`, `UpdateStatusRequest.cs`, `db/schema.sql` | Реализовано | `PATCH /api/tickets/{id}/status` |
| REQ-06 | Начальное наполнение БД с примерами всех статусов, включая `Cancelled` | ТЗ / ЛР-09 | `db/seed.sql` | Реализовано | SQL-проверка `SELECT status` |
