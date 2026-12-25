# Лабораторная работа №10. EF Core: сервер пишет в базу

## Цель работы

Подключить ASP.NET Core Web API к PostgreSQL через Entity Framework Core и обеспечить сохранение заявок между перезапусками сервера.

## Выполненные изменения

1. Добавлены пакеты `Microsoft.EntityFrameworkCore.Design` и `Npgsql.EntityFrameworkCore.PostgreSQL` версии 10.0.0.
2. Созданы модели `User`, `Equipment` и `Ticket`, соответствующие таблицам `users`, `equipment` и `tickets` из SQL-схемы ЛР9.
3. Создан `backend/Data/AppDbContext.cs` с явным сопоставлением таблиц, колонок, индексов, ограничений CHECK и внешних ключей.
4. Добавлена миграция `InitialCreate` и снимок модели `AppDbContextModelSnapshot`.
5. Контекст зарегистрирован в DI через `UseNpgsql`; сервис заявок зарегистрирован как scoped.
6. Временное хранение в `List<Ticket>` заменено операциями EF Core. Список, получение, создание, назначение исполнителя и изменение статуса работают с PostgreSQL.
7. Строка подключения читается из `ConnectionStrings:Default`. Пароль задаётся локально через `dotnet user-secrets` и не хранится в репозитории.
8. Сохранены существующие маршруты и DTO. Условие перевода в `InProgress` без назначенного исполнителя возвращает HTTP 409.

## Схема данных и связи

- `tickets.equipment_id` → `equipment.id`: удаление оборудования запрещено при наличии заявок.
- `tickets.created_by_user_id` → `users.id`: автор обязателен, удаление автора запрещено.
- `tickets.assignee_user_id` → `users.id`: исполнитель необязателен; при удалении пользователя значение становится NULL.
- Для заявок сохранены ограничения длины темы и описания, допустимые статусы и индексы из ЛР9.

## Настройка и запуск

Создать отдельную пустую базу `course_tickets_lab10`, затем из каталога `backend`:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets_lab10;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
```

Затем из корня репозитория загрузить демонстрационные данные:

```powershell
psql -d course_tickets_lab10 -f db/seed.sql
```

Запуск API:

```powershell
cd backend
dotnet run
```

## Проверка

Для проверки сохранения после перезапуска необходимо выполнить POST `/api/tickets`, сохранить `id`, `number`, `title`, перезапустить API и получить созданную заявку через GET `/api/tickets/{id}`. Значения должны совпасть.

**Статус проверки в подготовленном окружении:** исходники и конфигурация подготовлены, но сборка .NET, применение миграции к PostgreSQL и HTTP-проверки здесь не запускались: в рабочем окружении отсутствует .NET SDK и доступный экземпляр PostgreSQL. Эти шаги следует выполнить на компьютере с установленным .NET 10 SDK и PostgreSQL перед демонстрацией преподавателю.
