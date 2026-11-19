//ده بيعتبر "النسخة البرمجية أو الممثل" لجدول قاعدة البيانات جوه كود
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Ecommerce.Api.Entities;

[Table("Brands")]
public class Brand
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("BrandID")]
    public int BrandId { get; set; }

    [Required, StringLength(100)]
    public string BrandName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    //الماركة الواحدة جواها مجموعة من المنتجات
    [InverseProperty(nameof(Product.Brand))]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}