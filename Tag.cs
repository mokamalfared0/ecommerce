using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Api.Entities;

[Table("Tags")]
public class Tag
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("tag_id")]
    public int TagId { get; set; }

    [Required, StringLength(50)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    [Column("description")]
    public string? Description { get; set; }

    [StringLength(50)]
    [Column("css_class")]
    public string? CssClass { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [InverseProperty(nameof(ProductTag.Tag))]
    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
}