# LearnSphere — микросервисная образовательная платформа с AI-преподавателем

**LearnSphere** — бесплатная онлайн-платформа для изучения программирования с персональным AI-преподавателем, который общается с учениками через чат.

Проект реализован в микросервисной архитектуре на **C# / ASP.NET Core (.NET 10)**, **PostgreSQL 16**, **Nginx** и **Docker Compose**.

---

## Архитектура проекта

Подробные схемы по модели **C4 (Context, Container, Component)** находятся в файле [docs/ARCHITECTURE_C4.md](docs/ARCHITECTURE_C4.md).

### Состав сервисов (Docker Compose)
1. **`frontend` (Nginx, порт `8081`)** — пользовательский интерфейс (HTML/CSS/JS) с каталогом курсов, регистрацией и чатом AI-преподавателя.
2. **`api-gateway` (ASP.NET Core + YARP, порт `8080`)** — единая точка входа для всех API-запросов (`/api/users`, `/api/courses`, `/api/ai`).
3. **`users-service` (ASP.NET Core Web API)** — регистрация и хранение профилей учеников.
4. **`courses-service` (ASP.NET Core Web API)** — управление каталогом курсов (при первом запуске автоматически добавляет 3 стартовых курса).
5. **`ai-teacher-service` (ASP.NET Core Web API)** — обработка сообщений ученика, генерация ответов AI-преподавателя и сохранение истории чата. Взаимодействует по HTTP с `users-service` и `courses-service`.
6. **`postgres` (PostgreSQL 16 Alpine, порт `5432`)** — общая реляционная база данных `learnsphere` с сохранением данных в Docker Volume `db_data`.

---

## Инструкция по запуску

### 1. Сборка и запуск всех контейнеров
```bash
docker compose up -d --build
```

### 2. Проверка статуса контейнеров
```bash
docker compose ps
```

### 3. Просмотр логов сервисов в консоли
```bash
docker compose logs -f
```

### 4. Открытие веб-интерфейса
- **Веб-приложение LearnSphere:** http://localhost:8081
- **Health-check API Gateway:** http://localhost:8080/api/health

---

## Проверка API через `curl` и демонстрационный сценарий

### Шаг 1. Проверка работоспособности API Gateway
```bash
curl http://localhost:8080/api/health
```

### Шаг 2. Просмотр списка курсов (`CoursesService`)
```bash
curl http://localhost:8080/api/courses
```

### Шаг 3. Регистрация нового ученика (`UsersService`)
```bash
curl -X POST http://localhost:8080/api/users/register \
  -H "Content-Type: application/json" \
  -d "{\"fullName\": \"Иван Петров\", \"email\": \"ivan@learnsphere.ru\", \"skillLevel\": \"Новичок\"}"
```

### Шаг 4. Отправка вопроса AI-преподавателю (`AiTeacherService` -> HTTP-запросы в `UsersService` и `CoursesService`)
```bash
curl -X POST http://localhost:8080/api/ai/chat \
  -H "Content-Type: application/json" \
  -d "{\"userId\": 1, \"courseId\": 1, \"message\": \"Объясни, пожалуйста, что такое цикл for в Python?\"}"
```

### Шаг 5. Проверка истории сообщений ученика
```bash
curl http://localhost:8080/api/ai/history/1
```

### Шаг 6. Проверка сохранения данных после перезапуска контейнеров (Volume `db_data`)
1. Остановите контейнеры (без флага `-v`, чтобы сохранить volume `db_data`):
   ```bash
   docker compose down
   ```
2. Запустите систему заново:
   ```bash
   docker compose up -d
   ```
3. Убедитесь, что данные сохранились:
   ```bash
   curl http://localhost:8080/api/users/1
   curl http://localhost:8080/api/ai/history/1
   ```
