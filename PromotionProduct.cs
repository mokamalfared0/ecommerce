using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("PromotionProducts")]
[Index(nameof(PromotionId), nameof(ProductId), IsUnique = true)]
public class PromotionProduct
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("promotion_product_id")]
    public int PromotionProductId { get; set; }

    [Column("promotion_id")]
    public int PromotionId { get; set; }

    [ForeignKey(nameof(PromotionId)), InverseProperty(nameof(Promotion.PromotionProducts))]
    public Promotion Promotion { get; set; } = null!;

    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId)), InverseProperty(nameof(Product.PromotionProducts))]
    public Product Product { get; set; } = null!;
}