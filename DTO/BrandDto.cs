using Ecommerce.Api.Entities;

namespace DTO;

public class BrandDto
{
    public int BrandId { get; set; }

    public string Name { get; set; } = string.Empty;

    //كونستركتور فارغ عشان تقدر تبني الكلاس وتملى بياناته وهي طايرة من غير ما تقف في مشاكل
    public BrandDto()
    {
    }

    //بياخد الكيان الخام القادم من قاعدة البيانات، ويتأكد إنه مش فاضي، وبعدين يترجمه وينقله
    public BrandDto(Brand? brand)
    {
        if (brand is null)
        {
            return;
        }

        BrandId = brand.BrandId;
        Name = brand.BrandName;
    }

    //مثلاً بيسجل براند جديد الميثود دي بتاخد الاسم وبتصنع بيه كائن براند جديد جاهز عشان يتدخل قاعدة البيانات
    public Brand ToBrand()
    {
        return new Brand
        {
            BrandName = Name
        };
    }
}