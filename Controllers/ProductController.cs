using DTO;
using PRODUCT;
using Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductController(IProductService productService) : ControllerBase
{
    //عرض جميع المنتجات
    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int take = 10)
    {
        if (page <= 0 || take <= 0)
        {
            return BadRequest("Page and take must be greater than zero.");
        }

        var result = await productService.GetAllProductsAsync(page, take);
        return StatusCode((int)result.StatusCode, result);
    }

    //عرض منتج  بالرقم التعريفى
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var result = await productService.GetProductByIdAsync(id);
        return StatusCode((int)result.StatusCode, result);
    }

    //انشاء منتج 
    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(ProductDto product)
    {
        var result = await productService.CreateProductAsync(product);
        if (result.StatusCode == ResponseStatusCode.Success)
        {
            return Ok(result);
        }

        return StatusCode((int)result.StatusCode, result.Message);
    }

    //تعديل منتج
    [HttpPut]
    public async Task<IActionResult> UpdateProduct(ProductDto product)
    {
        var result = await productService.UpdateProductAsync(product);
        return StatusCode((int)result.StatusCode, result);
    }

    //حذف منتج
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var result = await productService.DeleteProductAsync(id);
        return StatusCode((int)result.StatusCode, result);
    }
}
