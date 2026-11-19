# Ecommerce API

An ASP.NET Core Web API targeting .NET 10.

## Run

```bash
dotnet run
```

The API listens on the URL printed by `dotnet run`. Swagger UI is available at
`/swagger` (or `/swagger/index.html`), and the OpenAPI document is at
`/openapi/v1.json`.

## Database

On startup, Entity Framework Core creates `ecommerce.db` in the project root,
creates the schema for the SQL entities, and inserts the Nike, Adidas, Apple,
and Samsung brands if they do not already exist. The existing Products API
catalog remains in memory; its routes are not yet backed by this database.

SQLite stores date/time values as text and does not provide SQL Server's fixed-
precision decimal or `nvarchar(n)` types. The model uses SQLite-compatible
columns and check constraints for date, numeric, and string-length limits.

## Products

- `GET /api/products` lists products.
- `GET /api/products/{id}` gets a product.
- `POST /api/products` creates a product.
- `PUT /api/products/{id}` replaces a product.
- `DELETE /api/products/{id}` deletes a product.

Create and update requests accept `name`, `description`, `price`, and `stock`.
Products are held in memory and reset when the application restarts.

## Catalog endpoints

The following resources are stored in SQLite and support list, create, update,
retrieve-by-ID, and delete operations:

- `/Banner` (`BannerId`, `Title`, `ImageUrl`, optional subtitle/button fields,
  `IsActive`, and `DisplayOrder`)
- `/Category` (`CategoryId`, `CategoryName`, `IsActive`)
- `/Color` (`ColorId`, `Name`, optional `HexCode` and `CssClass`)
- `/Newsletter` (`SubscriberId`, `Email`, `SubscribedAt`, `IsActive`)
- `/Order` (`OrderId`, optional `UserId`, shipping details, amounts, `Status`,
  `OrderDate`, and optional `Notes`)
- `/Promotion` (`PromotionId`, `PromotionName`, `DiscountPercent`, `StartDate`,
  `EndDate`, `IsActive`)
- `/Size` (`SizeId`, `SizeName`, `IsActive`)
- `/Tag` (`TagId`, `Name`, optional `Description` and `CssClass`, `IsActive`)
- `/User` (`UserId`, `Email`, `FullName`, `Phone`, `Address`, `IsActive`)

Use `GET /Resource` and `POST /Resource` for collection operations,
`GET /Resource/{id}` and `DELETE /Resource/{id}` for individual resources, and
`PUT /Resource` with the resource's ID in the JSON body to update it. Create
requests return `201 Created`; deletes return `204 No Content`. Deleting a
newsletter subscriber unsubscribes them, and deleting a user deactivates the
account. The complete request examples are in `Ecommerce.Api.http`.

Banner image uploads use `POST /api/Upload/banner` as `multipart/form-data`
with `file` and `imageName` fields. JPG, JPEG, PNG, and GIF files up to 5 MB
are accepted and saved under `images/banners`. The image name may contain
letters, numbers, hyphens, and underscores; existing files are not overwritten.

Product image uploads use `POST /api/Upload/product` with `multipart/form-data`
fields `image`, `image_name`, and `product_id`. The product ID must identify an
existing database product. JPG, JPEG, PNG, and GIF files up to 5 MB are saved
under `images/products/{product_id}` and associated with the product in the
`ProductImages` table. The response includes the product ID, image name, and
image URL (for example, `/images/products/1/front-view.jpg`).