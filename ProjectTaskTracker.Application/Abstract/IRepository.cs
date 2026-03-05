

using System.Linq.Expressions;

namespace ProjectTaskTracker.Application.Abstract;

public interface IRepository<T> where T : class
{
    public IQueryable<T> GetAll();
    public Task<T?> GetByIdAsync(int id);
    public IQueryable<T> GetAllExpression(Expression<Func<T, bool>> predicate);
    Task CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}