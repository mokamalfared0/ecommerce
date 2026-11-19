//ده بيعتبر "النسخة البرمجية أو الممثل" لجدول قاعدة البيانات جوه كود
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Api.Entities;

[Table("Categories")]
public class Category
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("CategoryID")]
    public int CategoryId { get; set; }

    [Required, StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    //القسم الواحد جواه مجموعة منتجات
    [InverseProperty(nameof(Product.Category))]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}