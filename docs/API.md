# API Reference

Base URL (development): `http://localhost:5090`

All request and response bodies are JSON unless noted. Enums are sent and returned as strings (`"CashOnDelivery"`, `"Shipped"` ...).

**Auth column**
- 🌐 public
- 🔒 any logged-in user (`Authorization: Bearer <token>`)
- 👑 admin only

## Contents

- [Conventions](#conventions)
- [Auth](#auth)
- [Account](#account)
- [Categories](#categories)
- [Products](#products)
- [Reviews](#reviews)
- [Cart](#cart)
- [Wishlist](#wishlist)
- [Delivery methods](#delivery-methods)
- [Orders](#orders)
- [Admin: orders](#admin-orders)
- [Admin: dashboard](#admin-dashboard)
- [Admin: users](#admin-users)
- [Admin: coupons](#admin-coupons)
- [Health](#health)

---

## Conventions

### Pagination

List endpoints accept `pageNumber` (default 1) and `pageSize` (default 10, max 50), and return:

```json
{
  "data": [ ... ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 36,
  "totalPages": 4,
  "hasNext": true,
  "hasPrevious": false
}
```

### Errors

Business errors use `ProblemDetails` with an extra `code`:

```json
{
  "type": "https://httpstatuses.io/404",
  "title": "Product not found.",
  "status": 404,
  "code": "Product.NotFound"
}
```

Validation errors return `400` with the failing fields:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Quantity": [ "'Quantity' must be between 1 and 100. You entered 0." ],
    "ProductId": [ "'Product Id' must be greater than '0'." ]
  }
}
```

| Status | Meaning |
|--------|---------|
| 400 | validation failed or the business rule was not met |
| 401 | missing / invalid token, wrong credentials |
| 402 | card payment declined |
| 403 | logged in but not allowed (wrong role, not your review ...) |
| 404 | resource not found |
| 409 | duplicate or conflicting data (or a concurrent stock update) |
| 423 | account locked |
| 429 | too many requests on auth endpoints |

---

## Auth

All auth endpoints are rate limited per IP.

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/register` | 🌐 | create an account and email a confirmation code |
| POST | `/api/auth/confirm-email` | 🌐 | confirm the email with the code |
| POST | `/api/auth/resend-confirmation-email` | 🌐 | send a new confirmation code |
| POST | `/api/auth/login` | 🌐 | get access + refresh tokens |
| POST | `/api/auth/refresh` | 🌐 | exchange an expired token + refresh token for a new pair |
| POST | `/api/auth/revoke-refresh-token` | 🌐 | revoke a refresh token (logout) |
| POST | `/api/auth/forgot-password` | 🌐 | email a reset code |
| POST | `/api/auth/reset-password` | 🌐 | set a new password with the code |

### Register

```http
POST /api/auth/register
```
```json
{
  "firstName": "Ahmed",
  "lastName": "Ali",
  "email": "ahmed@test.com",
  "password": "Pass@1234",
  "gender": "Male"
}
```

The password needs at least 8 characters with upper case, lower case, a digit and a special character. `gender` is optional (`Male` / `Female`).

`200` → `{ "message": "Account created, check your email to confirm it." }`
`409` → email already registered

### Confirm email

```json
{ "userId": "5a996b49-...", "code": "Q2ZESjhB..." }
```

Both values are in the confirmation email.

### Login

```json
{ "email": "sara.mahmoud@example.com", "password": "Customer@123" }
```

`200`
```json
{
  "id": "5a996b49-2be6-4663-97f8-a232fd463fee",
  "email": "sara.mahmoud@example.com",
  "firstName": "Sara",
  "lastName": "Mahmoud",
  "roles": [ "Customer" ],
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresIn": 1800,
  "refreshToken": "7tpKqiTCBTLgf2ZG...",
  "refreshTokenExpiration": "2026-12-22T12:35:31.3567858Z"
}
```

`401` wrong credentials or email not confirmed · `423` locked (5 failed attempts = 5 minutes)

### Refresh / revoke

```json
{ "token": "<access token, can be expired>", "refreshToken": "<refresh token>" }
```

Refresh returns the same shape as login. The old refresh token stops working.

### Forgot / reset password

```json
{ "email": "ahmed@test.com" }
```
```json
{ "email": "ahmed@test.com", "code": "<code from email>", "newPassword": "NewPass@123" }
```

Forgot password always returns `200`, so it doesn't reveal which emails exist.

---

## Account

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/account/profile` | 🔒 | current user profile |
| PUT | `/api/account/profile` | 🔒 | update name, phone, gender |
| PUT | `/api/account/change-password` | 🔒 | change password |
| POST | `/api/account/profile-picture` | 🔒 | upload picture (`multipart/form-data`, field `file`, jpg/png/webp, max 2MB) |
| GET | `/api/account/addresses` | 🔒 | list addresses (default first) |
| POST | `/api/account/addresses` | 🔒 | add address |
| PUT | `/api/account/addresses/{id}` | 🔒 | update address |
| DELETE | `/api/account/addresses/{id}` | 🔒 | delete address |

### Update profile

```json
{ "firstName": "Ahmed", "lastName": "Hassan", "phoneNumber": "01012345678", "gender": "Male" }
```

### Change password

```json
{ "currentPassword": "Pass@1234", "newPassword": "Other@1234" }
```

### Address

```json
{
  "fullName": "Sara Mahmoud",
  "phoneNumber": "01032496474",
  "street": "35 Gamal Abdel Nasser St",
  "city": "Cairo",
  "state": null,
  "postalCode": null,
  "isDefault": true
}
```

The first address is always the default. Setting `isDefault: true` on another one moves the default to it.

---

## Categories

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/categories` | 🌐 | all categories with active product count |
| GET | `/api/categories/{id}` | 🌐 | one category |
| POST | `/api/categories` | 👑 | create |
| PUT | `/api/categories/{id}` | 👑 | update |
| DELETE | `/api/categories/{id}` | 👑 | delete (`409` if it has products) |

```json
{ "name": "Sports", "description": "Fitness equipment and outdoor gear" }
```

Response:
```json
{ "id": 5, "name": "Sports", "description": "Fitness equipment and outdoor gear", "productsCount": 5 }
```

---

## Products

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/products` | 🌐 | search / filter / sort, paginated |
| GET | `/api/products/{id}` | 🌐 | product details |
| POST | `/api/products` | 👑 | create (`multipart/form-data`) |
| PUT | `/api/products/{id}` | 👑 | update (`multipart/form-data`). New photos are added to the existing ones |
| DELETE | `/api/products/{id}` | 👑 | delete (`409` if it has orders, deactivate it instead) |
| DELETE | `/api/products/{id}/photos/{photoId}` | 👑 | delete one photo |

### Query parameters

| Param | Example | Notes |
|-------|---------|-------|
| `search` | `shoes` | matches name or description |
| `categoryId` | `2` | |
| `minPrice` / `maxPrice` | `100` / `3000` | |
| `inStock` | `true` | only products with stock > 0 |
| `sort` | `price_asc` | `price_asc`, `price_desc`, `newest` (default), `rating`, `name` |
| `pageNumber` / `pageSize` | `1` / `10` | |
| `includeInactive` | `true` | admins only |

```http
GET /api/products?search=shoes&minPrice=100&maxPrice=3000&sort=price_asc&pageSize=10
```

### Product response

```json
{
  "id": 2,
  "name": "Smart Watch",
  "description": "Fitness tracking, heart rate monitor and notifications.",
  "price": 2400.0,
  "oldPrice": null,
  "stock": 12,
  "isActive": true,
  "averageRating": 5,
  "reviewsCount": 1,
  "categoryId": 1,
  "categoryName": "Electronics",
  "photos": [
    { "id": 2, "imageName": "seed/products/smart-watch.jpg" }
  ],
  "createdAt": "2026-10-16T12:34:00.1339374"
}
```

Images are served as static files: `http://localhost:5090/seed/products/smart-watch.jpg`.

### Create / update (form fields)

| Field | Type | Rules |
|-------|------|-------|
| `Name` | text | required, max 150 |
| `Description` | text | required, max 2000 |
| `Price` | number | > 0 |
| `OldPrice` | number | optional, must be greater than `Price` |
| `Stock` | int | >= 0 |
| `CategoryId` | int | must exist |
| `IsActive` | bool | default `true` |
| `Photos` | files | optional, up to 6, jpg/png/gif/webp, max 5MB each |

---

## Reviews

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/products/{productId}/reviews` | 🌐 | paginated reviews |
| POST | `/api/products/{productId}/reviews` | 🔒 | add a review (only after a delivered order with this product, one per user) |
| PUT | `/api/products/{productId}/reviews/{id}` | 🔒 | edit own review |
| DELETE | `/api/products/{productId}/reviews/{id}` | 🔒 | delete own review (admins can delete any) |

```json
{ "rating": 4, "comment": "Good quality" }
```

Response item:
```json
{
  "id": 15,
  "rating": 3,
  "comment": "Fast delivery and good packaging.",
  "userId": "d7100cf8-adb7-401a-80ab-6225d4956df0",
  "userName": "Laila Mostafa",
  "createdAt": "2026-10-29T14:34:01.2435687"
}
```

The product's `averageRating` and `reviewsCount` are updated on every change.

---

## Cart

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/cart` | 🔒 | current cart |
| POST | `/api/cart/items` | 🔒 | add product (adds to the quantity if it's already in the cart) |
| PUT | `/api/cart/items/{productId}` | 🔒 | set quantity |
| DELETE | `/api/cart/items/{productId}` | 🔒 | remove product |
| DELETE | `/api/cart` | 🔒 | clear cart |
| POST | `/api/cart/apply-coupon` | 🔒 | preview a coupon on the current cart |

```json
{ "productId": 5, "quantity": 2 }
```

Response:
```json
{
  "items": [
    {
      "productId": 5,
      "productName": "Cotton T-Shirt",
      "pictureUrl": "seed/products/cotton-t-shirt.jpg",
      "unitPrice": 299.0,
      "quantity": 2,
      "stock": 115,
      "lineTotal": 598.0
    }
  ],
  "totalItems": 2,
  "subtotal": 598.0
}
```

`400 Cart.OutOfStock` if the quantity is more than the available stock.

### Apply coupon

```json
{ "code": "WELCOME10" }
```
```json
{ "code": "WELCOME10", "subtotal": 900.0, "discount": 90.0, "totalAfterDiscount": 810.0 }
```

This only previews the discount. The coupon is actually used when you send `couponCode` while creating the order.

---

## Wishlist

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/wishlist` | 🔒 | list |
| POST | `/api/wishlist/{productId}` | 🔒 | add (`409` if already there) |
| DELETE | `/api/wishlist/{productId}` | 🔒 | remove |

```json
[
  {
    "productId": 9,
    "name": "Coffee Maker",
    "price": 1650.0,
    "pictureUrl": "seed/products/coffee-maker.jpg",
    "inStock": true,
    "addedAt": "2026-12-08T12:34:01.25"
  }
]
```

---

## Delivery methods

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/delivery-methods` | 🌐 | list (cheapest first) |
| GET | `/api/delivery-methods/{id}` | 🌐 | one |
| POST | `/api/delivery-methods` | 👑 | create |
| PUT | `/api/delivery-methods/{id}` | 👑 | update |
| DELETE | `/api/delivery-methods/{id}` | 👑 | delete (`409` if used by orders) |

```json
{ "name": "Express", "description": "Fast delivery", "deliveryTime": "1-2 days", "price": 100 }
```

---

## Orders

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/orders` | 🔒 | checkout the current cart |
| GET | `/api/orders` | 🔒 | my orders (paginated, optional `status` filter) |
| GET | `/api/orders/{id}` | 🔒 | my order details |
| POST | `/api/orders/{id}/pay` | 🔒 | pay a card order |
| POST | `/api/orders/{id}/cancel` | 🔒 | cancel (only `Pending` or `Processing`) |

### Create order

```json
{
  "addressId": 4,
  "deliveryMethodId": 1,
  "paymentMethod": "CashOnDelivery",
  "couponCode": "WELCOME10"
}
```

`paymentMethod`: `CashOnDelivery` or `Card`.

Possible errors: `Cart.Empty`, `Address.NotFound`, `DeliveryMethod.NotFound`, `Product.Unavailable`, `Cart.OutOfStock`, `Coupon.Invalid`, `Coupon.MinAmount`.

`201`
```json
{
  "id": 28,
  "buyerEmail": "sara.mahmoud@example.com",
  "status": "Pending",
  "paymentMethod": "CashOnDelivery",
  "paymentStatus": "Pending",
  "shippingAddress": {
    "fullName": "Sara Mahmoud",
    "phoneNumber": "01032496474",
    "street": "35 Gamal Abdel Nasser St",
    "city": "Cairo",
    "state": null,
    "postalCode": null
  },
  "deliveryMethod": "Store Pickup",
  "couponCode": null,
  "subtotal": 2700.0,
  "discount": 0.0,
  "shippingCost": 0.0,
  "total": 2700.0,
  "createdAt": "2026-12-07T07:34:01.2467127",
  "updatedAt": null,
  "items": [
    {
      "productId": 8,
      "productName": "Non-stick Pan Set",
      "pictureUrl": "seed/products/non-stick-pan-set.jpg",
      "unitPrice": 1200.0,
      "quantity": 1,
      "lineTotal": 1200.0
    },
    {
      "productId": 11,
      "productName": "Clean Code",
      "pictureUrl": "seed/products/clean-code.jpg",
      "unitPrice": 750.0,
      "quantity": 2,
      "lineTotal": 1500.0
    }
  ]
}
```

`total = subtotal - discount + shippingCost`

### Orders list item

```json
{
  "id": 28,
  "buyerEmail": "sara.mahmoud@example.com",
  "status": "Pending",
  "paymentStatus": "Pending",
  "total": 2700.0,
  "itemsCount": 3,
  "createdAt": "2026-12-07T07:34:01.2467127"
}
```

### Pay (mock card)

```json
{
  "cardHolder": "Sara Mahmoud",
  "cardNumber": "4242424242424242",
  "expiryMonth": 12,
  "expiryYear": 2028,
  "cvv": "123"
}
```

`200` returns the updated order (`paymentStatus: Paid`, `status: Processing`).
`402` card declined (numbers ending with `0002`) · `400` not a card order, already paid or cancelled.

---

## Admin: orders

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/admin/orders` | 👑 | all orders (paginated, optional `status`) |
| GET | `/api/admin/orders/{id}` | 👑 | any order |
| PUT | `/api/admin/orders/{id}/status` | 👑 | change status |

```json
{ "status": "Shipped" }
```

Allowed transitions:

| From | To |
|------|----|
| Pending | Processing, Cancelled |
| Processing | Shipped, Cancelled |
| Shipped | Delivered |

Card orders must be paid before moving to `Processing`. Cancelling restores stock and refunds paid orders. The customer gets an email on every change.

---

## Admin: dashboard

```http
GET /api/admin/dashboard
```

```json
{
  "totalUsers": 9,
  "totalProducts": 36,
  "totalOrders": 40,
  "totalRevenue": 122563.0,
  "ordersByStatus": {
    "Pending": 2,
    "Processing": 3,
    "Shipped": 1,
    "Delivered": 30,
    "Cancelled": 4
  },
  "topProducts": [
    {
      "productId": 15,
      "name": "Gaming Mouse",
      "quantitySold": 7,
      "revenue": 4760.0
    }
  ],
  "lowStockProducts": [
    {
      "productId": 28,
      "name": "Rich Dad Poor Dad",
      "stock": 2
    }
  ],
  "monthlySales": [
    {
      "year": 2026,
      "month": 12,
      "orders": 2,
      "revenue": 6100.0
    }
  ]
}
```

- `totalRevenue` counts paid orders only.
- `topProducts` excludes cancelled orders (top 5).
- `lowStockProducts` shows stock of 5 or less.
- `monthlySales` covers the last 6 months, including empty months.

---

## Admin: users

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/users?search=ahmed` | 👑 | paginated users |
| GET | `/api/users/{id}` | 👑 | one user |
| PUT | `/api/users/{id}/toggle-lock` | 👑 | lock / unlock (locking revokes the user's refresh tokens) |

```json
{
  "id": "5a996b49-...",
  "email": "sara.mahmoud@example.com",
  "firstName": "Sara",
  "lastName": "Mahmoud",
  "phoneNumber": "01032496474",
  "emailConfirmed": true,
  "isLocked": false,
  "roles": [ "Customer" ],
  "createdAt": "2026-06-20T12:34:00"
}
```

---

## Admin: coupons

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/coupons` | 👑 | list |
| GET | `/api/coupons/{id}` | 👑 | one |
| POST | `/api/coupons` | 👑 | create |
| PUT | `/api/coupons/{id}` | 👑 | update |
| DELETE | `/api/coupons/{id}` | 👑 | delete |

```json
{
  "code": "SAVE10",
  "discountPercent": 10,
  "maxDiscount": 500,
  "minOrderAmount": 100,
  "expiresAt": "2027-06-01T00:00:00Z",
  "usageLimit": 100,
  "isActive": true
}
```

- Codes are stored in upper case and are unique.
- `discountPercent` is between 1 and 90. `maxDiscount` and `usageLimit` are optional.
- A coupon is valid when it is active, not expired and under its usage limit.

---

## Health

```http
GET /health
```

Returns `Healthy` when the API can reach the database.
