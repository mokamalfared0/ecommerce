using COMMON.HELPERS;
using DTO;

namespace BRAND;

public interface IBrandService
{
    //مسؤولة عن جلب الماركات بنظام الصفحات وتقسيمها
    public Task<ApiResponse<IEnumerable<BrandDto>>> GetAllBrandsAsync(int page, int take);

    //مسؤولة عن جلب ماركة واحدة بالرقم التعريفى
    public Task<ApiResponse<BrandDto>> GetBrandByIdAsync(int id);

    //مسؤولة عن إضافة ماركة جديدة
    public Task<ApiResponse<BrandDto>> CreateBrandAsync(BrandDto brand);

    //مسؤولة عن تحديث ماركة قائمة
    public Task<ApiResponse<BrandDto>> UpdateBrandAsync(BrandDto brand);

    //مسؤولة عن حذف ماركة
    public Task<ApiResponse<bool>> DeleteBrandAsync(int id);
}
