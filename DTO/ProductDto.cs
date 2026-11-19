using System.ComponentModel.DataAnnotations;
using Ecommerce.Api.Entities;

namespace DTO;

public sealed record ProductDto : IEntityDto<Product, ProductDto>
{
    public int ProductId { get; init; }
    int IEntityDto<Product, ProductDto>.Id => ProductId;

    [Required, StringLength(100)]
    public required string Name { get; init; }

    public string? Description { get; init; }

    [StringLength(50)]
    public string? Sku { get; init; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal Price { get; init; }

    public int CategoryId { get; init; }
    public int BrandId { get; init; }
    public bool IsFeatured { get; init; }
    public bool IsSale { get; init; }
    public bool IsNew { get; init; }
    public IList<ProductColorDto>? ProductColors { get; init; }
    public IList<ProductSizeDto>? ProductSizes { get; init; }

    public Product ToEntity() => new()
    {
        Name = Name,
        Description = Description,
        Sku = Sku,
        Price = Price,
        CategoryId = CategoryId,
        BrandId = BrandId,
        IsFeatured = IsFeatured,
        IsSale = IsSale,
        IsNew = IsNew
    };

    public void ApplyTo(Product entity)
    {
        entity.Name = Name;
        entity.Description = Description;
        entity.Sku = Sku;
        entity.Price = Price;
        entity.CategoryId = CategoryId;
        entity.BrandId = BrandId;
        entity.IsFeatured = IsFeatured;
        entity.IsSale = IsSale;
        entity.IsNew = IsNew;
    }

    public static ProductDto FromEntity(Product entity) => new()
    {
        ProductId = entity.ProductId,
        Name = entity.Name,
        Description = entity.Description,
        Sku = entity.Sku,
        Price = entity.Price,
        CategoryId = entity.CategoryId,
        BrandId = entity.BrandId,
        IsFeatured = entity.IsFeatured,
        IsSale = entity.IsSale,
        IsNew = entity.IsNew,
        ProductColors = entity.ProductColors?
            .Select(ProductColorDto.FromEntity)
            .ToList(),
        ProductSizes = entity.ProductSizes?
            .Select(ProductSizeDto.FromEntity)
            .ToList()
    };
}
