# Architecture

This document explains how the project is organized, how a request flows through it, and why some decisions were made.

## Layers

The solution is split into four projects, plus a test project. Dependencies always point inward, toward `Ecom.Core`.

```mermaid
flowchart LR
    API[Ecom.API] --> Service[Ecom.Service]
    API --> Infrastructure[Ecom.Infrastructure]
    Service --> Core[Ecom.Core]
    Infrastructure --> Core
    Tests[Ecom.Tests] --> API
```

| Project | Responsibility | Knows about |
|---------|----------------|-------------|
| **Ecom.Core** | Entities, DTOs (contracts), validators, repository and service interfaces, errors, `Result` type, mapping config | nothing but ASP.NET shared abstractions |
| **Ecom.Service** | Business rules: auth, catalog, cart, checkout, orders, reviews, dashboard | Core only |
| **Ecom.Infrastructure** | EF Core `DbContext`, configurations, migrations, repositories, Unit of Work, JWT, SMTP email, file storage, mock payment gateway, seeding | Core |
| **Ecom.API** | Controllers, auth setup, validation filter, exception handler, Swagger, rate limiting, startup | everything (composition root) |

Because the Service layer only works with interfaces from Core, it never touches EF Core directly, and the infrastructure can be swapped (another database, a real payment provider, cloud storage) without changing business code.

### Folder layout

```
Ecom.Core
├── Common            Result
├── Constants         Roles
├── Contracts         request / response DTOs + their validators, grouped by feature
├── Entities          Product, Category, Cart, Order ... (Identity/, Orders/)
├── Errors            Error record + one static class of errors per feature
├── Interfaces
│   ├── Repositories  IGenericRepository, IProductRepository, IUnitOfWork ...
│   ├── Services      IProductService, IOrderService ...
│   └── Providers     IJwtProvider, IEmailService, IPaymentService, IImageManagementService
├── Mapping           Mapster configuration
└── Settings          JwtOptions, MailSettings, AdminSettings

Ecom.Infrastructure
├── Data
│   ├── Configurations   Fluent API config per entity
│   └── Seed             DbInitializer, DemoDataSeeder
├── Migrations
├── Providers            JwtProvider, EmailService, MockPaymentService, ImageManagementService
└── Repositories         GenericRepository, specific repositories, UnitOfWork

Ecom.Service
├── Helpers              email templates, identity error mapping
└── Services             one service per feature

Ecom.API
├── Controllers
├── Extensions           Result → ProblemDetails, ClaimsPrincipal helpers
├── Filters              FluentValidation action filter
├── Middlewares          global exception handler
└── wwwroot              uploaded images + seed images
```

## Request flow

```mermaid
sequenceDiagram
    participant C as Client
    participant Ctrl as Controller
    participant V as ValidationFilter
    participant S as Service
    participant U as UnitOfWork / Repositories
    participant DB as SQL Server

    C->>Ctrl: HTTP request + JWT
    Ctrl->>V: model binding
    V-->>C: 400 ValidationProblem (if invalid)
    Ctrl->>S: call service
    S->>U: query / modify entities
    U->>DB: EF Core
    S-->>Ctrl: Result / Result<T>
    Ctrl-->>C: 200 / 201 / 204 or ProblemDetails
```

1. **Authentication**: the JWT bearer handler validates the token. Role checks are done with `[Authorize(Roles = ...)]`.
2. **Validation**: `ValidationFilter` finds the matching `IValidator<T>` for every action argument and returns a `400` with all errors before the action runs.
3. **Business logic**: services return a `Result` or `Result<T>` instead of throwing for expected failures (not found, out of stock, invalid coupon ...).
4. **Response**: controllers turn a failed result into `ProblemDetails` with the right status code and an error `code` (for example `Cart.OutOfStock`).
5. **Unexpected errors** are caught by `GlobalExceptionHandler`, logged, and returned as a generic `500`. Concurrency conflicts return `409`.

### Error response example

```json
{
  "type": "https://httpstatuses.io/400",
  "title": "Requested quantity is not available in stock.",
  "status": 400,
  "code": "Cart.OutOfStock"
}
```

## Data model

```mermaid
erDiagram
    ApplicationUser ||--o{ Address : has
    ApplicationUser ||--o{ RefreshToken : has
    ApplicationUser ||--o| Cart : owns
    ApplicationUser ||--o{ WishlistItem : saves
    ApplicationUser ||--o{ Order : places
    ApplicationUser ||--o{ Review : writes
    Category ||--o{ Product : contains
    Product ||--o{ Photo : has
    Product ||--o{ Review : receives
    Cart ||--o{ CartItem : contains
    CartItem }o--|| Product : references
    WishlistItem }o--|| Product : references
    Order ||--o{ OrderItem : contains
    Order }o--|| DeliveryMethod : uses
    Order ||--|| ShippingAddress : "ships to (owned)"
    Coupon }o..o{ Order : "applied by code"
```

Notes:
- **OrderItem** stores a snapshot of the product (name, price, picture), so old orders stay correct even if the product changes later.
- **ShippingAddress** is an owned type stored in the `Orders` table, copied from the user's address at checkout.
- **RefreshToken** is an owned collection of the user (`RefreshTokens` table).
- **Product.RowVersion** is a concurrency token. If two checkouts change the same stock at the same time, one of them gets a `409` instead of overselling.
- Enums (`OrderStatus`, `PaymentMethod`, `PaymentStatus`) are stored as strings for readability.
- A product that already has orders cannot be deleted. Deactivate it instead (`IsActive = false`).

## Order lifecycle

```mermaid
stateDiagram-v2
    [*] --> Pending: checkout
    Pending --> Processing: admin / card payment
    Pending --> Cancelled
    Processing --> Shipped
    Processing --> Cancelled
    Shipped --> Delivered
    Delivered --> [*]
    Cancelled --> [*]
```

| Step | What happens |
|------|--------------|
| Checkout | cart items validated (active product, enough stock), coupon validated, stock decreased, cart cleared, confirmation email sent |
| Card payment | order must be `Card` and unpaid. On success the payment becomes `Paid` and the order moves to `Processing` |
| Admin status update | only allowed transitions. Card orders can't be processed before being paid |
| Delivered | cash on delivery orders become `Paid` |
| Cancel | stock restored, coupon usage released, paid orders marked `Refunded` |

## Authentication

```mermaid
sequenceDiagram
    participant C as Client
    participant A as AuthController
    participant E as Email

    C->>A: POST /register
    A->>E: confirmation code
    C->>A: POST /confirm-email (userId, code)
    C->>A: POST /login
    A-->>C: access token (30 min) + refresh token (14 days)
    C->>A: POST /refresh (expired token + refresh token)
    A-->>C: new pair, old refresh token revoked
```

- Access tokens are short lived JWTs signed with HMAC-SHA256 and contain `sub`, `email`, names and `role` claims.
- Refresh tokens are random 64-byte values stored per user. They rotate on every refresh, and reusing an old one fails.
- Changing or resetting the password and locking a user revoke all of that user's active refresh tokens.
- 5 failed logins lock the account for 5 minutes. Auth endpoints are also rate limited per IP.

## Design decisions

**Result pattern instead of exceptions.** Not finding a product or running out of stock are normal outcomes, not exceptional ones. Returning `Result` keeps control flow explicit and exceptions are left for real failures.

**Repository + Unit of Work.** The generic repository covers simple CRUD. Specific repositories hold the heavier queries (product search, dashboard aggregations). The Unit of Work makes sure a whole use case, like checkout, is saved in one `SaveChanges` call, so it is atomic.

**Mapster** for mapping entities to DTOs, configured in one place (`MappingConfigurations`).

**Mock payment gateway** behind `IPaymentService`, so a real provider can be plugged in by adding a new implementation and changing one registration line.

**Seeding at startup.** `DbInitializer` applies migrations and seeds roles, the admin account, the catalog and delivery methods. In development, `DemoDataSeeder` also creates customers, orders, reviews and carts so the API can be explored right away.

## Testing

- **Unit tests** cover domain logic and validators (coupon discount rules, password rules, card expiry, pagination limits).
- **Integration tests** use `WebApplicationFactory` to host the real API in memory against a real SQL Server test database. They cover auth flows, authorization rules, product search and creation, and full order scenarios (COD lifecycle, coupons, card decline/pay/cancel, stock restore, reviews).
- The email service is replaced with a fake that captures messages, so tests can read confirmation and reset codes.
- CI runs the whole suite on every push using a SQL Server container (`.github/workflows/build.yml`).
