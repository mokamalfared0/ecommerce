using Ecommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api;

public sealed class EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : DbContext(options)
{
    //كل الجداول متعرفة بوضوح تام هناعشان الـيونتيتى يقدر يتعامل معاها كأنها قوائم في اللغة
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Color> Colors => Set<Color>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<ProductColor> ProductColors => Set<ProductColor>();
    public DbSet<PromotionProduct> PromotionProducts => Set<PromotionProduct>();
    public DbSet<ProductTag> ProductTags => Set<ProductTag>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //بنحدد قيم ثابتة تلقائية لو المستخدم ما بعتهاش
        modelBuilder.Entity<User>().Property(user => user.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Category>().Property(category => category.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Brand>().Property(brand => brand.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Size>().Property(size => size.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Promotion>().Property(promotion => promotion.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Tag>().Property(tag => tag.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<NewsletterSubscriber>().Property(subscriber => subscriber.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Banner>().Property(banner => banner.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Banner>().Property(banner => banner.DisplayOrder).HasDefaultValue(0);
        modelBuilder.Entity<Product>().Property(product => product.IsFeatured).HasDefaultValue(false);
        modelBuilder.Entity<Product>().Property(product => product.IsSale).HasDefaultValue(false);
        modelBuilder.Entity<Product>().Property(product => product.IsNew).HasDefaultValue(false);
        modelBuilder.Entity<ProductVariant>().Property(variant => variant.StockQuantity).HasDefaultValue(0);
        modelBuilder.Entity<Order>().Property(order => order.ShippingCost).HasDefaultValue(0m);
        modelBuilder.Entity<Order>().Property(order => order.Status).HasDefaultValue("Pending");
        modelBuilder.Entity<OrderItem>().Property(item => item.DiscountAmount).HasDefaultValue(0m);

        //Check Constraints & Fluent API
        modelBuilder.Entity<NewsletterSubscriber>()
            .Property(subscriber => subscriber.SubscribedAt)
            .HasColumnType("TEXT")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        modelBuilder.Entity<Order>()
            .Property(order => order.OrderDate)
            .HasColumnType("TEXT")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        modelBuilder.Entity<Product>().Property(product => product.Description).HasColumnType("TEXT");
        modelBuilder.Entity<Order>().Property(order => order.Notes).HasColumnType("TEXT");

        modelBuilder.Entity<Promotion>().ToTable("Promotions", table =>
        {
            table.HasCheckConstraint(
                "CK_Promotions_DiscountPercent",
                "\"DiscountPercent\" > 0 AND \"DiscountPercent\" <= 100");
            table.HasCheckConstraint(
                "CK_Promotions_Dates",
                "\"EndDate\" >= \"StartDate\"");
        });

        modelBuilder.Entity<Banner>().ToTable("Banners", table =>
            table.HasCheckConstraint("CK_Banners_DisplayOrder", "\"display_order\" >= 0"));

        modelBuilder.Entity<Color>().ToTable("Colors", table =>
            table.HasCheckConstraint(
                "CK_Colors_HexCode",
                "\"hex_code\" IS NULL OR (length(\"hex_code\") = 7 AND " +
                "substr(\"hex_code\", 1, 1) = '#' AND " +
                "substr(\"hex_code\", 2, 6) NOT GLOB '*[^0-9A-Fa-f]*')"));

        modelBuilder.Entity<Product>().ToTable("Products", table =>
            table.HasCheckConstraint("CK_Products_Price", "\"price\" >= 0"));

        modelBuilder.Entity<ProductVariant>().ToTable("ProductVariants", table =>
            table.HasCheckConstraint("CK_ProductVariants_Stock", "\"stock_quantity\" >= 0"));

        modelBuilder.Entity<ProductVariant>()
            .HasIndex(variant => new { variant.ProductId, variant.SizeId })
            .IsUnique()
            .HasFilter("\"size_id\" IS NOT NULL AND \"color_id\" IS NULL");
        modelBuilder.Entity<ProductVariant>()
            .HasIndex(variant => new { variant.ProductId, variant.ColorId })
            .IsUnique()
            .HasFilter("\"size_id\" IS NULL AND \"color_id\" IS NOT NULL");
        modelBuilder.Entity<ProductVariant>()
            .HasIndex(variant => variant.ProductId)
            .IsUnique()
            .HasFilter("\"size_id\" IS NULL AND \"color_id\" IS NULL");

        modelBuilder.Entity<Order>().ToTable("Orders", table =>
        {
            table.HasCheckConstraint("CK_Orders_Subtotal", "\"Subtotal\" >= 0");
            table.HasCheckConstraint("CK_Orders_ShippingCost", "\"shipping_cost\" >= 0");
            table.HasCheckConstraint("CK_Orders_TotalAmount", "\"total_amount\" >= 0");
            table.HasCheckConstraint(
                "CK_Orders_Status",
                "\"Status\" IN ('Pending', 'Processing', 'Shipped', 'Delivered', 'Cancel')");
        });

        modelBuilder.Entity<OrderItem>().ToTable("OrderItems", table =>
        {
            table.HasCheckConstraint("CK_OrderItems_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_OrderItems_Price", "\"Price\" >= 0");
            table.HasCheckConstraint("CK_OrderItems_DiscountAmount", "\"discount_amount\" >= 0");
            table.HasCheckConstraint(
                "CK_OrderItems_Discount",
                "\"discount_amount\" <= \"Price\" * \"Quantity\"");
        });

        ConfigureStringLengthChecks<User>(modelBuilder, "Users", ("Email", 100), ("FullName", 200), ("Phone", 20), ("Address", 300));
        ConfigureStringLengthChecks<Category>(modelBuilder, "Categories", ("CategoryName", 100));
        ConfigureStringLengthChecks<Brand>(modelBuilder, "Brands", ("BrandName", 100));
        ConfigureStringLengthChecks<Size>(modelBuilder, "Sizes", ("SizeName", 10));
        ConfigureStringLengthChecks<Promotion>(modelBuilder, "Promotions", ("PromotionName", 200));
        ConfigureStringLengthChecks<Tag>(modelBuilder, "Tags", ("name", 50), ("description", 255), ("css_class", 50));
        ConfigureStringLengthChecks<NewsletterSubscriber>(modelBuilder, "NewsletterSubscribers", ("email", 100));
        ConfigureStringLengthChecks<Banner>(modelBuilder, "Banners", ("title", 100), ("subtitle", 255), ("image_url", 255), ("button_text", 50), ("button_url", 255));
        ConfigureStringLengthChecks<Color>(modelBuilder, "Colors", ("name", 30), ("hex_code", 7), ("css_class", 50));
        ConfigureStringLengthChecks<Product>(modelBuilder, "Products", ("name", 100), ("sku", 50));
        ConfigureStringLengthChecks<ProductVariant>(modelBuilder, "ProductVariants", ("Sku", 50));
        ConfigureStringLengthChecks<Order>(modelBuilder, "Orders", ("shipping_full_name", 200), ("shipping_phone", 20), ("shipping_address", 500), ("Status", 20));
        
        //حماية الحذف
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }

    private static void ConfigureStringLengthChecks<TEntity>(
        ModelBuilder modelBuilder,
        string tableName,
        params (string Column, int MaxLength)[] columns)
        where TEntity : class
    {
        modelBuilder.Entity<TEntity>().ToTable(tableName, table =>
        {
            foreach (var (column, maxLength) in columns)
            {
                table.HasCheckConstraint(
                    $"CK_{tableName}_{column}_Length",
                    $"\"{column}\" IS NULL OR length(\"{column}\") <= {maxLength}");
            }
        });
    }
}