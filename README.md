# Ecom API

E-commerce REST API built with ASP.NET Core 9, EF Core and SQL Server.

## Features

- JWT auth with refresh tokens, email confirmation, forgot / reset password
- Roles (Admin, Customer), account lockout
- Products with photos, categories, search / filter / sort / pagination
- Cart, wishlist, saved addresses
- Orders with delivery methods and coupons, stock is reserved on checkout and restored on cancel
- Payment: cash on delivery or card (mock gateway)
- Reviews and ratings (only for delivered orders)
- Admin: orders management, users (lock / unlock), coupons, dashboard stats
- FluentValidation, global error handling (ProblemDetails), rate limiting on auth endpoints, health check

## Project structure

```
Ecom.API             controllers, middlewares, startup
Ecom.Core            entities, DTOs, validators, interfaces
Ecom.Infrastructure  EF Core, repositories, unit of work, jwt, email
Ecom.Service         business logic
Ecom.Tests           unit + integration tests
```

## Running locally

Requirements: .NET 9 SDK and SQL Server.

1. Check the connection string in `Ecom.API/appsettings.json`
2. Run the API, the database gets created and seeded automatically

```bash
dotnet run --project Ecom.API
```

Swagger: http://localhost:5090/swagger

Default admin (development only): `admin@ecom.com` / `Admin@12345`

### Emails

Fill `MailSettings` (e.g. gmail with an app password). If `Host` is empty the emails are written to the console log, so you can copy the confirmation code from there.

### Production settings

Don't keep secrets in appsettings, use user secrets or environment variables:

```bash
dotnet user-secrets set "Jwt:Key" "<at least 32 chars>" --project Ecom.API
dotnet user-secrets set "MailSettings:Password" "<password>" --project Ecom.API
```

### Mock card payment

Any valid 16 digit card works, cards ending with `0002` are declined.

## Tests

Integration tests use a separate database `Ecom_API_Tests` (recreated on every run).

```bash
dotnet test
```

## Main endpoints

| Area | Endpoints |
|------|-----------|
| Auth | `POST /api/auth/register`, `login`, `refresh`, `revoke-refresh-token`, `confirm-email`, `resend-confirmation-email`, `forgot-password`, `reset-password` |
| Account | `GET/PUT /api/account/profile`, `PUT change-password`, `POST profile-picture`, `/api/account/addresses` CRUD |
| Catalog | `/api/categories`, `/api/products`, `/api/products/{id}/reviews` |
| Shopping | `/api/cart`, `POST /api/cart/apply-coupon`, `/api/wishlist`, `/api/delivery-methods` |
| Orders | `POST /api/orders`, `GET /api/orders`, `POST /api/orders/{id}/pay`, `POST /api/orders/{id}/cancel` |
| Admin | `/api/admin/orders`, `/api/admin/dashboard`, `/api/users`, `/api/coupons` |
