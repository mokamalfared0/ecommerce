using BRAND;
using Common.Enums;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("[controller]")]

//كلاس ممنوع الوراثه منه
public sealed class BrandController : ControllerBase
{
    private readonly BrandService _brandService;

    public BrandController(BrandService brandService)
    {
        _brandService = brandService;
    }

//عرض كل البرندات 10 فى الصفحة الواحدة
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands(
        [FromQuery] int page = 1,
        [FromQuery] int take = 10)
    {
        var result = await _brandService.GetAllBrandsAsync(page, take);

        if (result.StatusCode == ResponseStatusCode.Success)
        {
            return Ok(result);
        }

        return StatusCode((int)result.StatusCode, result.Message);
    }

//عرض البرند بالرقم التعريفى الخاص به
    [HttpGet("{id}")]
    public async Task<ActionResult<BrandDto>> GetBrand(int id)
    {
        var result = await _brandService.GetBrandByIdAsync(id);
        if (result.StatusCode == ResponseStatusCode.Success)
        {
            return Ok(result);
        }

        return StatusCode((int)result.StatusCode, result.Message);
    }

    //اضافة براند جديد
    [HttpPost]
    public async Task<ActionResult<BrandDto>> CreateBrand(BrandDto brandDto)
    {
        var result = await _brandService.CreateBrandAsync(brandDto);
        if (result.StatusCode == ResponseStatusCode.Success)
            return Ok(result);

        if (result.StatusCode == ResponseStatusCode.InternalServerError)
            return StatusCode((int)result.StatusCode, result.Message);

        return StatusCode((int)result.StatusCode, result.Message);
    }

    //تعديل براند
    [HttpPut("")]
    public async Task<IActionResult> UpdateBrand(BrandDto brandDto)
    {
        var result = await _brandService.UpdateBrandAsync(brandDto);

        if (result.StatusCode == ResponseStatusCode.Success)
            return Ok(result);

        if (result.StatusCode == ResponseStatusCode.InternalServerError)
            return StatusCode((int)result.StatusCode, result.Message);

        return StatusCode((int)result.StatusCode, result.Message);
    }

    //حذف براند
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBrand(int id)
    {
        var result = await _brandService.DeleteBrandAsync(id);
        if (result.StatusCode == ResponseStatusCode.Success)
        {
            return Ok(result);
        }

        if (result.StatusCode == ResponseStatusCode.InternalServerError)
        {
            return StatusCode((int)result.StatusCode, result.Message);
        }

        return StatusCode((int)result.StatusCode, result.Message);
    }
}