using EventBooking.Application.Interfaces.Repositories;
using EventBooking.Domain.Common;

namespace EventBooking.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
