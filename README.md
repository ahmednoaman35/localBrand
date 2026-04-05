# BLVCK DISTRICT — .NET Backend

ASP.NET Core 8 Web API + Entity Framework Core + MySQL

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- MySQL 8+ running locally (or use XAMPP / Docker)
- Optional: Visual Studio 2022 or VS Code + C# extension

---

## Quick Start

### 1. Open the project

```bash
cd BlvckDistrict.API
```

### 2. Configure your database

Open `appsettings.json` and update:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=blvck_district;User=root;Password=YOUR_PASSWORD_HERE;"
}
```

Also change the JWT secret to any long random string (32+ chars):
```json
"Jwt": {
  "Secret": "my-super-secret-key-change-this-now-1234"
}
```

### 3. Install dependencies

```bash
dotnet restore
```

### 4. Create the database + run migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This creates the `blvck_district` database in MySQL with all tables automatically.

### 5. Run the API

```bash
dotnet run
```

API will be live at:
- http://localhost:5000
- https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

---

## Project Structure

```
BlvckDistrict.API/
├── Controllers/          ← HTTP endpoints
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   ├── OrdersController.cs
│   └── UsersController.cs
│
├── Models/               ← EF Core database entities
│   ├── User.cs
│   ├── Product.cs
│   ├── Category.cs
│   └── Order.cs
│
├── DTOs/                 ← Request/response shapes
│   └── Dtos.cs
│
├── Services/             ← Business logic
│   ├── AuthService.cs
│   ├── ProductService.cs
│   ├── OrderService.cs
│   └── UserService.cs
│
├── Data/
│   └── AppDbContext.cs   ← EF Core + MySQL connection
│
├── appsettings.json      ← Config (DB, JWT)
└── Program.cs            ← App bootstrap
```

---

## API Endpoints

### Auth
| Method | URL                  | Auth     | Description     |
|--------|----------------------|----------|-----------------|
| POST   | /api/auth/register   | Public   | Create account  |
| POST   | /api/auth/login      | Public   | Get JWT token   |

### Products
| Method | URL                       | Auth     | Description          |
|--------|---------------------------|----------|----------------------|
| GET    | /api/products             | Public   | List all products    |
| GET    | /api/products?category=tops&sort=price_asc | Public | Filter + sort |
| GET    | /api/products/{id}        | Public   | Get single product  |
| POST   | /api/products             | Admin    | Create product      |
| PUT    | /api/products/{id}        | Admin    | Update product      |
| DELETE | /api/products/{id}        | Admin    | Delete product      |
| POST   | /api/products/{id}/image  | Admin    | Upload image        |

### Orders
| Method | URL                       | Auth     | Description          |
|--------|---------------------------|----------|----------------------|
| POST   | /api/orders               | User     | Place an order       |
| GET    | /api/orders               | User     | My orders            |
| GET    | /api/orders/{id}          | User     | Single order         |
| PATCH  | /api/orders/{id}/status   | Admin    | Update order status  |

### Users
| Method | URL            | Auth | Description    |
|--------|----------------|------|----------------|
| GET    | /api/users/me  | User | My profile     |
| PUT    | /api/users/me  | User | Update profile |

---

## Connecting to React

In your React project, update `src/data/products.js` to fetch from the API instead of using hardcoded data:

```js
// src/api.js
const BASE_URL = 'http://localhost:5000/api';

export async function getProducts(category, sort) {
  const params = new URLSearchParams();
  if (category && category !== 'All') params.append('category', category.toLowerCase());
  if (sort) params.append('sort', sort);

  const res = await fetch(`${BASE_URL}/products?${params}`);
  return res.json();
}

export async function login(email, password) {
  const res = await fetch(`${BASE_URL}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password })
  });
  return res.json();  // returns { token, name, email, role }
}

export async function createOrder(orderData, token) {
  const res = await fetch(`${BASE_URL}/orders`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify(orderData)
  });
  return res.json();
}
```

---

## Making yourself an admin

After registering your account, run this SQL directly in MySQL:

```sql
UPDATE Users SET Role = 'admin' WHERE Email = 'your@email.com';
```

---

## Packages used

| Package | Purpose |
|---------|---------|
| `Pomelo.EntityFrameworkCore.MySql` | MySQL driver for EF Core |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT auth |
| `BCrypt.Net-Next` | Password hashing |
| `FluentValidation.AspNetCore` | Request validation |
