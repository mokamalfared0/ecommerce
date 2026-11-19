using COMMON.HELPERS;
using DTO;

namespace PRODUCT;

public interface IProductService
{
    //مسؤولة عن جلب المنتجات كلها
    public Task<ApiResponse<IEnumerable<ProductDto>>> GetAllProductsAsync(int page, int take);

    //مسؤولة عن جلب تفاصيل منتج معين
    public Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id);

    //مسؤولة عن إضافة منتج جديد
    public Task<ApiResponse<ProductDto>> CreateProductAsync(ProductDto product);

    //مسؤولة عن تعديل وتحديث بيانات منتج قائم
    public Task<ApiResponse<ProductDto>> UpdateProductAsync(ProductDto product);

    //مسؤولة عن حذف منتج
    public Task<ApiResponse<bool>> DeleteProductAsync(int id);
}