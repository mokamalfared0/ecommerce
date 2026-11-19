using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("ProductVariants")]
[Index(nameof(Sku), IsUnique = true)]
[Index(nameof(ProductId), nameof(SizeId), nameof(ColorId), IsUnique = true)]
public class ProductVariant
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("variant_id")]
    public int VariantId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId)), InverseProperty(nameof(Product.ProductVariants))]
    public Product Product { get; set; } = null!;

    [Column("size_id")]
    public int? SizeId { get; set; }

    [ForeignKey(nameof(SizeId)), InverseProperty(nameof(Size.ProductVariants))]
    public Size? Size { get; set; }

    [Column("color_id")]
    public int? ColorId { get; set; }

    [ForeignKey(nameof(ColorId)), InverseProperty(nameof(Color.ProductVariants))]
    public Color? Color { get; set; }

    [Required, StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    [Column("stock_quantity")]
    public int StockQuantity { get; set; }

    [InverseProperty(nameof(OrderItem.ProductVariant))]
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}