# API Testing Guide — Wholesale Platform

Base URL: `https://localhost:{port}`  
Swagger UI: `https://localhost:{port}/swagger`

---

## Дефолтные учётные данные

| Роль | Email | Password |
|------|-------|----------|
| Admin | `admin@wholesale.local` | `Admin12345!` |

---

## 1. Auth

### POST `/api/auth/login`

**✅ Успешный логин (Admin)**
```json
{
  "email": "admin@wholesale.local",
  "password": "Admin12345!"
}
```

**✅ Успешный логин (Customer)** — после создания через admin
```json
{
  "email": "customer@test.com",
  "password": "сгенерированный_пароль_из_письма"
}
```

**❌ Неверный пароль**
```json
{
  "email": "admin@wholesale.local",
  "password": "wrongpassword"
}
```

**❌ Невалидный email**
```json
{
  "email": "not-an-email",
  "password": "Admin12345!"
}
```

**❌ Пустые поля**
```json
{
  "email": "",
  "password": ""
}
```

**❌ Пароль короче 6 символов**
```json
{
  "email": "admin@wholesale.local",
  "password": "123"
}
```

---

## 2. Admin — Customers

> Требует JWT токен Admin с правом `Customers.Manage`

### POST `/api/admin/customers`

**✅ Успешная регистрация клиента**
```json
{
  "email": "customer@test.com",
  "name": "ООО Ромашка",
  "legalAddress": "г. Москва, ул. Ленина, д. 1",
  "permissionNames": [
    "Products.View",
    "Orders.Create",
    "Orders.ViewOwn",
    "Orders.CancelOwn"
  ]
}
```

**✅ Клиент без прав (пустой список)**
```json
{
  "email": "noperms@test.com",
  "name": "ООО Без прав",
  "legalAddress": "г. Санкт-Петербург, пр. Невский, д. 10",
  "permissionNames": []
}
```

**❌ Пустой email**
```json
{
  "email": "",
  "name": "ООО Тест",
  "legalAddress": "г. Москва, ул. Тверская, д. 5",
  "permissionNames": ["Products.View"]
}
```

**❌ Невалидный email**
```json
{
  "email": "not-an-email",
  "name": "ООО Тест",
  "legalAddress": "г. Москва, ул. Тверская, д. 5",
  "permissionNames": ["Products.View"]
}
```

**❌ Пустое имя**
```json
{
  "email": "test2@test.com",
  "name": "",
  "legalAddress": "г. Москва, ул. Тверская, д. 5",
  "permissionNames": ["Products.View"]
}
```

**❌ Пустой адрес**
```json
{
  "email": "test3@test.com",
  "name": "ООО Тест",
  "legalAddress": "",
  "permissionNames": ["Products.View"]
}
```

**❌ Без токена** — отправить запрос без заголовка `Authorization` → `401`

**❌ С токеном Customer** — отправить с токеном клиента → `403`

---

### PUT `/api/admin/customers/{id}`

> `{id}` — GUID клиента, полученный из POST выше

**✅ Успешное обновление**
```json
{
  "name": "ООО Ромашка Обновлённая",
  "legalAddress": "г. Москва, ул. Арбат, д. 20",
  "permissionNames": [
    "Products.View",
    "Orders.Create",
    "Orders.ViewOwn",
    "Orders.CancelOwn"
  ]
}
```

**✅ Убрать все права**
```json
{
  "name": "ООО Ромашка",
  "legalAddress": "г. Москва, ул. Арбат, д. 20",
  "permissionNames": []
}
```

**❌ Пустое имя**
```json
{
  "name": "",
  "legalAddress": "г. Москва, ул. Арбат, д. 20",
  "permissionNames": ["Products.View"]
}
```

**❌ Несуществующий ID** — использовать случайный GUID в URL → `404`

**❌ Без токена** → `401`

---

### DELETE `/api/admin/customers/{id}`

**✅ Успешное удаление** — передать GUID существующего клиента в URL, тело не нужно

**❌ Несуществующий ID** → `404`

**❌ Без токена** → `401`

---

## 3. Products

### GET `/api/products`

> Требует право `Products.View`

**✅ Успешный запрос** — токен с правом `Products.View`, тело не нужно

**❌ Без токена** → `401`

**❌ Токен без права `Products.View`** → `403`

---

### POST `/api/products`

> Требует право `Products.Create`

**✅ Успешное создание**
```json
{
  "name": "Сахар оптовый 50кг",
  "price": 2500.00,
  "stockQuantity": 100
}
```

**✅ Нулевой остаток на складе**
```json
{
  "name": "Товар под заказ",
  "price": 999.99,
  "stockQuantity": 0
}
```

**❌ Цена = 0**
```json
{
  "name": "Бесплатный товар",
  "price": 0,
  "stockQuantity": 10
}
```

**❌ Отрицательная цена**
```json
{
  "name": "Товар",
  "price": -100,
  "stockQuantity": 10
}
```

**❌ Отрицательный остаток**
```json
{
  "name": "Товар",
  "price": 100,
  "stockQuantity": -5
}
```

**❌ Пустое название**
```json
{
  "name": "",
  "price": 100,
  "stockQuantity": 10
}
```

**❌ Без токена** → `401`

**❌ Токен без права `Products.Create`** → `403`

---

### PUT `/api/products/{id}`

> Требует право `Products.Update`

**✅ Успешное обновление**
```json
{
  "name": "Сахар оптовый 50кг (обновлён)",
  "price": 2700.00,
  "stockQuantity": 80
}
```

**❌ Цена = 0**
```json
{
  "name": "Товар",
  "price": 0,
  "stockQuantity": 10
}
```

**❌ Несуществующий ID** → `404`

**❌ Без токена** → `401`

---

### DELETE `/api/products/{id}`

> Требует право `Products.Delete`

**✅ Успешное удаление** — GUID существующего продукта в URL, тело не нужно

**❌ Несуществующий ID** → `404`

**❌ Без токена** → `401`

---

## 4. Orders

> Все эндпоинты требуют токен Customer (`CustomerOnly` policy)

### POST `/api/orders`

> Требует право `Orders.Create`

**✅ Успешное создание заказа**
```json
{
  "items": [
    {
      "productId": "{{product_guid}}",
      "quantity": 5
    }
  ]
}
```

**✅ Несколько позиций**
```json
{
  "items": [
    {
      "productId": "{{product_guid_1}}",
      "quantity": 2
    },
    {
      "productId": "{{product_guid_2}}",
      "quantity": 10
    }
  ]
}
```

**❌ Пустой список items**
```json
{
  "items": []
}
```

**❌ Quantity = 0**
```json
{
  "items": [
    {
      "productId": "{{product_guid}}",
      "quantity": 0
    }
  ]
}
```

**❌ Отрицательное количество**
```json
{
  "items": [
    {
      "productId": "{{product_guid}}",
      "quantity": -1
    }
  ]
}
```

**❌ Количество превышает остаток на складе**
```json
{
  "items": [
    {
      "productId": "{{product_guid}}",
      "quantity": 999999
    }
  ]
}
```

**❌ Несуществующий productId**
```json
{
  "items": [
    {
      "productId": "00000000-0000-0000-0000-000000000000",
      "quantity": 1
    }
  ]
}
```

**❌ Без токена** → `401`

**❌ Токен Admin** → `403` (требуется `CustomerOnly`)

---

### GET `/api/orders/my`

> Требует право `Orders.ViewOwn`

**✅ Успешный запрос** — токен Customer с правом `Orders.ViewOwn`, тело не нужно

**❌ Без токена** → `401`

**❌ Токен без права `Orders.ViewOwn`** → `403`

---

### POST `/api/orders/{id}/cancel`

> Требует право `Orders.CancelOwn`

**✅ Успешная отмена** — GUID своего заказа в URL, тело не нужно

**❌ Чужой заказ** — GUID заказа другого клиента → `403` или `404`

**❌ Несуществующий заказ** → `404`

**❌ Без токена** → `401`

---

## Порядок тестирования

1. `POST /api/auth/login` → получить **Admin токен**
2. `POST /api/products` → создать продукты, сохранить их GUID
3. `POST /api/admin/customers` → создать клиента, сохранить его GUID
4. `POST /api/auth/login` → залогиниться как клиент → получить **Customer токен**
5. `POST /api/orders` → создать заказ (подставить GUID продуктов)
6. `GET /api/orders/my` → проверить список заказов
7. `POST /api/orders/{id}/cancel` → отменить заказ
8. `PUT /api/admin/customers/{id}` → обновить клиента
9. `DELETE /api/admin/customers/{id}` → удалить клиента

---

## Доступные права (permissionNames)

```
Products.View
Products.Create
Products.Update
Products.Delete
Customers.Manage
Orders.Create
Orders.ViewOwn
Orders.CancelOwn
```
