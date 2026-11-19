using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("ProductColors")]
[Index(nameof(ProductId), nameof(ColorId), IsUnique = true)]
public class ProductColor
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("product_color_id")]
    public int ProductColorId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId)), InverseProperty(nameof(Product.ProductColors))]
    public Product Product { get; set; } = null!;

    [Column("color_id")]
    public int ColorId { get; set; }

    [ForeignKey(nameof(ColorId)), InverseProperty(nameof(Color.ProductColors))]
    public Color Color { get; set; } = null!;
}