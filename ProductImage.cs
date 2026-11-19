using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("ProductImages")]
[Index(nameof(ProductId))]
public sealed class ProductImage
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("product_image_id")]
    public int ProductImageId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId)), InverseProperty(nameof(Product.ProductImages))]
    public Product Product { get; set; } = null!;

    [Required, StringLength(100)]
    [Column("image_name")]
    public string ImageName { get; set; } = string.Empty;

    [Required, StringLength(255)]
    [Column("image_url")]
    public string ImageUrl { get; set; } = string.Empty;
}
