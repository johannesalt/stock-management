using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;

namespace StockManagement.Repositories.Customers
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public CustomerRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            int count = await _context.Customers.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Customer> customers = await _context.Customers
                .OrderBy(customer => customer.Name)
                .ToListAsync(cancellationToken);
            return customers;
        }

        /// <inheritdoc />
        public async Task<List<Customer>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<Customer> customers = await _context.Customers
                .OrderBy(customer => customer.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return customers;
        }

        /// <inheritdoc />
        public override async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Customer? customer = await FindAsync(customer => customer.Id == id, cancellationToken);
            return customer;
        }

        /// <inheritdoc />
        public async Task<Customer?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            Customer? customer = await FindAsync(customer => customer.Name == name, cancellationToken);
            return customer;
        }
    }
}