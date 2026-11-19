using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Api.Entities;

[Table("Promotions")]
// SQL CHECK constraints: DiscountPercent > 0 AND DiscountPercent <= 100; EndDate >= StartDate.
public class Promotion
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("PromotionID")]
    public int PromotionId { get; set; }

    [Required, StringLength(200)]
    public string PromotionName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(5,2)"), Range(typeof(decimal), "0.01", "100")]
    public decimal DiscountPercent { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    [InverseProperty(nameof(PromotionProduct.Promotion))]
    public ICollection<PromotionProduct> PromotionProducts { get; set; } = new List<PromotionProduct>();
}