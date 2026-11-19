using DTO;
using Ecommerce.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

//ده كلاس "أب" مش بنعمل منه كائن بشكل مباشر، دوره إنه يحط القوانين والطرق الأساسية، ويوزعها على عياله (الكلاسات التانية اللي هتيجي تحته)
//دي متغيرات أنواع (كأنك بتقول للسيستم: "أنا بسيب مكان فاضي، وكل كلاس ابن هييجي يحدد هو بيشتغل على أنهي جدول قاعدة بيانات و انهى قالب
public abstract class CatalogCrudController<TEntity, TDto>(
//أنا بعمل كلاس أساسي عام بياخد نوع الجدول وقالب البيانات بتاعه  بالشروط الفلانية عشان نقدر نعمل عمليات الجلب والإضافة والتعديل والحذف لأي جدول في المتجر بكتبة كود واحد بس    
    IEntityCrudService<TEntity> service) : ControllerBase
    where TEntity : class
    where TDto : IEntityDto<TEntity, TDto>
{
    //عرض كل السجلات
    [HttpGet]
    //Documentation (التوثيق)
    [EndpointSummary("List all records for this resource")]
    [EndpointDescription("Returns all records in this resource collection.")]
    //توقع إن الدالة دي بنسبة كبيرة هترجع كود النجاح 200
    [ProducesResponseType(StatusCodes.Status200OK)]
    //CancellationToken cancellationToken: دي الأداة الذكية اللي بتراقب العميل؛ لو العميل فتح الصفحة وفجأة قفل المتصفح أو كنسل التحميل، السيستم بيلغي استعلام قاعدة البيانات فورا عشان ميضيعش طاقة السيرفر على الفاضي.
    public async Task<ActionResult<IReadOnlyList<TDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await service.GetAllAsync(cancellationToken);
        //دالة بتروح تجيب كل السجلات من قاعدة البيانات، تحولها لشكل البيانات النظيف، وترجعها للعميل وهي مطمنة ومؤمنة ضد أي تقطيع
        return Ok(entities.Select(TDto.FromEntity).ToArray());
    }

    //عرض سجل واحد بس بالرقم التعريفي بتاعه
    [HttpGet("{id:int}")]
    [EndpointSummary("Get a record by ID")]
    [EndpointDescription("Returns one record matching the supplied ID, or 404 if it does not exist.")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TDto>> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : Ok(TDto.FromEntity(entity));
    }

    //إضافة سجل جديد
    [HttpPost]
    [EndpointSummary("Create a record")]
    [EndpointDescription("Creates a new record and returns its resource URL in the Location header.")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TDto>> Create(
        TDto request,
        CancellationToken cancellationToken)
    {
        //هنا بنمسك قالب الطلب (ريكوست) اللي جابو العميل، ونحوله لكيان قاعدة بيانات (توانتيتى)، ونبعته للعام (سيرفيس) عشان يحفظه في قاعدة البيانات في الخلفية (اويت) من غير ما نجمد السيرفر. والنتيجة بنحفظها جوه متغير اسمه ريزلت
        var result = await service.CreateAsync(request.ToEntity(), cancellationToken);
        if (result.Conflict || result.Entity is null)
        {
            return Conflict();
        }
    
        var response = TDto.FromEntity(result.Entity);
        //عشان السيرفر ياخد اسم الدالة دي ويحطه في الـهيدر بتاع الرد في رابط اسمه لوكيشن، عشان يعرف العميل المكان أو الرابط اللي يقدر يجيب منه العنصر الجديد ده لوحده.
        //ريسبونس ده عشان نرجع للعميل كود النجاح ومعاه بيانات العنصر الجديد مباشرة كهدية في الرد بدل ما نخليه يضطر يعمل طلب تاني عشان يشوفه
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    //تعديل سجل موجود
    [HttpPut]
    [EndpointSummary("Update a record")]
    [EndpointDescription("Updates the record identified by the ID in the request body.")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TDto>> Update(
        TDto request,
        CancellationToken cancellationToken)
    {
        if (request.Id <= 0)
        {
            return BadRequest();
        }
    //بتبقى عبارة عن دالة صغيرة أو تعبير برمجي  بيوريه للسيستم التعديلات الخفيفة اللي العميل عملها بس، وبياخد التعديلات دي يطبقها على الكيان القديم الموجود في قاعدة البيانات من غير ما يكسر ولا يغير باقي البيانات السليمة.
        var result = await service.UpdateAsync(request.Id, request.ApplyTo, cancellationToken);
        if (result.Conflict)
        {
            return Conflict();
        }

        return result.Entity is null ? NotFound() : Ok(TDto.FromEntity(result.Entity));
    }

    //حذف سجل موجود
    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete a record")]
    [EndpointDescription("Deletes the record, or deactivates it for subscriptions and user accounts.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest();
        }
    //DeactivateOnDelete SoftDelete not HardDelete
        var result = await service.DeleteAsync(id, DeactivateOnDelete, cancellationToken);
        if (result.Conflict)
        {
            return Conflict();
        }

        return result.Entity is null ? NotFound() : NoContent();
    }
//يا سيدي القيمة الافتراضية للخاصية دي هي فاضيه (يعني فاضية مفيهاش أي أمر تنفيذ)، لحد ما يجي كلاس ابن (زي كلاس المستخدمين) يورثنا ويغير القيمة دي ويكتب فيها كود الحذف الخاص بيه
    protected virtual Action<TEntity>? DeactivateOnDelete => null;
}

//CatalogCrudController is the base class for all classes that handle CRUD operations 

//CRUD for Banner
[ApiController]
[Route("[controller]")]
public sealed class BannerController(IEntityCrudService<Ecommerce.Api.Entities.Banner> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Banner, BannerDto>(service);

//CRUD for Category
[ApiController]
[Route("[controller]")]
public sealed class CategoryController(IEntityCrudService<Ecommerce.Api.Entities.Category> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Category, CategoryDto>(service);

//CRUD for Color
[ApiController]
[Route("[controller]")]
public sealed class ColorController(IEntityCrudService<Ecommerce.Api.Entities.Color> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Color, ColorDto>(service);

//CRUD for NewsletterSubscriber
[ApiController]
[Route("[controller]")]
public sealed class NewsletterController(
    IEntityCrudService<Ecommerce.Api.Entities.NewsletterSubscriber> service)
    : CatalogCrudController<Ecommerce.Api.Entities.NewsletterSubscriber, NewsletterSubscriberDto>(service)
{
    protected override Action<Ecommerce.Api.Entities.NewsletterSubscriber>? DeactivateOnDelete =>
        subscriber => subscriber.IsActive = false;
}

//CRUD for Order
[ApiController]
[Route("[controller]")]
public sealed class OrderController(IEntityCrudService<Ecommerce.Api.Entities.Order> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Order, OrderDto>(service);

//CRUD for Promotion
[ApiController]
[Route("[controller]")]
public sealed class PromotionController(IEntityCrudService<Ecommerce.Api.Entities.Promotion> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Promotion, PromotionDto>(service);

//CRUD for Size
[ApiController]
[Route("[controller]")]
public sealed class SizeController(IEntityCrudService<Ecommerce.Api.Entities.Size> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Size, SizeDto>(service);

//CRUD for Product
[ApiController]
[Route("[controller]")]
public sealed class TagController(IEntityCrudService<Ecommerce.Api.Entities.Tag> service)
    : CatalogCrudController<Ecommerce.Api.Entities.Tag, TagDto>(service);

//CRUD for User
[ApiController]
[Route("[controller]")]
public sealed class UserController(IEntityCrudService<Ecommerce.Api.Entities.User> service)
    : CatalogCrudController<Ecommerce.Api.Entities.User, UserDto>(service)
{
    protected override Action<Ecommerce.Api.Entities.User>? DeactivateOnDelete =>
        user => user.IsActive = false;
}
