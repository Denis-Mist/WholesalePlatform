# Wholesale Platform API

REST API для оптовой торговли. Построен на ASP.NET Core с Clean Architecture.

## Стек

- .NET 10, ASP.NET Core
- PostgreSQL + Entity Framework Core
- MediatR (CQRS), FluentValidation, AutoMapper
- JWT-аутентификация, permission-based авторизация

---

## Быстрый старт

### Требования

- .NET 10 SDK
- PostgreSQL (локально или в Docker)

### Настройка

1. Склонируй репозиторий
2. Открой `WholesalePlatform.WebAPI/appsettings.json` и укажи свою строку подключения:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Username=postgres;Password=yourpassword;Database=WholesalePlatform;"
}
```

3. Запусти проект:

```bash
dotnet run --project WholesalePlatform.WebAPI
```

При первом запуске автоматически применятся миграции и создастся admin-пользователь:

| Email | Password |
|---|---|
| `admin@wholesale.local` | `Admin12345!` |

4. Swagger UI: `https://localhost:{port}/swagger`

---

## Архитектура

Проект разбит на 4 слоя по принципу Clean Architecture:

```
WholesalePlatform.Domain          ← сущности, никаких зависимостей
WholesalePlatform.Application     ← бизнес-логика, CQRS, валидация
WholesalePlatform.Infrastructure  ← БД, JWT, email
WholesalePlatform.WebAPI          ← контроллеры, middleware, точка входа
```

Зависимости направлены только внутрь: WebAPI → Application → Domain. Infrastructure тоже зависит от Application (реализует его интерфейсы).

### Ключевые паттерны

**CQRS + MediatR** — каждое действие это отдельный класс-команда или запрос. Контроллер только отправляет его через `IMediator`, не знает как оно выполняется.

```
HTTP Request → Controller → _mediator.Send(Command) → Handler → Response
```

**ValidationBehavior** — перехватчик в пайплайне MediatR. Перед каждым хэндлером автоматически запускаются FluentValidation-валидаторы. Если данные невалидны — бросается исключение, до хэндлера не доходит.

**Repository + Unit of Work** — доступ к БД через `IUnitOfWork`. Один UoW даёт репозиторий для любой сущности:

```csharp
_uow.Repository<Product>().GetAll()
await _uow.SaveChangesAsync(ct);
```

**Soft Delete** — удаление физически не происходит. В `DbContext` стоит глобальный фильтр `WHERE IsDeleted = false` на все сущности. Метод `Delete()` просто ставит флаг.

**Audit trail** — все сущности наследуют `BaseEntity` с полями `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`.

---

## Аутентификация и авторизация

### Как получить токен

```
POST /api/auth/login
{ "email": "...", "password": "..." }
```

Ответ содержит JWT-токен. В Swagger нажми **Authorize** и вставь токен.

### Что внутри токена

- `sub` — userId (Guid)
- `userType` — `Admin` или `Customer`
- `permissions` — список разрешений, например `Permission:Products.Create`

### Типы пользователей

| Тип | Что может |
|---|---|
| **Admin** | Управлять продуктами и клиентами |
| **Customer** | Просматривать продукты, создавать и отменять свои заказы |

Права назначаются клиенту при создании через admin-эндпоинт. Список доступных прав:

```
Products.View / Products.Create / Products.Update / Products.Delete
Customers.Manage
Orders.Create / Orders.ViewOwn / Orders.CancelOwn
```

---

## API эндпоинты

### Auth

| Метод | URL | Описание | Авторизация |
|---|---|---|---|
| POST | `/api/auth/login` | Получить JWT токен | — |

### Products

| Метод | URL | Описание | Требуемое право |
|---|---|---|---|
| GET | `/api/products` | Список всех продуктов | `Products.View` |
| POST | `/api/products` | Создать продукт | `Products.Create` |
| PUT | `/api/products/{id}` | Обновить продукт | `Products.Update` |
| DELETE | `/api/products/{id}` | Удалить продукт | `Products.Delete` |

### Orders (только для Customer)

| Метод | URL | Описание | Требуемое право |
|---|---|---|---|
| POST | `/api/orders` | Создать заказ | `Orders.Create` |
| GET | `/api/orders/my` | Мои заказы | `Orders.ViewOwn` |
| POST | `/api/orders/{id}/cancel` | Отменить заказ | `Orders.CancelOwn` |

### Admin — Customers

| Метод | URL | Описание | Требуемое право |
|---|---|---|---|
| POST | `/api/admin/customers` | Зарегистрировать клиента | `Customers.Manage` |
| PUT | `/api/admin/customers/{id}` | Обновить клиента | `Customers.Manage` |
| DELETE | `/api/admin/customers/{id}` | Удалить клиента | `Customers.Manage` |

---

## Структура проекта

```
WholesalePlatform.Domain/
  Common/
    BaseEntity.cs              ← базовый класс всех сущностей
  Entities/
    User.cs, Product.cs, Order.cs, OrderItem.cs, Permission.cs
  Enums/
    UserType.cs

WholesalePlatform.Application/
  Common/
    Behaviors/
      ValidationBehavior.cs    ← автовалидация в пайплайне MediatR
    Interfaces/
      IUnitOfWork.cs, IRepository.cs, IJwtTokenService.cs, ...
    Security/
      Permissions.cs           ← константы прав доступа
  DTOs/                        ← объекты для передачи данных
  Features/
    Auth/                      ← LoginCommand + Handler
    Products/                  ← CRUD команды/запросы + хэндлеры
    Orders/                    ← Create, Cancel, GetMy
    Admin/                     ← RegisterCustomer, UpdateCustomer, DeleteCustomer
  DependencyInjection.cs       ← регистрация MediatR, AutoMapper, FluentValidation

WholesalePlatform.Infrastructure/
  Authentication/
    JwtTokenService.cs         ← генерация JWT
    PasswordService.cs         ← хэширование паролей
    PermissionHandler.cs       ← проверка прав из токена
  Email/
    SmtpEmailSender.cs
  Persistence/
    ApplicationDbContext.cs    ← EF Core контекст, soft delete фильтры
    Repositories/
      GenericRepository.cs
    UnitOfWork.cs
    Seed/
      DbSeeder.cs              ← создание admin при первом запуске
    Configurations/            ← Fluent API конфигурации таблиц

WholesalePlatform.WebAPI/
  Controllers/                 ← Auth, Products, Orders, AdminCustomers
  Middleware/
    ApiExceptionMiddleware.cs  ← централизованная обработка ошибок
  Services/
    CurrentUserService.cs      ← извлекает userId/email из JWT claims
  Program.cs                   ← точка входа, DI, middleware pipeline
```

---

## Обработка ошибок

Все ошибки обрабатываются централизованно в `ApiExceptionMiddleware`:

| Исключение | HTTP статус |
|---|---|
| `ValidationException` | 400 — с деталями по каждому полю |
| `UnauthorizedAccessException` | 401 |
| `KeyNotFoundException` | 404 |
| `InvalidOperationException` | 409 Conflict |
| Любое другое | 500 |

---

## Тестирование

Подробные примеры запросов для всех сценариев (включая негативные) — в файле [API_TESTING.md](API_TESTING.md).

Типичный порядок:
1. Логин как Admin → получить токен
2. Создать продукты
3. Создать клиента с нужными правами
4. Логин как клиент → получить токен
5. Создать заказ, посмотреть список, отменить
