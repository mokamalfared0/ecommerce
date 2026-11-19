using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Api.Entities;

[Table("Orders")]
public class Order
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("order_id")]
    public int OrderId { get; set; }

    [Column("user_id")]
    //زائر بيشتري من غير ما يعمل حساب
    public int? UserId { get; set; }
    //بيربطوا العلاقة بدقة بين جدول الـوردرز وجدول الـيوزيرز من الناحيتين
    [ForeignKey(nameof(UserId)), InverseProperty(nameof(User.Orders))]
    public User? User { get; set; }

    [Required, StringLength(200)]
    [Column("shipping_full_name")]
    public string ShippingFullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Column("shipping_phone")]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required, StringLength(500)]
    [Column("shipping_address")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)"), Range(typeof(decimal), "0", "99999999.99")]
    public decimal Subtotal { get; set; }

    [Column("shipping_cost", TypeName = "decimal(10,2)")]
    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal ShippingCost { get; set; }

    [Column("total_amount", TypeName = "decimal(10,2)")]
    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal TotalAmount { get; set; }

    [Required, StringLength(20), RegularExpression("^(Pending|Processing|Shipped|Delivered|Cancel)$")]
    public string Status { get; set; } = "Pending";

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("order_date", TypeName = "datetime2")]
    public DateTime OrderDate { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? Notes { get; set; }

    [InverseProperty(nameof(OrderItem.Order))]
    
    //One-to-Many
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}