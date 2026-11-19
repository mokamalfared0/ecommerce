using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("ProductTags")]
[Index(nameof(ProductId), nameof(TagId), IsUnique = true)]
public class ProductTag
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("product_tag_id")]
    public int ProductTagId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId)), InverseProperty(nameof(Product.ProductTags))]
    public Product Product { get; set; } = null!;

    [Column("tag_id")]
    public int TagId { get; set; }

    [ForeignKey(nameof(TagId)), InverseProperty(nameof(Tag.ProductTags))]
    public Tag Tag { get; set; } = null!;
}