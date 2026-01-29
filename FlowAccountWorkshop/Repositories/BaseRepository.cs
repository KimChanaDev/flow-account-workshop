using System.Linq.Expressions;
using FlowAccountWorkshop.Data;
using Microsoft.EntityFrameworkCore;

namespace FlowAccountWorkshop.Repositories;

public class BaseRepository(MainContext mainContext) : TransactionalRepository(mainContext), IBaseRepository
{
    private readonly MainContext _mainContext = mainContext;

    public IEnumerable<T> GetByMasterContext<T>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string? includeProperties = null,
        bool isNoTracking = true) where T : class
    {
        IQueryable<T> query = _mainContext.GetMasterContext.Set<T>();
        return QueryExecute(query, filter, orderBy, includeProperties, isNoTracking);
    }

    private static IEnumerable<T> QueryExecute<T>(IQueryable<T> query,
        Expression<Func<T, bool>>? filter,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
        string? includeProperties,
        bool isNoTracking) where T : class
    {
        if (isNoTracking) query.AsNoTracking();
        if (filter != null) query = query.Where(filter);
        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (string includeProperty in includeProperties.Split([','], StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }
        }
        return orderBy != null ? orderBy(query) : query;
    }

    public IEnumerable<TResult> GetSelectMasterContext<TSource, TResult>(
        Expression<Func<TSource, TResult>> selector,
        Expression<Func<TSource, bool>>? predicate = null) where TSource : class
    {
        IQueryable<TSource> query = this._mainContext.GetMasterContext.Set<TSource>();
        IEnumerable<TResult> results = GetQueryExecute(selector, predicate, query);
        return results;
    }

    private static IEnumerable<TResult> GetQueryExecute<TSource, TResult>(
        Expression<Func<TSource, TResult>> selector,
        Expression<Func<TSource, bool>>? predicate,
        IQueryable<TSource> query) where TSource : class
    {
        IEnumerable<TResult> results;
        if (predicate != null)
        {
            results = query.Where(predicate).Select(selector);
        }
        else
        {
            results = query.Select(selector);
        }
        return results;
    }

    public T Create<T>(T entity, bool saveChanges = true) where T : class
    {
        try
        {
            _mainContext.GetMasterContext.Add(entity);

            if (saveChanges)
            {
                _mainContext.GetMasterContext.SaveChanges();
            }
        }
        catch
        {
            ResetContextState();
            throw;
        }
        return entity;
    }

    public List<T> CreateAll<T>(List<T> entity, bool saveChanges = true) where T : class
    {
        try
        {
            _mainContext.GetMasterContext.AddRange(entity);

            if (saveChanges)
            {
                _mainContext.GetMasterContext.SaveChanges();
            }
        }
        catch
        {
            ResetContextState();
            throw;
        }
        return entity;
    }

    public void Delete<T>(T entity, bool saveChanges = true) where T : class
    {
        try
        {
            _mainContext.GetMasterContext.Remove(entity);

            if (saveChanges)
            {
                _mainContext.GetMasterContext.SaveChanges();
            }
        }
        catch
        {
            ResetContextState();
            throw;
        }
    }

    public void DeleteAll<T>(List<T> entity, bool saveChanges = true) where T : class
    {
        try
        {
            _mainContext.GetMasterContext.RemoveRange(entity);

            if (saveChanges)
            {
                _mainContext.GetMasterContext.SaveChanges();
            }
        }
        catch
        {
            ResetContextState();
            throw;
        }
    }

    public T Update<T>(T entity, bool saveChanges = true) where T : class
    {
        try
        {
            _mainContext.GetMasterContext.Entry(entity).State = EntityState.Modified;

            if (saveChanges)
            {
                _mainContext.GetMasterContext.SaveChanges();
            }
        }
        catch
        {
            ResetContextState();
            throw;
        }

        return entity;
    }

    public List<T> UpdateAll<T>(List<T> entity, bool saveChanges = true) where T : class
    {
        try
        {
            foreach (var item in entity)
            {
                _mainContext.GetMasterContext.Entry(item).State = EntityState.Modified;
            }

            if (saveChanges)
            {
                _mainContext.GetMasterContext.SaveChanges();
            }
        }
        catch
        {
            ResetContextState();
            throw;
        }

        return entity;
    }

    private void ResetContextState()
    {
        _mainContext.GetMasterContext.ChangeTracker.Entries()
            .ToList()
            .ForEach(e => e.State = EntityState.Detached);
    }
}