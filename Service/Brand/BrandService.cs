using Common.Enums;
using COMMON.HELPERS;
using DTO;
using Ecommerce.Api;
using Ecommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BRAND;

public class BrandService : IBrandService
{
    private readonly EcommerceDbContext _context;

    public BrandService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<IEnumerable<BrandDto>>> GetAllBrandsAsync(int page, int take)
    {
        //Exception
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);
        //دي المعادلة الرياضية الشهيرة اللي بتحدد هنبدا نجيب الداتا من أنهي رقم في الجدول
        int from = (page - 1) * take;
        //تجهيز الاستعلام
        var query = _context.Brands.AsQueryable();
        //حساب العدد الإجمالي
        int count = await query.CountAsync();

        var brands = await query
            .Skip(from)
            .Take(take)
            //هات الداتا دي عشان نعرضها بس من غير ما تراقبها وتعدل عليها"، وده بيوفر ذاكرة وسرعة هائلة في الاستعلامات
            .AsNoTracking()
            .Select(brand => new BrandDto(brand))
            .ToListAsync();

        if (brands.Count == 0)
        {
            return new ApiResponse<IEnumerable<BrandDto>>(
                Array.Empty<BrandDto>(),
                ResponseStatusCode.NoContent,
                "No Brands Found");
        }

        return new ApiResponse<IEnumerable<BrandDto>>(brands, ResponseStatusCode.Success, count, "Brands retrieved successfully");
    }

    //عرض المنتج بالرقم التعريفى
    public async Task<ApiResponse<BrandDto>> GetBrandByIdAsync(int id)
    {
        if (id <= 0)
        {
            return new ApiResponse<BrandDto>(null!, ResponseStatusCode.BadRequest, "Invalid Brand ID");
        }

        try
        {
            var brand = await _context.Brands
                .AsNoTracking()
                .FirstOrDefaultAsync(brand => brand.BrandId == id);

            if (brand is null)
            {
                return new ApiResponse<BrandDto>(null!, ResponseStatusCode.NoContent, "Brand not found");
            }

            return new ApiResponse<BrandDto>(
                new BrandDto(brand),
                ResponseStatusCode.Success,
                "Brand retrieved successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<BrandDto>(null!, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    //انشاء منتج جديد
    public async Task<ApiResponse<BrandDto>> CreateBrandAsync(BrandDto brandDto)
    {
        if (brandDto is null)
        {
            return new ApiResponse<BrandDto>(
                null!,
                ResponseStatusCode.BadRequest,
                "Brand data cannot be null");
        }

        try
        {
            var brandtoAdd = brandDto.ToBrand();
            _context.Brands.Add(brandtoAdd);
            await _context.SaveChangesAsync();

            return new ApiResponse<BrandDto>(
                new BrandDto(brandtoAdd),
                ResponseStatusCode.Success,
                "Brand created successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<BrandDto>(null!, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    //تحديث منتج
    public async Task<ApiResponse<BrandDto>> UpdateBrandAsync(BrandDto brandDto)
    {
        if (brandDto is null)
        {
            return new ApiResponse<BrandDto>(
                null!,
                ResponseStatusCode.BadRequest,
                "Brand data cannot be null");
        }

        if (brandDto.BrandId <= 0)
        {
            return new ApiResponse<BrandDto>(
                null!,
                ResponseStatusCode.BadRequest,
                "Invalid Brand ID");
        }

        try
        {
            var brandToUpdate = await FindBrandDb(brandDto.BrandId);
            if (brandToUpdate is null)
            {
                return new ApiResponse<BrandDto>(
                    null!,
                    ResponseStatusCode.NotFound,
                    "Brand not found");
            }
            //السطر ده بينادي على الدالة دي عشان تاخد البيانات الجديدة اللي بعتها المستخدم في الـ براند دتو وتلصقها جوه الكيان القديم براند تو ابديت اللي جبناه من قاعدة البيانات
            Merge(brandDto, brandToUpdate);
            _context.Entry(brandToUpdate).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return new ApiResponse<BrandDto>(
                new BrandDto(brandToUpdate),
                ResponseStatusCode.Success,
                "Brand updated successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<BrandDto>(null!, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    //حذف منتج
    public async Task<ApiResponse<bool>> DeleteBrandAsync(int id)
    {
        if (id <= 0)
        {
            return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Brand ID");
        }

        try
        {
            var brand = await _context.Brands.FirstOrDefaultAsync(brand => brand.BrandId == id);
            if (brand is null)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.NotFound, "Brand not found");
            }

            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Brand deleted successfully");
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
        }
    }

    private async Task<Brand?> FindBrandDb(int id)
    {
        return await _context.Brands.FirstOrDefaultAsync(brand => brand.BrandId == id);
    }

    private void Merge(BrandDto source, Brand destination)
    {
        destination.BrandName = source.Name;
    }
}
