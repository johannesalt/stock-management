using StockManagement.Data.Models;

namespace StockManagement.Services.Customers
{
    public interface ICustomerService
    {
        /// <summary>
        /// Adds the specified customer.
        /// </summary>
        /// <param name="customer">The customer to add.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default);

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
        /// <returns>The customers.</returns>
        Task<List<Customer>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the customer by Id.
        /// </summary>
        /// <param name="id">Id of the customer.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The customer or null.</returns>
        Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the customer by name.
        /// </summary>
        /// <param name="name">Name of the customer.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The customer or null.</returns>
        Task<Customer?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the customer.
        /// </summary>
        /// <param name="customer">The customer.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default);
    }
}
