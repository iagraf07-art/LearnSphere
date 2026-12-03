# Архитектура платформы LearnSphere (модель C4)

Документ описывает архитектуру микросервисной онлайн-платформы **LearnSphere** на трёх уровнях модели C4: **System Context**, **Container** и **Component**.

---

## 1. Уровень 1 — System Context (Контекст системы)

```mermaid
flowchart LR
    Student([Ученик / Пользователь]) -->|Просматривает курсы, регистрируется и общается в чате через браузер HTTP| LearnSphere[Платформа LearnSphere]
```

- **Ученик (Student):** изучает курсы по программированию и задаёт вопросы AI-преподавателю через веб-интерфейс.
- **Платформа LearnSphere:** предоставляет каталог курсов, регистрацию учеников и интерактивный чат с AI-преподавателем.

---

## 2. Уровень 2 — Container (Контейнеры системы)

```mermaid
flowchart TB
    Student([Ученик в браузере]) -->|HTTP :8081| Frontend["Frontend (Nginx)<br/>HTML / CSS / JS"]
    Frontend -->|Проксирование /api/*| Gateway["API Gateway<br/>ASP.NET Core 10 + YARP (:8080)"]

    subgraph DockerNetwork["Docker Network: learnsphere-net"]
        Gateway -->|HTTP /api/users| Users["Users Service<br/>ASP.NET Core 10 Web API"]
        Gateway -->|HTTP /api/courses| Courses["Courses Service<br/>ASP.NET Core 10 Web API"]
        Gateway -->|HTTP /api/ai| AiTeacher["AI Teacher Service<br/>ASP.NET Core 10 Web API"]

        AiTeacher -->|HTTP GET /api/users/{id}| Users
        AiTeacher -->|HTTP GET /api/courses/{id}| Courses

        Users -->|EF Core / Npgsql| Postgres[("PostgreSQL 16<br/>БД: learnsphere")]
        Courses -->|EF Core / Npgsql| Postgres
        AiTeacher -->|EF Core / Npgsql| Postgres
        Postgres --- Volume[(Volume: db_data)]
    end
```

---

## 3. Уровень 3 — Component (Компоненты сервисов)

```mermaid
flowchart LR
    subgraph ApiGateway["API Gateway (YARP)"]
        ProxyRouter["Reverse Proxy Router<br/>Маршрутизация /api/users, /api/courses, /api/ai"]
    end

    subgraph UsersService["Users Service"]
        UsersCtrl["UsersController<br/>POST /register, GET /{id}"]
        UsersDb["UsersDbContext<br/>Таблица: users"]
        UsersCtrl --> UsersDb
    end

    subgraph CoursesService["Courses Service"]
        CoursesCtrl["CoursesController<br/>GET /, GET /{id}, POST /"]
        CoursesDb["CoursesDbContext<br/>Таблица: courses"]
        CoursesCtrl --> CoursesDb
    end

    subgraph AiTeacherService["AI Teacher Service"]
        AiCtrl["AiController<br/>POST /chat, GET /history/{userId}"]
        HttpClients["IHttpClientFactory<br/>UsersService & CoursesService клиенты"]
        ReplyEngine["GenerateTeacherReply<br/>Контекстная генерация ответа"]
        AiDb["AiDbContext<br/>Таблица: chat_messages"]

        AiCtrl --> HttpClients
        AiCtrl --> ReplyEngine
        AiCtrl --> AiDb
    end

    ProxyRouter --> UsersCtrl
    ProxyRouter --> CoursesCtrl
    ProxyRouter --> AiCtrl

    HttpClients -->|HTTP GET| UsersCtrl
    HttpClients -->|HTTP GET| CoursesCtrl
```
