using StockManagement.Data.Models;

namespace StockManagement.Repositories.Customers
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        /// <summary>
        /// Gets the total number of customers.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Total number of customers.</returns>
        Task<int> CountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all customer.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>All customers.</returns>
        Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all customers.
        /// </summary>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Ther customers.</returns>
        Task<List<Customer>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the customer by name or null if no customer found.
        /// </summary>
        /// <param name="name">Name of the customer.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The customer or null.</returns>
        Task<Customer?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}