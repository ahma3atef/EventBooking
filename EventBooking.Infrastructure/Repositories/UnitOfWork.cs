
using EventBooking.Application.Interfaces;
using EventBooking.Application.Interfaces.Repositories;
using EventBooking.Domain.Common;
using EventBooking.Infrastructure.Data;
using System.Collections.Concurrent;

namespace EventBooking.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly ConcurrentDictionary<string, object> _repositories = new();

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        { 
            var typeName = typeof(TEntity).Name;
            return (IGenericRepository<TEntity, TKey>)_repositories.GetOrAdd(
                typeName, _ => new GenericRepository<TEntity, TKey>(_context));
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            await _context.SaveChangesAsync(cancellationToken);

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
