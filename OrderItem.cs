using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Api.Entities;

[Table("OrderItems")]
// SQL CHECK constraint: DiscountAmount <= Price * Quantity.
public class OrderItem
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("order_item_id")]
    public int OrderItemId { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }
    //ربط عنصر الطلب بالطلب الأصلي
    [ForeignKey(nameof(OrderId)), InverseProperty(nameof(Order.OrderItems))]
    public Order Order { get; set; } = null!;

    [Column("variant_id")]
    public int VariantId { get; set; }
    //ربط عنصر الطلب بالمنتج
    [ForeignKey(nameof(VariantId)), InverseProperty(nameof(ProductVariant.OrderItems))]
    //Null-forgiving operator
    public ProductVariant ProductVariant { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)"), Range(typeof(decimal), "0", "99999999.99")]
    public decimal Price { get; set; }

    [Column("discount_amount", TypeName = "decimal(10,2)")]
    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal DiscountAmount { get; set; }
}