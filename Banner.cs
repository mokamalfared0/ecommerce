//ده بيعتبر "النسخة البرمجية أو الممثل" لجدول قاعدة البيانات جوه كود
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Ecommerce.Api.Entities;

//الكلاس ده بيمثل جدول اسمه بانرز جوه قاعدة البيانات، وده بيمنع أي لخبطة في أسماء الجداول
[Table("Banners")]
public class Banner
{
    //[Key]: بيحدد إن الحقل ده هو المفتاح الأساسي (Primary Key) للجدول.
    //معناه إن قاعدة البيانات هي اللي هتولد رقمه تلقائياً
    //بيحدد إن اسم العمود جوه جدول الداتابيز الفعلي
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("banner_id")]
    public int BannerId { get; set; }

    [Required, StringLength(100)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(255)]
    [Column("subtitle")]
    public string? Subtitle { get; set; }

    [Required, StringLength(255)]
    [Column("image_url")]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(50)]
    [Column("button_text")]
    public string? ButtonText { get; set; }

    [StringLength(255)]
    [Column("button_url")]
    public string? ButtonUrl { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Range(0, int.MaxValue)]
    [Column("display_order")]
    public int DisplayOrder { get; set; }
}