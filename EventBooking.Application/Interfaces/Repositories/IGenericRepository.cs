
using System.Linq.Expressions;
using EventBooking.Domain.Common;

namespace EventBooking.Application.Interfaces.Repositories
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Task<TEntity> GetById(TKey id);
        Task<IReadOnlyList<TEntity>> GetAll();
        Task<IReadOnlyList<TEntity>> Find(Expression<Func<TEntity, bool>> predicate);
        IQueryable<TEntity> Query();
        Task Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}