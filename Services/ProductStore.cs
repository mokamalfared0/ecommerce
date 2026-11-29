//ده بيمثل مخزن أو قاعدة بيانات وهمية بسيطة وسريعة جداً، وغالباً بتُستخدم لأغراض الاختبارات السريعة  أو التجربة من غير الحاجة للاتصال بقاعدة بيانات حقيقية في بعض السيناريوهات الخفيفة

using Ecommerce.Api.Models;

namespace Ecommerce.Api.Services;

public sealed class ProductStore
{
    //مكن كذا مستخدم يطلبوا السيرفر في نفس اللحظة عشان نمنع حدوث تضارب في البيانات أو انهيار لو اتنين عدلوا في نفس اللحظة،فالمبرمج استخدم قفل الحراسة
    private readonly object _gate = new();
    private readonly Dictionary<int, Product> _products = new()
    {
        [1] = new(1, "Everyday Backpack", "Water-resistant 20L backpack", 59.99m, 24),
        [2] = new(2, "Ceramic Travel Mug", "Insulated mug with a leak-resistant lid", 24.50m, 40)
    };
    private int _nextId = 3;

    //GetAll
    public IReadOnlyCollection<Product> GetAll()
    {
        lock (_gate)
        {
            return _products.Values.OrderBy(product => product.Id).ToArray();
        }
    }

    //GetById
    public Product? GetById(int id)
    {
        lock (_gate)
        {
            return _products.GetValueOrDefault(id);
        }
    }

    //Create
    public Product Create(ProductRequest request)
    {
        lock (_gate)
        {
            var product = new Product(_nextId++, request.Name, request.Description, request.Price, request.Stock);
            _products.Add(product.Id, product);
            return product;
        }
    }

    //Update
    public Product? Update(int id, ProductRequest request)
    {
        lock (_gate)
        {
            if (!_products.ContainsKey(id))
            {
                return null;
            }

            var product = new Product(id, request.Name, request.Description, request.Price, request.Stock);
            _products[id] = product;
            return product;
        }
    }

    //Delete
    public bool Delete(int id)
    {
        lock (_gate)
        {
            return _products.Remove(id);
        }
    }
}