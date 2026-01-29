using System.Linq.Expressions;

namespace FlowAccountWorkshop.Repositories;

public interface IBaseRepository: ITransactionalRepository
{
    public IEnumerable<T> GetByMasterContext<T>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string? includeProperties = null,
        bool isNoTracking = true) where T : class;

    public IEnumerable<TResult> GetSelectMasterContext<TSource, TResult>(
        Expression<Func<TSource, TResult>> selector,
        Expression<Func<TSource, bool>>? predicate = null) where TSource : class;

    public T Create<T>(T entity, bool saveChanges = true) where T : class;
    public List<T> CreateAll<T>(List<T> entity, bool saveChanges = true) where T : class;
    public void Delete<T>(T entity, bool saveChanges = true) where T : class;
    public void DeleteAll<T>(List<T> entity, bool saveChanges = true) where T : class;
    public T Update<T>(T entity, bool saveChanges = true) where T : class;
    public List<T> UpdateAll<T>(List<T> entity, bool saveChanges = true) where T : class;
}