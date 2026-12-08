# Ecom API

A RESTful e-commerce backend built with **ASP.NET Core 9**, **Entity Framework Core** and **SQL Server**.

It covers the full shopping flow: browsing products, cart, checkout with coupons and delivery options, payment, order tracking and reviews. It also includes an admin side for managing the store and viewing sales stats.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927)
![Tests](https://img.shields.io/badge/tests-46%20passing-brightgreen)

---

## Features

**Customers**
- Register with email confirmation, login with JWT + refresh tokens, forgot / reset password
- Profile, profile picture and multiple shipping addresses
- Browse products with search, filters (category, price range, in stock), sorting and pagination
- Cart and wishlist
- Checkout with delivery method and discount coupon
- Pay cash on delivery or by card (mock payment gateway)
- Track and cancel orders, with stock restored automatically on cancel
- Rate and review products after the order is delivered

**Admins**
- Manage categories, products (with multiple photos), delivery methods and coupons
- Move orders through their lifecycle (`Pending → Processing → Shipped → Delivered`)
- List users and lock / unlock accounts
- Dashboard: revenue, orders by status, best sellers, low stock and monthly sales

**Under the hood**
- Layered architecture (API / Service / Core / Infrastructure) with Repository and Unit of Work patterns
- Result pattern for business errors, with consistent `ProblemDetails` responses
- FluentValidation for every request
- Optimistic concurrency on product stock
- Rate limiting on auth endpoints, account lockout after failed logins
- Health check endpoint, Swagger with JWT support
- 46 unit and integration tests, with CI on GitHub Actions

## Tech stack

| | |
|---|---|
| Framework | ASP.NET Core 9 Web API |
| Database | SQL Server, EF Core 9 (code first) |
| Auth | ASP.NET Core Identity, JWT Bearer |
| Validation | FluentValidation |
| Mapping | Mapster |
| Email | MailKit (SMTP) |
| Docs | Swagger / OpenAPI |
| Tests | xUnit, WebApplicationFactory |

## Getting started

### Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express or Developer edition)

### 1. Clone

```bash
git clone https://github.com/Amr-Muhammed72/E-Commerce-.NET-9.git
cd E-Commerce-.NET-9
```

### 2. Set the JWT signing key

The key is not stored in the repo. Set it once with user secrets (any random string, at least 32 characters):

```bash
dotnet user-secrets set "Jwt:Key" "put-a-long-random-secret-key-here-123456" --project Ecom.API
```

### 3. Check the connection string

The default in `Ecom.API/appsettings.json` points to a local SQL Server instance:

```
Data Source=.;Database=Ecom_API;Integrated Security=True;Trust Server Certificate=True
```

Change it if you use LocalDB or a named instance.

### 4. Run

```bash
dotnet run --project Ecom.API
```

On the first run the app applies the migrations and seeds the database. Then open **http://localhost:5090/swagger**.

### Demo accounts

In development the database is filled with demo data: 36 products, 8 customers, 40 orders over the last 6 months, reviews, coupons and more.

| Role | Email | Password |
|------|-------|----------|
| Admin | `admin@ecom.com` | `Admin@12345` |
| Customer | `ahmed.hassan@example.com` | `Customer@123` |

The other customers follow the same pattern (`mona.adel@`, `omar.khaled@`, `sara.mahmoud@` ...) with the same password.

Coupons you can try: `WELCOME10`, and `BIG50` (orders over 3000).

To use your token in Swagger, call `POST /api/auth/login`, copy the `token`, click **Authorize** and paste it.

### Emails

Fill `MailSettings` in user secrets or appsettings (Gmail works with an app password). If no SMTP host is configured, emails are printed in the console log, so you can still copy confirmation and reset codes from there.

### Mock card payment

Any valid 16 digit card number is accepted. Card numbers ending with `0002` are declined, so you can test the failure case.

## Project structure

```
Ecom.API              → controllers, filters, middlewares, startup
Ecom.Core             → entities, DTOs, validators, interfaces, errors (no dependencies on infrastructure)
Ecom.Service          → business logic
Ecom.Infrastructure   → EF Core, repositories, identity, jwt, email, file storage, seeding
Ecom.Tests            → unit + integration tests
```

More details in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## API overview

| Area | Base route |
|------|------------|
| Auth | `/api/auth` |
| Account and addresses | `/api/account` |
| Categories | `/api/categories` |
| Products | `/api/products` |
| Reviews | `/api/products/{id}/reviews` |
| Cart | `/api/cart` |
| Wishlist | `/api/wishlist` |
| Delivery methods | `/api/delivery-methods` |
| Orders | `/api/orders` |
| Admin orders | `/api/admin/orders` |
| Dashboard | `/api/admin/dashboard` |
| Users | `/api/users` |
| Coupons | `/api/coupons` |

The full reference with request and response examples is in [docs/API.md](docs/API.md).

## Running the tests

```bash
dotnet test
```

The integration tests spin up the API in memory and run against a separate database (`Ecom_API_Tests`), which is recreated on every run, so your development data is never touched.

## Roadmap

- [ ] Real payment provider (Stripe)
- [ ] Redis caching for the product catalog
- [ ] Docker compose setup
- [ ] Frontend (Angular)
