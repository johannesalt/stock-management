using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using StockManagement.Data;
using System.Linq.Expressions;

namespace StockManagement.Repositories
{
    public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// Used to access the underlying storage.
        /// </summary>
        protected StockManagementContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="Repository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        protected Repository(StockManagementContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task AddAsync(TEntity source, CancellationToken cancellationToken = default)
        {
            DbSet<TEntity> dbSet = _context.Set<TEntity>();
            await dbSet.AddAsync(source, cancellationToken);
        }

        /// <inheritdoc />
        public abstract Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public async Task SaveAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public void Update(TEntity entity)
        {
            EntityEntry<TEntity> entityEntry = _context.Entry(entity);
            if (entityEntry == null)
            {
                _context.Attach(entity);

                entityEntry = _context.Entry(entity);
                entityEntry.State = EntityState.Modified;
            }
        }

        /// <summary>
        /// Finds an entity matching the given predicate. If an entity which matches the given predicate is beeing tracked by the context,
        /// then it is returned immediately without making a request to the database.
        /// </summary>
        /// <param name="predicate">Filter predicate.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The entity or null.</returns>
        protected async Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        {
            DbSet<TEntity> dbSet = _context.Set<TEntity>();
            return dbSet.Local.SingleOrDefault(predicate.Compile()) ?? await dbSet.SingleOrDefaultAsync(predicate, cancellationToken);
        }
    }
}