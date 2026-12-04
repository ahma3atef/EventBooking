using EventBooking.Application.Interfaces.Repositories;
using EventBooking.Domain.Common;
using EventBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EventBooking.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly AppDbContext _context;
        
        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TEntity?> GetById(TKey id) =>
            await _context.Set<TEntity>().FindAsync(id);

        public async Task<IReadOnlyList<TEntity>> GetAll() =>
            await _context.Set<TEntity>().AsNoTracking().ToListAsync();

        public async Task<IReadOnlyList<TEntity>> Find(Expression<Func<TEntity, bool>> predicate) =>
            await _context.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();

        public IQueryable<TEntity> Query() =>
            _context.Set<TEntity>().AsQueryable();

        public async Task Add(TEntity entity) =>
            await _context.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            _context.Set<TEntity>().Update(entity);
        }

        public void Delete(TEntity entity)
        {
            entity.IsDeleted = true;
            _context.Set<TEntity>().Update(entity);
        }
    }
}