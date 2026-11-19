//نسخة تجريبية / مخفية سريعة

using Ecommerce.Api.Models;
using Ecommerce.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace Ecommerce.Api.Controllers;

[ApiController]
//طنش الكلاس ده خالص ومتظهرهوش في القائمة
[ApiExplorerSettings(IgnoreApi = true)]
[Route("api/[controller]")]
public sealed class ProductsController(ProductStore store) : ControllerBase
{
    //عرض جميع المنتجات
    [HttpGet]
    public ActionResult<IReadOnlyCollection<Product>> GetAll()
    {
        return Ok(store.GetAll());
    }

    //عرض منتج  بالرقم التعريفى
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = store.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    //انشاء منتج
    [HttpPost]
    public ActionResult<Product> Create(ProductRequest request)
    {
        var product = store.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    //تعديل منتج
    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(int id, ProductRequest request)
    {
        var product = store.Update(id, request);
        return product is null ? NotFound() : Ok(product);
    }

    //حذف منتج
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return store.Delete(id) ? NoContent() : NotFound();
    }
}