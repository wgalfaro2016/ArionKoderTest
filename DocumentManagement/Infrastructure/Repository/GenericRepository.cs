using DocumentManagement.Application;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Infrastructure
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly MyDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(MyDbContext context) {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(object id, CancellationToken ct)
            => await _dbSet.FindAsync(new[] { id }, ct);

        public async Task AddAsync(T entity, CancellationToken ct)
            => await _dbSet.AddAsync(entity, ct);

        public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct)
            => await _dbSet.AddRangeAsync(entities, ct);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Remove(T entity) => _dbSet.Remove(entity);

        public IQueryable<T> Query() => _dbSet.AsQueryable();

        public async Task<bool> AnyAsync(CancellationToken ct)
            => await _dbSet.AnyAsync(ct);
    }
}