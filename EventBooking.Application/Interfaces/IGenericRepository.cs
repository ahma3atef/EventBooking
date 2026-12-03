
using System.Linq.Expressions;
using EventBooking.Domain.Common;

namespace EventBooking.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T> GetById(int id);
        Task<IReadOnlyList<T>> GetAll();
        Task<IReadOnlyList<T>> Find(Expression<Func<T, bool>> predicate);
        IQueryable<T> Query();
        Task<T> Add(T entity);
        Task Update(T entity);
        Task Delete(T entity);
    }
}