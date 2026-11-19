using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("Colors")]
//فريد ولا يتكرر أبدًا
[Index(nameof(Name), IsUnique = true)]
// SQL CHECK constraint: HexCode is NULL or a # followed by six hexadecimal characters.
public class Color
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("color_id")]
    public int ColorId { get; set; }

    [Required, StringLength(30)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(7, MinimumLength = 7), RegularExpression("^#[0-9A-Fa-f]{6}$")]
    [Column("hex_code")]
    public string? HexCode { get; set; }

    [StringLength(50)]
    [Column("css_class")]
    public string? CssClass { get; set; }

    //اللون الواحد مرتبط بأكتر من جدول
    
    [InverseProperty(nameof(ProductVariant.Color))]
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    [InverseProperty(nameof(ProductColor.Color))]
    public ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();
}