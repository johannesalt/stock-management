namespace StockManagement.Repositories
{
    public interface IRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// Adds the specified entity.
        /// </summary>
        /// <param name="source">An entity to add.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task AddAsync(TEntity source, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the entity by Id.
        /// </summary>
        /// <param name="id">The Id.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The entity or null.</returns>
        Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Save the changes.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>An task object represent the operation.</returns>
        Task SaveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an entity.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(TEntity entity);
    }
}