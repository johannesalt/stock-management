using StockManagement.Data.Models;

namespace StockManagement.Repositories.Materials
{
    public interface IMaterialRepository : IRepository<Material>
    {
        /// <summary>
        /// Gets the total number of materials.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Total number of materials.</returns>
        Task<int> CountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all materials.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Ther materials.</returns>
        Task<List<Material>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all materials.
        /// </summary>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Ther materials.</returns>
        Task<List<Material>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the materials by Ids.
        /// </summary>
        /// <param name="ids">The material Ids.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Ther materials.</returns>
        Task<List<Material>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the material by name.
        /// </summary>
        /// <param name="name">Name of the material.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The material or null.</returns>
        Task<Material?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}