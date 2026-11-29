using System.ComponentModel.DataAnnotations;
using Ecommerce.Api.Entities;

namespace DTO;

//دي القالب أو الشروط الموحدة
public interface IEntityDto<TEntity, TDto>
    where TEntity : class
    where TDto : IEntityDto<TEntity, TDto>
{
    //رقم تعريفى موحد 
    int Id { get; }
    //إلى جدول قاعدة بيانات dto دالة عشان تحول
    TEntity ToEntity();
    //عشان تاخد التعديلات وتلصقها في السجل القديم أثناء الـتحديث
    void ApplyTo(TEntity entity);
    //dto عشان تحول الكيان القادم من قاعدة البيانات إلى
    static abstract TDto FromEntity(TEntity entity);
}

//dto banner
/// <summary>Banner fields returned by the API and accepted when creating or updating a banner.</summary>
public sealed record BannerDto : IEntityDto<Banner, BannerDto>
{
    public int BannerId { get; init; }
    int IEntityDto<Banner, BannerDto>.Id => BannerId;

    [Required, StringLength(100)]
    public required string Title { get; init; }

    [StringLength(255)]
    public string? Subtitle { get; init; }

    [Required, StringLength(255)]
    public required string ImageUrl { get; init; }

    [StringLength(50)]
    public string? ButtonText { get; init; }

    [StringLength(255)]
    public string? ButtonUrl { get; init; }

    public bool IsActive { get; init; } = true;

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; init; }

    public Banner ToEntity() => new()
    {
        Title = Title,
        Subtitle = Subtitle,
        ImageUrl = ImageUrl,
        ButtonText = ButtonText,
        ButtonUrl = ButtonUrl,
        IsActive = IsActive,
        DisplayOrder = DisplayOrder
    };

    public void ApplyTo(Banner entity)
    {
        entity.Title = Title;
        entity.Subtitle = Subtitle;
        entity.ImageUrl = ImageUrl;
        entity.ButtonText = ButtonText;
        entity.ButtonUrl = ButtonUrl;
        entity.IsActive = IsActive;
        entity.DisplayOrder = DisplayOrder;
    }

    public static BannerDto FromEntity(Banner entity) => new()
    {
        BannerId = entity.BannerId,
        Title = entity.Title,
        Subtitle = entity.Subtitle,
        ImageUrl = entity.ImageUrl,
        ButtonText = entity.ButtonText,
        ButtonUrl = entity.ButtonUrl,
        IsActive = entity.IsActive,
        DisplayOrder = entity.DisplayOrder
    };
}

// category dto
/// <summary>Category fields returned by the API and accepted when creating or updating a category.</summary>
public sealed record CategoryDto : IEntityDto<Category, CategoryDto>
{
    public int CategoryId { get; init; }
    int IEntityDto<Category, CategoryDto>.Id => CategoryId;

    [Required, StringLength(100)]
    public required string CategoryName { get; init; }

    public bool IsActive { get; init; } = true;

    public Category ToEntity() => new()
    {
        CategoryName = CategoryName,
        IsActive = IsActive
    };

    public void ApplyTo(Category entity)
    {
        entity.CategoryName = CategoryName;
        entity.IsActive = IsActive;
    }

    public static CategoryDto FromEntity(Category entity) => new()
    {
        CategoryId = entity.CategoryId,
        CategoryName = entity.CategoryName,
        IsActive = entity.IsActive
    };
}

//color dto
/// <summary>Color fields returned by the API and accepted when creating or updating a color.</summary>
public sealed record ColorDto : IEntityDto<Color, ColorDto>
{
    public int ColorId { get; init; }
    int IEntityDto<Color, ColorDto>.Id => ColorId;

    [Required, StringLength(30)]
    public required string Name { get; init; }

    [StringLength(7, MinimumLength = 7), RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? HexCode { get; init; }

    [StringLength(50)]
    public string? CssClass { get; init; }

    public Color ToEntity() => new()
    {
        Name = Name,
        HexCode = HexCode,
        CssClass = CssClass
    };

    public void ApplyTo(Color entity)
    {
        entity.Name = Name;
        entity.HexCode = HexCode;
        entity.CssClass = CssClass;
    }

    public static ColorDto FromEntity(Color entity) => new()
    {
        ColorId = entity.ColorId,
        Name = entity.Name,
        HexCode = entity.HexCode,
        CssClass = entity.CssClass
    };
}

//newsletter dto
/// <summary>Newsletter subscription fields returned by the API and accepted when subscribing.</summary>
public sealed record NewsletterSubscriberDto : IEntityDto<NewsletterSubscriber, NewsletterSubscriberDto>
{
    public int SubscriberId { get; init; }
    int IEntityDto<NewsletterSubscriber, NewsletterSubscriberDto>.Id => SubscriberId;

    [Required, EmailAddress, StringLength(100)]
    public required string Email { get; init; }

    public DateTimeOffset SubscribedAt { get; init; }

    public bool IsActive { get; init; } = true;

    public NewsletterSubscriber ToEntity() => new()
    {
        Email = Email,
        IsActive = IsActive
    };

    public void ApplyTo(NewsletterSubscriber entity)
    {
        entity.Email = Email;
        entity.IsActive = IsActive;
    }

    public static NewsletterSubscriberDto FromEntity(NewsletterSubscriber entity) => new()
    {
        SubscriberId = entity.SubscriberId,
        Email = entity.Email,
        SubscribedAt = new DateTimeOffset(
            //عشان نضمن إن تاريخ الاشتراك متحول وثابت دائماً على توقيت جرينتش العالمي
            DateTime.SpecifyKind(entity.SubscribedAt, DateTimeKind.Utc)),
        IsActive = entity.IsActive
    };
}

//promotion dto
/// <summary>Promotion fields returned by the API and accepted when creating or updating a promotion.</summary>
public sealed record PromotionDto : IEntityDto<Promotion, PromotionDto>
{
    public int PromotionId { get; init; }
    int IEntityDto<Promotion, PromotionDto>.Id => PromotionId;

    [Required, StringLength(200)]
    public required string PromotionName { get; init; }

    [Range(typeof(decimal), "0.01", "100")]
    public decimal DiscountPercent { get; init; }

    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public bool IsActive { get; init; } = true;

    public Promotion ToEntity() => new()
    {
        PromotionName = PromotionName,
        DiscountPercent = DiscountPercent,
        StartDate = StartDate,
        EndDate = EndDate,
        IsActive = IsActive
    };

    public void ApplyTo(Promotion entity)
    {
        entity.PromotionName = PromotionName;
        entity.DiscountPercent = DiscountPercent;
        entity.StartDate = StartDate;
        entity.EndDate = EndDate;
        entity.IsActive = IsActive;
    }

    public static PromotionDto FromEntity(Promotion entity) => new()
    {
        PromotionId = entity.PromotionId,
        PromotionName = entity.PromotionName,
        DiscountPercent = entity.DiscountPercent,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        IsActive = entity.IsActive
    };
}

//size dto
/// <summary>Size fields returned by the API and accepted when creating or updating a size.</summary>
public sealed record SizeDto : IEntityDto<Size, SizeDto>
{
    public int SizeId { get; init; }
    int IEntityDto<Size, SizeDto>.Id => SizeId;

    [Required, StringLength(10)]
    public required string SizeName { get; init; }

    public bool IsActive { get; init; } = true;

    public Size ToEntity() => new()
    {
        SizeName = SizeName,
        IsActive = IsActive
    };

    public void ApplyTo(Size entity)
    {
        entity.SizeName = SizeName;
        entity.IsActive = IsActive;
    }

    public static SizeDto FromEntity(Size entity) => new()
    {
        SizeId = entity.SizeId,
        SizeName = entity.SizeName,
        IsActive = entity.IsActive
    };
}

//tag dto
/// <summary>Tag fields returned by the API and accepted when creating or updating a tag.</summary>
public sealed record TagDto : IEntityDto<Tag, TagDto>
{
    public int TagId { get; init; }
    int IEntityDto<Tag, TagDto>.Id => TagId;

    [Required, StringLength(50)]
    public required string Name { get; init; }

    [StringLength(255)]
    public string? Description { get; init; }

    [StringLength(50)]
    public string? CssClass { get; init; }

    public bool IsActive { get; init; } = true;

    public Tag ToEntity() => new()
    {
        Name = Name,
        Description = Description,
        CssClass = CssClass,
        IsActive = IsActive
    };

    public void ApplyTo(Tag entity)
    {
        entity.Name = Name;
        entity.Description = Description;
        entity.CssClass = CssClass;
        entity.IsActive = IsActive;
    }

    public static TagDto FromEntity(Tag entity) => new()
    {
        TagId = entity.TagId,
        Name = entity.Name,
        Description = entity.Description,
        CssClass = entity.CssClass,
        IsActive = entity.IsActive
    };
}

//user dto
/// <summary>User profile fields returned by the API and accepted when registering or updating a user.</summary>
public sealed record UserDto : IEntityDto<User, UserDto>
{
    public int UserId { get; init; }
    int IEntityDto<User, UserDto>.Id => UserId;

    [Required, EmailAddress, StringLength(100)]
    public required string Email { get; init; }

    [Required, StringLength(200)]
    public required string FullName { get; init; }

    [Required, StringLength(20)]
    public required string Phone { get; init; }

    [Required, StringLength(300)]
    public required string Address { get; init; }

    public bool IsActive { get; init; } = true;

    public User ToEntity() => new()
    {
        Email = Email,
        FullName = FullName,
        Phone = Phone,
        Address = Address,
        IsActive = IsActive
    };

    public void ApplyTo(User entity)
    {
        entity.Email = Email;
        entity.FullName = FullName;
        entity.Phone = Phone;
        entity.Address = Address;
        entity.IsActive = IsActive;
    }

    public static UserDto FromEntity(User entity) => new()
    {
        UserId = entity.UserId,
        Email = entity.Email,
        FullName = entity.FullName,
        Phone = entity.Phone,
        Address = entity.Address,
        IsActive = entity.IsActive
    };
}

//order dto
/// <summary>Order fields returned by the API and accepted when creating or updating an order.</summary>
public sealed record OrderDto : IEntityDto<Order, OrderDto>
{
    public int OrderId { get; init; }
    int IEntityDto<Order, OrderDto>.Id => OrderId;

    [Range(1, int.MaxValue)]
    public int? UserId { get; init; }

    [Required, StringLength(200)]
    public required string ShippingFullName { get; init; }

    [Required, StringLength(20)]
    public required string ShippingPhone { get; init; }

    [Required, StringLength(500)]
    public required string ShippingAddress { get; init; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal Subtotal { get; init; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal ShippingCost { get; init; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal TotalAmount { get; init; }

    [Required, StringLength(20), RegularExpression("^(Pending|Processing|Shipped|Delivered|Cancel)$")]
    public string Status { get; init; } = "Pending";

    public DateTime OrderDate { get; init; }

    public string? Notes { get; init; }

    public Order ToEntity() => new()
    {
        UserId = UserId,
        ShippingFullName = ShippingFullName,
        ShippingPhone = ShippingPhone,
        ShippingAddress = ShippingAddress,
        Subtotal = Subtotal,
        ShippingCost = ShippingCost,
        TotalAmount = TotalAmount,
        Status = Status,
        Notes = Notes
    };

    public void ApplyTo(Order entity)
    {
        entity.UserId = UserId;
        entity.ShippingFullName = ShippingFullName;
        entity.ShippingPhone = ShippingPhone;
        entity.ShippingAddress = ShippingAddress;
        entity.Subtotal = Subtotal;
        entity.ShippingCost = ShippingCost;
        entity.TotalAmount = TotalAmount;
        entity.Status = Status;
        entity.Notes = Notes;
    }

    public static OrderDto FromEntity(Order entity) => new()
    {
        OrderId = entity.OrderId,
        UserId = entity.UserId,
        ShippingFullName = entity.ShippingFullName,
        ShippingPhone = entity.ShippingPhone,
        ShippingAddress = entity.ShippingAddress,
        Subtotal = entity.Subtotal,
        ShippingCost = entity.ShippingCost,
        TotalAmount = entity.TotalAmount,
        Status = entity.Status,
        OrderDate = entity.OrderDate,
        Notes = entity.Notes
    };
}
