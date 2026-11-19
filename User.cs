using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Entities;

[Table("Users")]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), Column("UserID")]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    [InverseProperty(nameof(Order.User))]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}