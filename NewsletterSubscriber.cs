using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("NewsletterSubscribers")]
//لو نفس الشخص حاول يشترك تاني بنفس الإيميل، قاعدة البيانات هترفض وتمنع التكرار فوراً
[Index(nameof(Email), IsUnique = true)]
public class NewsletterSubscriber
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("subscriber_id")]
    public int SubscriberId { get; set; }

    [Required, StringLength(100)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("subscribed_at", TypeName = "datetime2")]
    public DateTime SubscribedAt { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}