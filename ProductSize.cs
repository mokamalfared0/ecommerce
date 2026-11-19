using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("ProductSizes")]
[Index(nameof(ProductId), nameof(SizeId), IsUnique = true)]
public class ProductSize
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("product_size_id")]
    public int ProductSizeId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId)), InverseProperty(nameof(Product.ProductSizes))]
    public Product Product { get; set; } = null!;

    [Column("size_id")]
    public int SizeId { get; set; }

    [ForeignKey(nameof(SizeId)), InverseProperty(nameof(Size.ProductSizes))]
    public Size Size { get; set; } = null!;
}