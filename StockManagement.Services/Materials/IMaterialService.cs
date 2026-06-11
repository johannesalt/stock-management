using StockManagement.Data.Models;

namespace StockManagement.Services.Materials
{
    public interface IMaterialService
    {
        /// <summary>
        /// Adds the specified material.
        /// </summary>
        /// <param name="material">Material to add.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The created material.</returns>
        Task<Material> AddAsync(Material material, CancellationToken cancellationToken = default);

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
        /// <returns>The materials.</returns>
        Task<List<Material>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all materials.
        /// </summary>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The materials.</returns>
        Task<List<Material>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the material by Id.
        /// </summary>
        /// <param name="id">Id of the material.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The material or null.</returns>
        Task<Material?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the material by name.
        /// </summary>
        /// <param name="name">Name of the material.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The material or null.</returns>
        Task<Material?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the material.
        /// </summary>
        /// <param name="material">Material.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        Task UpdateAsync(Material material, CancellationToken cancellationToken = default);
    }
}
