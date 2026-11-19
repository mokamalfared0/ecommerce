using Ecommerce.Api;
using Ecommerce.Api.Entities;
using Ecommerce.Api.Services;
using BRAND;
using PRODUCT;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var databasePath = Path.Combine(builder.Environment.ContentRootPath, "ecommerce.db");

// Add services to the container.
//إعداد حاوية الخدمات
builder.Services.AddControllers();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddScoped<BrandService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped(typeof(IEntityCrudService<>), typeof(EntityCrudService<>));
builder.Services.AddDbContext<EcommerceDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

//التجهيز التلقائي لقاعدة البيانات
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    await dbContext.Database.ExecuteSqlRawAsync(
        """
        CREATE TABLE IF NOT EXISTS "ProductImages" (
            "product_image_id" INTEGER NOT NULL CONSTRAINT "PK_ProductImages" PRIMARY KEY AUTOINCREMENT,
            "product_id" INTEGER NOT NULL,
            "image_name" TEXT NOT NULL CHECK(length("image_name") <= 100),
            "image_url" TEXT NOT NULL CHECK(length("image_url") <= 255),
            CONSTRAINT "FK_ProductImages_Products_product_id"
                FOREIGN KEY ("product_id") REFERENCES "Products" ("product_id") ON DELETE NO ACTION
        );
        """);
    await dbContext.Database.ExecuteSqlRawAsync(
        """
        CREATE INDEX IF NOT EXISTS "IX_ProductImages_ProductId"
        ON "ProductImages" ("product_id");
        """);

    var categories = new[]
    {
        "Robes",
        "T-shirts & Tops",
        "Pantalons",
        "Jupes",
        "Vestes & Manteaux",
        "Jeans",
        "Sportswear",
        "Maillots de bain",
        "Accessoires"
    };
    foreach (var categoryName in categories)
    {
        if (!await dbContext.Categories.AnyAsync(category => category.CategoryName == categoryName))
        {
            dbContext.Categories.Add(new Category { CategoryName = categoryName });
        }
    }

    var brands = new[] { "Nike", "Adidas", "Apple", "Samsung" };
    foreach (var brandName in brands)
    {
        if (!await dbContext.Brands.AnyAsync(brand => brand.BrandName == brandName))
        {
            dbContext.Brands.Add(new Brand { BrandName = brandName });
        }
    }

    var sizes = new[] { "XS", "S", "M", "L", "XL" };
    foreach (var sizeName in sizes)
    {
        if (!await dbContext.Sizes.AnyAsync(size => size.SizeName == sizeName))
        {
            dbContext.Sizes.Add(new Size { SizeName = sizeName });
        }
    }

    var colors = new[]
    {
        (Name: "Navy", HexCode: "#000080", CssClass: "navy"),
        (Name: "Green", HexCode: "#008000", CssClass: "green"),
        (Name: "Gray", HexCode: "#808080", CssClass: "gray"),
        (Name: "Aqua", HexCode: "#00FFFF", CssClass: "aqua"),
        (Name: "Orange", HexCode: "#FFA500", CssClass: "orange"),
        (Name: "Purple", HexCode: "#800080", CssClass: "purple"),
        (Name: "Teal", HexCode: "#008080", CssClass: "teal"),
        (Name: "Black", HexCode: "#000000", CssClass: "black"),
        (Name: "Red", HexCode: "#FF0000", CssClass: "red"),
        (Name: "Yellow", HexCode: "#FFFF00", CssClass: "yellow"),
        (Name: "Dark Green", HexCode: "#006400", CssClass: "darkgreen"),
        (Name: "Maroon", HexCode: "#800000", CssClass: "maroon"),
        (Name: "White", HexCode: "#FFFFFF", CssClass: "white"),
        (Name: "Blue", HexCode: "#0000FF", CssClass: "blue"),
        (Name: "Pink", HexCode: "#FFC0CB", CssClass: "pink"),
        (Name: "Brown", HexCode: "#A52A2A", CssClass: "brown"),
        (Name: "Silver", HexCode: "#C0C0C0", CssClass: "silver"),
        (Name: "Gold", HexCode: "#FFD700", CssClass: "gold"),
        (Name: "Beige", HexCode: "#F5F5DC", CssClass: "beige"),
        (Name: "Khaki", HexCode: "#F0E68C", CssClass: "khaki")
    };

    foreach (var color in colors)
    {
        if (!await dbContext.Colors.AnyAsync(existing => existing.Name == color.Name))
        {
            dbContext.Colors.Add(new Color
            {
                Name = color.Name,
                HexCode = color.HexCode,
                CssClass = color.CssClass
            });
        }
    }

    await dbContext.SaveChangesAsync();
}

// Configure the HTTP request pipeline.
//إدارة الملفات الثابتة والصور
var imagesDirectory = Path.Combine(builder.Environment.ContentRootPath, "Images");
Directory.CreateDirectory(imagesDirectory);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesDirectory),
    RequestPath = "/images"
});
//swaggerتفعيل الـ
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    c.RoutePrefix = "swagger";
});

app.MapGet("/", () => Results.Ok(new
{
    name = "Ecommerce API",
    products = "/api/products",
    openApi = "/openapi/v1.json"
})).ExcludeFromDescription();

app.UseAuthorization();

app.MapControllers();

app.Run();
