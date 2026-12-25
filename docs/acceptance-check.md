# ЛР12. Лист приёмки

Отмечайте пункты только после фактической проверки на локальном компьютере.

## Запуск

- [ ] PostgreSQL запущен, создана БД `course_tickets_lab10`.
- [ ] В `backend/` заданы `ConnectionStrings:Default`, `DemoAccounts:ReceiverPassword` и `DemoAccounts:ExecutorPassword` через User Secrets.
- [ ] Выполнена команда `dotnet ef database update`.
- [ ] API запущен на `http://localhost:5000`; `GET /health` возвращает `Healthy`.
- [ ] В `frontend/.env` указаны `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`.
- [ ] Vue запущен на `http://localhost:5173`.
- [ ] В DevTools → Network запросы идут непосредственно на `localhost:5000`, а не в mock.

## Сквозной сценарий

- [ ] Войти как `receiver@ris.local`.
- [ ] Создать заявку через интерфейс.
- [ ] Зафиксировать `id`, `number`, `title` из ответа `POST /api/tickets` (HTTP 201).
- [ ] Убедиться, что номер и ID совпадают в интерфейсе и JSON Response.
- [ ] Назначить заявку исполнителю через интерфейс.
- [ ] Выйти и войти как `executor@ris.local`.
- [ ] Перевести назначенную заявку в `InProgress`.
- [ ] Выполнить SQL из `db/queries.sql`, подставив фактический ID.
- [ ] Перезапустить API и убедиться, что `GET /api/tickets/{id}` возвращает ту же запись.

## Фиксация результата

Фактические ID, номер заявки, HTTP-статусы и дату демонстрации впишите в отчёт `docs/reports/lab-12.md`. Не отмечайте непроверенные пункты.
