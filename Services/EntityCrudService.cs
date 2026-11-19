//DRY Principle - Don't Repeat Yourself

using Ecommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services;

//خفيف ولطيف بيرجع بعد عمليات الإضافة أو التعديل أو الحذفrec
public sealed record EntityMutationResult<TEntity>(TEntity? Entity, bool Conflict = false);

public interface IEntityCrudService<TEntity> where TEntity : class
{
    //لجلب كل السجلات بدون تتبع لضمان أقصى سرعة أداء
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken);
    //لجلب سجل معين بالـرقم التعريفى باستخدام فاينداسينك السريعة
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);
    //لإضافة سجل جديد مع التقاط أخطاء قاعدة البيانات
    Task<EntityMutationResult<TEntity>> CreateAsync(TEntity entity, CancellationToken cancellationToken);
    //للتحديث المرن اللي بيقبل دالة تحديث
    Task<EntityMutationResult<TEntity>> UpdateAsync(
        int id,
        Action<TEntity> update,
        CancellationToken cancellationToken);
    //للحذف و بيقبل دالة إلغاء تفعيل اختيارية
    Task<EntityMutationResult<TEntity>> DeleteAsync(
        int id,
        Action<TEntity>? deactivate,
        CancellationToken cancellationToken);
}

public sealed class EntityCrudService<TEntity>(EcommerceDbContext context) : IEntityCrudService<TEntity>
    where TEntity : class
{
    private readonly DbSet<TEntity> _entities = context.Set<TEntity>();

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _entities.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _entities.FindAsync([id], cancellationToken);
    }

    public async Task<EntityMutationResult<TEntity>> CreateAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        _entities.Add(entity);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return new EntityMutationResult<TEntity>(entity);
        }
        catch (DbUpdateException)
        {
            return new EntityMutationResult<TEntity>(null, Conflict: true);
        }
    }

    public async Task<EntityMutationResult<TEntity>> UpdateAsync(
        int id,
        Action<TEntity> update,
        CancellationToken cancellationToken)
    {
        var entity = await _entities.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return new EntityMutationResult<TEntity>(null);
        }

        update(entity);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return new EntityMutationResult<TEntity>(entity);
        }
        catch (DbUpdateException)
        {
            return new EntityMutationResult<TEntity>(null, Conflict: true);
        }
    }

    public async Task<EntityMutationResult<TEntity>> DeleteAsync(
        int id,
        Action<TEntity>? deactivate,
        CancellationToken cancellationToken)
    {
        var entity = await _entities.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return new EntityMutationResult<TEntity>(null);
        }

        if (deactivate is null)
        {
            _entities.Remove(entity);
        }
        else
        {
            deactivate(entity);
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return new EntityMutationResult<TEntity>(entity);
        }
        catch (DbUpdateException)
        {
            return new EntityMutationResult<TEntity>(null, Conflict: true);
        }
    }
}
