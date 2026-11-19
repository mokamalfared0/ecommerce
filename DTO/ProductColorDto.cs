using Ecommerce.Api.Entities;

namespace DTO;

public sealed class ProductColorDto
{
    public int ProductColorId { get; set; }
    public int ProductId { get; set; }
    public int ColorId { get; set; }
    public ColorDto? Color { get; set; }

    public ProductColorDto()
    {
    }

    public ProductColorDto(ProductColor productColor)
    {
        if (productColor is null)
            return;

        ProductColorId = productColor.ProductColorId;
        ProductId = productColor.ProductId;
        ColorId = productColor.ColorId;
        Color = productColor.Color is not null
            ? ColorDto.FromEntity(productColor.Color)
            : null;
    }

    public ProductColor ToProductColor() => new()
    {
        ProductColorId = ProductColorId,
        ProductId = ProductId,
        ColorId = ColorId
    };

    public static ProductColorDto FromEntity(ProductColor entity) => new(entity);
}
