using Common.Enums;
using COMMON.HELPERS;
using DTO;
using Ecommerce.Api;
using Ecommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace PRODUCT;

public sealed class ProductService : IProductService
{
    private readonly EcommerceDbContext _context;

    public ProductService(EcommerceDbContext context)
    {
        _context = context;
    }

    //GetAllProducts
    public async Task<ApiResponse<IEnumerable<ProductDto>>> GetAllProductsAsync(int page, int take)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);

        var query = ProductQuery();
        int count = await query.CountAsync();
        var products = await query
            .Skip((page - 1) * take)
            .Take(take)
            .AsNoTracking()
            .ToListAsync();
        var productDtos = products.Select(ProductDto.FromEntity).ToList();

        if (productDtos.Count == 0)
        {
            return new ApiResponse<IEnumerable<ProductDto>>(
                Array.Empty<ProductDto>(),
                ResponseStatusCode.NoContent,
                "No Products Found");
        }

        return new ApiResponse<IEnumerable<ProductDto>>(
            productDtos,
            ResponseStatusCode.Success,
            count,
            "Products retrieved successfully");
    }

    //GetProductById
    public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
    {
        if (id <= 0)
        {
            return new ApiResponse<ProductDto>(null!, ResponseStatusCode.BadRequest, "Invalid Product ID");
        }

        try
        {
            var product = await ProductQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(product => product.ProductId == id);

            if (product is null)
            {
                return new ApiResponse<ProductDto>(null!, ResponseStatusCode.NotFound, "Product not found");
            }

            return new ApiResponse<ProductDto>(
                ProductDto.FromEntity(product),
                ResponseStatusCode.Success,
                "Product retrieved successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<ProductDto>(null!, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<ApiResponse<ProductDto>> CreateProductAsync(ProductDto productDto)
    {
        if (productDto is null)
        {
            return new ApiResponse<ProductDto>(
                null!,
                ResponseStatusCode.BadRequest,
                "Product data cannot be null");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var product = productDto.ToEntity();
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            if (productDto.ProductColors is not null)
            {
                var productColors = productDto.ProductColors.Select(color => new ProductColor
                {
                    ProductId = product.ProductId,
                    ColorId = color.ColorId
                });
                await _context.ProductColors.AddRangeAsync(productColors);
            }

            if (productDto.ProductSizes is not null)
            {
                var productSizes = productDto.ProductSizes.Select(size => new ProductSize
                {
                    ProductId = product.ProductId,
                    SizeId = size.SizeId
                });
                await _context.ProductSizes.AddRangeAsync(productSizes);
            }

            await _context.SaveChangesAsync();
            var createdProduct = await ProductQuery()
                .AsNoTracking()
                .FirstAsync(created => created.ProductId == product.ProductId);
            await transaction.CommitAsync();

            return new ApiResponse<ProductDto>(
                ProductDto.FromEntity(createdProduct),
                ResponseStatusCode.Success,
                "Product created successfully");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new ApiResponse<ProductDto>(null!, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    //UpdateProduct
    public async Task<ApiResponse<ProductDto>> UpdateProductAsync(ProductDto productDto)
    {
        if (productDto is null)
        {
            return new ApiResponse<ProductDto>(
                null!,
                ResponseStatusCode.BadRequest,
                "Product data cannot be null");
        }

        if (productDto.ProductId <= 0)
        {
            return new ApiResponse<ProductDto>(null!, ResponseStatusCode.BadRequest, "Invalid Product ID");
        }

        try
        {
            var product = await ProductQuery()
                .FirstOrDefaultAsync(product => product.ProductId == productDto.ProductId);

            if (product is null)
            {
                return new ApiResponse<ProductDto>(null!, ResponseStatusCode.NotFound, "Product not found");
            }

            productDto.ApplyTo(product);
            await _context.SaveChangesAsync();

            return new ApiResponse<ProductDto>(
                ProductDto.FromEntity(product),
                ResponseStatusCode.Success,
                "Product updated successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<ProductDto>(null!, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    //DeleteProduct
    public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
    {
        if (id <= 0)
        {
            return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Product ID");
        }

        try
        {
            var product = await _context.Products.FirstOrDefaultAsync(product => product.ProductId == id);
            if (product is null)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.NotFound, "Product not found");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Product deleted successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    private IQueryable<Product> ProductQuery() => _context.Products
        .Include(product => product.ProductColors)
            .ThenInclude(productColor => productColor.Color)
        .Include(product => product.ProductSizes)
            .ThenInclude(productSize => productSize.Size);
}