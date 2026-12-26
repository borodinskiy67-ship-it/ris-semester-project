# Система учёта заявок на ремонт компьютерного оборудования

## Технологии и адреса

- Frontend: Vue 3 + Vite — `http://localhost:5173`.
- Backend: ASP.NET Core Web API, .NET 10 — `http://localhost:5000`.
- Database: PostgreSQL — локальный порт `5432`.
- ORM: Entity Framework Core 10 + Npgsql.
- Авторизация: ASP.NET Core Cookie Authentication; роли `Принимающий` и `Исполнитель`.

## Структура

- `frontend/` — клиентское приложение Vue.
- `backend/` — API, модели, сервисы, авторизация и EF Core migrations.
- `db/schema.sql`, `db/seed.sql`, `db/queries.sql` — учебные SQL-скрипты.
- `docs/acceptance-check.md` — сквозной сценарий приёмки ЛР12.
- `docs/predefense-check.md` — чек-лист предзащиты ЛР13.
- `docs/known-defects.md` — известные ограничения и карточки дефектов.
- `docs/kursovaya-zapiska.md` — Markdown-шаблон пояснительной записки.
- `docs/reports/` — отчёты по лабораторным работам.

Перед отправкой в Git проверьте, что каталоги `backend/bin` и `backend/obj` не отслеживаются. Если они уже попали в историю индекса, один раз выполните `git rm -r --cached backend/bin backend/obj`; `.gitignore` уже исключает `bin/` и `obj/`.

## Требования

- .NET 10 SDK.
- Node.js 22.18+.
- PostgreSQL 16+ (или совместимая версия).
- PowerShell (команды ниже приведены для Windows).

## 1. Создать базу и настроить секреты

Создайте пустую базу `course_tickets_lab10` в PostgreSQL (например, через pgAdmin). Не запускайте `db/schema.sql` поверх этой базы: таблицы приложения создаются миграциями EF Core.

Откройте PowerShell в корне репозитория:

```powershell
cd backend
dotnet tool update --global dotnet-ef --version 10.0.0
# Версия dotnet-ef должна соответствовать EF Core 10 в backend.csproj.
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets_lab10;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "DemoAccounts:ReceiverPassword" "ЗАДАЙТЕ_ПАРОЛЬ_ПРИНИМАЮЩЕГО"
dotnet user-secrets set "DemoAccounts:ExecutorPassword" "ЗАДАЙТЕ_ПАРОЛЬ_ИСПОЛНИТЕЛЯ"
dotnet ef database update
```

Пароли и строка подключения хранятся в User Secrets и не должны попадать в Git. При первом запуске API создаются учебные учётные записи, если их ещё нет:

| Email | Роль |
|---|---|
| `receiver@ris.local` | Принимающий |
| `executor@ris.local` | Исполнитель |

Пароли — те, которые вы задали в User Secrets. При первом запуске API в пустой таблице оборудования автоматически создаются три демонстрационные позиции с ID 1, 2 и 3 (монитор, проектор, системный блок); эти ID можно использовать в форме создания заявки.

## 2. Запустить API

Из каталога `backend`:

```powershell
dotnet run
```

Профиль `http` настроен на `http://localhost:5000`. Проверка доступности: `http://localhost:5000/health` (ожидается `Healthy`). Swagger в Development: `http://localhost:5000/swagger`.

## 3. Запустить Vue

Во втором терминале из корня репозитория:

```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

Файл `frontend/.env` должен содержать:

```dotenv
VITE_USE_MOCK=false
VITE_API_BASE_URL=http://localhost:5000
```

После изменения `.env` перезапустите `npm run dev`. Откройте `http://localhost:5173`. В DevTools → Network запросы должны идти к `http://localhost:5000/api/...`; запросы отправляются с cookie credentials. Backend разрешает CORS только для origin `http://localhost:5173`.

## 4. Сквозной сценарий приёмки

1. Войти как `receiver@ris.local`.
2. Создать заявку через кнопку «Создать заявку».
3. В DevTools → Network открыть `POST /api/tickets`: ожидается HTTP 201. В Response сохранить `id`, `number`, `title`.
4. Сверить номер и ID с новой строкой в интерфейсе.
5. В списке заявок выбрать исполнителя и нажать «Назначить».
6. Выйти и войти как `executor@ris.local`.
7. У назначенной заявки нажать «Взять в работу». API отправит `PATCH /api/tickets/{id}/status` со статусом `InProgress`.
8. В pgAdmin выполнить SQL, подставив сохранённый ID:

```sql
SELECT id, number, title, status, assignee_user_id
FROM tickets
WHERE id = 17;
```

Число `17` в примере замените фактическим `id` из ответа POST. В БД должны совпасть `id`, `number`, `title`, а статус должен быть `InProgress`.
9. Перезапустить API и выполнить `GET http://localhost:5000/api/tickets/{id}` после повторного входа. Убедиться, что запись сохранилась.

Дополнительные проверки ролей, XSS и 401/403 описаны в `docs/reports/lab-11.md`; полный чек-лист ЛР12 — в `docs/acceptance-check.md`.

## Справочники ролей и статусов

Роли хранятся в `user_roles`, статусы заявок — в `ticket_statuses`. Поля `users.role` и `tickets.status` ссылаются на коды этих справочников внешними ключами. Допустимые значения добавляются миграцией и не задаются только проверкой в коде.

Для SQL-демонстрации `db/seed.sql` создаёт учебные учётные записи:
- `receiver` / `Demo-Receiver-2026!`
- `executor` / `Demo-Executor-2026!`

В `password_hash` записаны хеши ASP.NET Core Identity V3, не открытые пароли. Рабочие демо-аккаунты приложения `receiver@ris.local` и `executor@ris.local` по-прежнему создаются из User Secrets при запуске API.

## SQL-скрипты

- `db/schema.sql` — учебное описание структуры.
- `db/seed.sql` — пример данных для ручного изучения SQL.
- `db/queries.sql` — запросы фильтрации, JOIN, GROUP BY и сквозной выборки заявки по ID.

Для рабочего запуска API используйте EF Core migrations и автоматическое создание двух демонстрационных аккаунтов, а не `db/seed.sql`. Скрипт `db/seed.sql` нужен отдельно для учебной БД, созданной по SQL-схеме.

## Известные ограничения

См. `docs/known-defects.md`. В частности, поле оборудования пока вводится как ID, а не выбирается из выпадающего справочника. Лист фактической приёмки заполняется после локальной демонстрации.


## 5. Предзащита (ЛР13)

Новых крупных функций на этом этапе не добавляется. Сначала разверните стенд по шагам выше, затем пройдите `docs/predefense-check.md`. В нём отдельно отмечаются фактически проверенные запуск, создание, назначение, перевод в `InProgress`, коды 401/403 и сохранение после перезапуска API.

План демонстрации рассчитан на 7 минут:
- 0:00–0:30 — заказчик, главный объект и сценарий;
- 0:30–4:30 — вход принимающего, создание заявки, HTTP 201, фиксация ID, назначение и перевод в `InProgress` исполнителем;
- 4:30–6:30 — 401 без входа, 403 для чужой заявки, перезапуск API и повторный GET;
- 6:30–7:00 — одно известное ограничение и завершение.

Фактические ID, ответы HTTP, SQL-результаты и дату демонстрации записывайте только после локальной проверки в `docs/reports/lab-13.md`. Не отмечайте непроверенные пункты как выполненные. Карточки дефектов ведутся в `docs/known-defects.md`.

## ЛР7: контроль памяти и liveness-проверки

- Выполняется мониторинг потребления памяти процесса backend/frontend и проверка liveness-состояния сервиса перед приёмкой.
- Подробности приведены в `docs/reports/LAB-07.md`.

> Примечание (ЛР7): данные заявок пока хранятся в памяти до подключения/применения БД; `/health` — только доступность процесса (liveness).
