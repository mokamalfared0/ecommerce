using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("Products")]
[Index(nameof(Sku), IsUnique = true)]
public class Product
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("product_id")]
    public int ProductId { get; set; }

    [Required, StringLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description", TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [StringLength(50)]
    [Column("sku")]
    public string? Sku { get; set; }

    [Column(TypeName = "decimal(10,2)"), Range(typeof(decimal), "0", "99999999.99")]
    public decimal Price { get; set; }

    [Column("category_id")]
    public int CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId)), InverseProperty(nameof(Category.Products))]
    public Category Category { get; set; } = null!;

    [Column("brand_id")]
    public int BrandId { get; set; }

    [ForeignKey(nameof(BrandId)), InverseProperty(nameof(Brand.Products))]
    public Brand Brand { get; set; } = null!;

    [Column("is_featured")]
    public bool IsFeatured { get; set; }

    [Column("is_sale")]
    public bool IsSale { get; set; }

    [Column("is_new")]
    public bool IsNew { get; set; }

    //شبكة العلاقات المتشعبة
    [InverseProperty(nameof(ProductVariant.Product))]
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    [InverseProperty(nameof(ProductSize.Product))]
    public ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();

    [InverseProperty(nameof(ProductColor.Product))]
    public ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();

    [InverseProperty(nameof(PromotionProduct.Product))]
    public ICollection<PromotionProduct> PromotionProducts { get; set; } = new List<PromotionProduct>();

    [InverseProperty(nameof(ProductTag.Product))]
    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();

    [InverseProperty(nameof(ProductImage.Product))]
    public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}