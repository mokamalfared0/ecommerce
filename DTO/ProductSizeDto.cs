using Ecommerce.Api.Entities;

namespace DTO;

public class ProductSizeDto
{
    public int ProductSizeId { get; set; }
    public int ProductId { get; set; }
    public int SizeId { get; set; }
    public SizeDto? Size { get; set; }

    public ProductSizeDto()
    {
    }

    public ProductSizeDto(ProductSize? productSize)
    {
        if (productSize is null)
        {
            return;
        }

        ProductSizeId = productSize.ProductSizeId;
        ProductId = productSize.ProductId;
        SizeId = productSize.SizeId;
        Size = productSize.Size is not null ? SizeDto.FromEntity(productSize.Size) : null;
    }

    public ProductSize ToProductSize() => new()
    {
        ProductSizeId = ProductSizeId,
        ProductId = ProductId,
        SizeId = SizeId
    };

    public static ProductSizeDto FromEntity(ProductSize entity) => new(entity);
}
