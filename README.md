# BLVCK DISTRICT — .NET Backend

ASP.NET Core 8 Web API + Entity Framework Core + SQL Server

The React storefront lives in a separate repo: [front](https://github.com/ahmednoaman35/front).

---

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 8 or later, with the ASP.NET Core 8 runtime
- SQL Server (the free Express edition is enough)
- Optional: Visual Studio 2022 or VS Code + C# extension

---

## Quick Start

### 1. Get the code

```bash
git clone https://github.com/ahmednoaman35/localBrand.git
cd localBrand
```

### 2. Create your local settings

Create `appsettings.Development.json` next to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=blvck_district;Trusted_Connection=True;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Secret": "REPLACE_WITH_A_LONG_RANDOM_STRING_OF_32_OR_MORE_CHARACTERS"
  },
  "Admin": {
    "Email": "admin@example.org",
    "Password": "CHOOSE_A_PASSWORD"
  }
}
```

- Change `Server` if your SQL Server instance has a different name.
- The API refuses to start if `Jwt:Secret` is missing or shorter than 32 bytes.
- The admin account is created on startup if no user has that email. Changing the password here later does not change an existing account.

This file is ignored by Git. Never commit real secrets.

### 3. Run the API

```bash
dotnet run
```

The database and its tables are created automatically on startup.

- API: http://localhost:5006 and https://localhost:7001
- Swagger UI (development only): http://localhost:5006/swagger

If HTTPS fails with a certificate error, run `dotnet dev-certs https --trust` once.

---

## Connecting the React app

Clone [front](https://github.com/ahmednoaman35/front), then run `npm install` and `npm start`. Its dev server runs on http://localhost:3000 and forwards API calls to port 5006, so start this API first.

---

## API Endpoints

Send the token from login or register as `Authorization: Bearer <token>`.

### Auth

Limited to 10 requests per minute per IP address.

| Method | URL                | Access | Description    |
|--------|--------------------|--------|----------------|
| POST   | /api/auth/register | Public | Create account |
| POST   | /api/auth/login    | Public | Get JWT token  |

### Products

| Method | URL                      | Access | Description                              |
|--------|--------------------------|--------|------------------------------------------|
| GET    | /api/products            | Public | List products                            |
| GET    | /api/products/{id}       | Public | Get one product                          |
| POST   | /api/products            | Admin  | Create product                           |
| PUT    | /api/products/{id}       | Admin  | Update product                           |
| DELETE | /api/products/{id}       | Admin  | Hide product (kept for old orders)       |
| POST   | /api/products/{id}/image | Admin  | Upload JPEG, PNG or WebP (5 MB max), form field `file` |

The list accepts `?category=tops` and `?sort=price_asc` or `price_desc`.
Categories: 1 Tops, 2 Bottoms, 3 Outerwear, 4 Headwear, 5 Accessories.

### Orders

| Method | URL                     | Access    | Description         |
|--------|-------------------------|-----------|---------------------|
| POST   | /api/orders             | Signed in | Place an order      |
| GET    | /api/orders             | Signed in | My orders           |
| GET    | /api/orders/{id}        | Signed in | One of my orders    |
| GET    | /api/orders/all         | Admin     | All orders          |
| PATCH  | /api/orders/{id}/status | Admin     | Change order status |

The status body is a JSON string: `"pending"`, `"confirmed"`, `"shipped"`, `"delivered"` or `"cancelled"`.
Cancelling is final and returns the stock.

### Users

| Method | URL           | Access    | Description    |
|--------|---------------|-----------|----------------|
| GET    | /api/users/me | Signed in | My profile     |
| PUT    | /api/users/me | Signed in | Update profile |

---

## Stock per size

Each size has its own stock. Example product body:

```json
{
  "name": "Oversized Tee",
  "price": 450,
  "stock": 0,
  "isFeatured": false,
  "categoryId": 1,
  "sizes": [
    { "size": "S", "stock": 5 },
    { "size": "M", "stock": 8 }
  ]
}
```

- For a product without sizes, send `"sizes": []` and use `stock`.
- When updating, a `null` stock keeps the current value. A size left out of `sizes` is removed.
- In responses, `stock` is the total across all sizes.

---

## Changing the database

After editing the models, install the EF tool once and add a migration:

```bash
dotnet tool install --global dotnet-ef --version 8.0.17
dotnet ef migrations add DescribeYourChange
```

Review the generated file. It is applied the next time the API starts.

---

## Deployment settings

Set these as environment variables on the server instead of storing them in the repo:

| Variable | Purpose |
|----------|---------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | Production database |
| `Jwt__Secret` | New random secret, 32+ characters |
| `Admin__Email`, `Admin__Password` | First admin account |
| `AllowedOrigins__0` | Storefront address, if it is on a different domain |

Uploaded images are stored in `wwwroot/uploads/products`, so keep that folder between deployments and back it up with the database.

---

## Project Structure

```
localBrand/
├── Controllers/       ← HTTP endpoints
├── Services/          ← Business logic
├── DTOs/              ← Request/response shapes and validation
├── Models/            ← Database entities
├── Data/              ← EF Core context
├── Migrations/        ← Database schema history
├── wwwroot/uploads/   ← Product images
├── appsettings.json   ← Shared settings (no secrets)
└── Program.cs         ← App startup
```
