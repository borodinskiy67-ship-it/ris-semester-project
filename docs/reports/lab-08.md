# Отчет по лабораторной работе №8

- Настроены DTO, Модели и Сервисы.
- Создан `TicketsController` с маршрутами: GET, GET/{id}, POST, PATCH assignee, PATCH status.
- Валидация: короткий title возвращает 400, несуществующий ID возвращает 404.
- Конфликт процесса: попытка смены статуса на InProgress без назначенного исполнителя возвращает 409.
- Ошибка 500: в catch блоке логируется безопасная строка (CreateTicket failed...) и клиенту отдается безопасный ответ без stack trace.
- Коллекция запросов сохранена в `/docs/api-collection/tickets.postman_collection.json`.