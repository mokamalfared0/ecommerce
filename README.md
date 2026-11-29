# Ecommerce API

An ASP.NET Core Web API targeting **.NET 10**, designed with a modular architecture (`DAL`, `DTO`, `Services`, `Common`) and backed by **Entity Framework Core** with **SQLite**.

## Tech Stack & Architecture

- **Framework:** ASP.NET Core Web API (.NET 10)
- **ORM & Database:** Entity Framework Core + SQLite (`ecommerce.db`)
- **Documentation:** Swagger / OpenAPI
- **Solution Structure:**
  - `Ecommerce.Api` — Controllers, endpoints, file upload handlers, and configuration
  - `DTO` — Data Transfer Objects for clean API contracts
  - `DAL` — Data Access Layer and `EcommerceDbContext`
  - `Service` / `Services` — Business logic modules (e.g., `Brand`, `PRODUCT`)
  - `Common` — Shared utilities and helpers

## Getting Started

### Run the Project

```bash
dotnet run
```

The API listens on the URL printed in the terminal by `dotnet run`.

- **Swagger UI:** `/swagger` (or `/swagger/index.html`)
- **OpenAPI Specification:** `/openapi/v1.json`

## Database & Seeding

- On startup, **Entity Framework Core** automatically creates `ecommerce.db` in the project root, generates the schema for all SQL entities, and seeds initial brands (`Nike`, `Adidas`, `Apple`, and `Samsung`) if they do not already exist.
- Because SQLite stores date/time values as text and does not support SQL Server's fixed-precision `decimal` or `nvarchar(n)` types, the data model uses SQLite-compatible column types along with `CHECK` constraints for date validation, numeric bounds, and string lengths.
- **Note:** The `/api/products` endpoints are currently held in memory and reset when the application restarts; they are not yet backed by the SQLite database.

## API Endpoints

### Products (In-Memory)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/products` | List all products |
| `GET` | `/api/products/{id}` | Get a product by ID |
| `POST` | `/api/products` | Create a product (`name`, `description`, `price`, `stock`) |
| `PUT` | `/api/products/{id}` | Replace a product (`name`, `description`, `price`, `stock`) |
| `DELETE` | `/api/products/{id}` | Delete a product |

### SQLite Catalog & Core Resources

The following resources are stored in SQLite and support full CRUD operations:

- `/Banner` — `BannerId`, `Title`, `ImageUrl`, optional `Subtitle` / `ButtonText` / `ButtonUrl`, `IsActive`, `DisplayOrder`
- `/Category` — `CategoryId`, `CategoryName`, `IsActive`
- `/Color` — `ColorId`, `Name`, optional `HexCode` and `CssClass`
- `/Newsletter` — `SubscriberId`, `Email`, `SubscribedAt`, `IsActive`
- `/Order` — `OrderId`, optional `UserId`, shipping details, amounts, `Status`, `OrderDate`, optional `Notes`
- `/Promotion` — `PromotionId`, `PromotionName`, `DiscountPercent`, `StartDate`, `EndDate`, `IsActive`
- `/Size` — `SizeId`, `SizeName`, `IsActive`
- `/Tag` — `TagId`, `Name`, optional `Description` and `CssClass`, `IsActive`
- `/User` — `UserId`, `Email`, `FullName`, `Phone`, `Address`, `IsActive`

#### Request Conventions & Behavior

- **Collection & Item Routes:** Use `GET /Resource` and `POST /Resource` for collection operations, `GET /Resource/{id}` and `DELETE /Resource/{id}` for individual resources, and `PUT /Resource` (passing the resource ID in the JSON body) for updates.
- **HTTP Status Codes:** Create requests return `201 Created`; delete requests return `204 No Content`.
- **Domain Rules:** Deleting a newsletter subscriber unsubscribes them (`IsActive = false`), and deleting a user deactivates their account.
- **HTTP Test File:** Complete ready-to-run request examples are available in `Ecommerce.Api.http`.

## File Uploads

### Banner Images

- **Endpoint:** `POST /api/Upload/banner`
- **Content-Type:** `multipart/form-data`
- **Form Fields:** `file`, `imageName`
- **Details:** Accepts `JPG`, `JPEG`, `PNG`, and `GIF` files up to **5 MB** and saves them under `images/banners`. `imageName` may contain letters, numbers, hyphens, and underscores; existing files are not overwritten.

### Product Images

- **Endpoint:** `POST /api/Upload/product`
- **Content-Type:** `multipart/form-data`
- **Form Fields:** `image`, `image_name`, `product_id`
- **Details:** `product_id` must reference an existing product in the database. Accepts `JPG`, `JPEG`, `PNG`, and `GIF` files up to **5 MB**, saves them under `images/products/{product_id}`, associates them in the `ProductImages` table, and returns the product ID, image name, and image URL (e.g., `/images/products/1/front-view.jpg`).
