using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("Sizes")]
[Index(nameof(SizeName), IsUnique = true)]
public class Size
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("SizeID")]
    public int SizeId { get; set; }

    [Required, StringLength(10)]
    public string SizeName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    [InverseProperty(nameof(ProductVariant.Size))]
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    [InverseProperty(nameof(ProductSize.Size))]
    public ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
}