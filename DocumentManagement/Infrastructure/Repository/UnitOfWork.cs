using DocumentManagement.Application;

namespace DocumentManagement.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MyDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(MyDbContext context) {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : class {
            if (_repositories.TryGetValue(typeof(T), out var repo))
                return (IGenericRepository<T>)repo;

            var newRepo = new GenericRepository<T>(_context);
            _repositories[typeof(T)] = newRepo;
            return newRepo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct)
            => await _context.SaveChangesAsync(ct);

        public void Dispose() => _context.Dispose();
    }
}
