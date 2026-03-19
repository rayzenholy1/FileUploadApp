# FileUpload WebApp

ASP.NET Core 8 Web API — CRUD для фотографій продуктів + відображення замовлень з фото.

## Структура проекту

```
FileUploadApp/
├── Controllers/
│   ├── ProductsController.cs        — CRUD продуктів
│   ├── ProductPhotosController.cs   — CRUD фотографій продуктів
│   └── OrdersController.cs          — CRUD замовлень з відображенням фото
├── Data/
│   └── AppDbContext.cs
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs
│   └── AppDbContextModelSnapshot.cs
├── Models/
│   ├── Product.cs
│   ├── ProductPhoto.cs
│   ├── Order.cs                     — Order + OrderItem + OrderStatus enum
│   └── Dtos.cs
├── Services/
│   └── FileService.cs               — збереження/видалення файлів на диск
├── wwwroot/
│   └── uploads/products/            — фізичне сховище фото
├── Properties/launchSettings.json
├── appsettings.json
└── Program.cs
```

## Запуск

### 1. Connection String
`appsettings.json` — LocalDB за замовчуванням. Для SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=FileUploadAppDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### 2. Запуск
```bash
dotnet run
```
або **F5** у Visual Studio. Міграції застосуються автоматично.

Swagger UI: `https://localhost:7001` або `http://localhost:5001`

### 3. Ручне застосування міграцій
```bash
dotnet ef database update
```

## Ендпоінти

### Products `/api/products`
| Метод | URL | Опис |
|-------|-----|------|
| GET | /api/products | Всі продукти з фото |
| GET | /api/products/{id} | Продукт з фото |
| POST | /api/products | Створити продукт |

### Product Photos `/api/products/{productId}/photos`
| Метод | URL | Опис |
|-------|-----|------|
| GET | /api/products/{id}/photos | Всі фото продукту |
| GET | /api/products/{id}/photos/{photoId} | Одне фото |
| POST | /api/products/{id}/photos | Завантажити фото (multipart/form-data) |
| PUT | /api/products/{id}/photos/{photoId} | Оновити IsMain / SortOrder |
| DELETE | /api/products/{id}/photos/{photoId} | Видалити фото з диску і БД |
| POST | /api/products/{id}/photos/{photoId}/set-main | Зробити головним |

### Orders `/api/orders`
| Метод | URL | Опис |
|-------|-----|------|
| GET | /api/orders?page=1&pageSize=10&status=Pending | Замовлення з фото продуктів |
| GET | /api/orders/{id} | Одне замовлення |
| POST | /api/orders | Створити замовлення |
| PATCH | /api/orders/{id}/status | Змінити статус |
| DELETE | /api/orders/{id} | Видалити (тільки Pending/Cancelled) |

### Статуси замовлення
`Pending → Confirmed → Shipped → Delivered` або `→ Cancelled`

## Завантаження фото (приклад curl)

```bash
curl -X POST "https://localhost:7001/api/products/1/photos" \
  -F "file=@/path/to/photo.jpg"
```

## Зберігання файлів

Файли зберігаються в `wwwroot/uploads/products/` з UUID-іменем.
URL фото повертається в кожній відповіді у полі `url`.
При видаленні фото — файл видаляється з диску автоматично.
Перше завантажене фото автоматично стає головним (`isMain: true`).

## EF Core команди

```bash
dotnet ef migrations add <Name>
dotnet ef database update
dotnet ef migrations list
dotnet ef migrations remove
```
