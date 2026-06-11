using StockManagement.Data.Models;
using StockManagement.Repositories.Customers;
using StockManagement.Repositories.Orders;

namespace StockManagement.Services.Customers
{
    public class CustomerService : ICustomerService
    {
        /// <summary>
        /// Used to add, retrieve and update customers.
        /// </summary>
        private readonly ICustomerRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="IOrderRepository" /> class.
        /// </summary>
        /// <param name="repository">Used to add, retrieve and update customers.</param>
        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(customer.Name))
            {
                throw new InvalidDataException();
            }

            Customer? existing = await GetByNameAsync(customer.Name, cancellationToken);
            if (existing != null)
            {
                throw new InvalidDataException();
            }

            await _repository.AddAsync(customer, cancellationToken);
            await _repository.SaveAsync(cancellationToken);
            return customer;
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            int count = await _repository.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Customer> customers = await _repository.GetAllAsync(cancellationToken);
            return customers;
        }

        /// <inheritdoc />
        public async Task<List<Customer>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<Customer> customers = await _repository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return customers;
        }

        /// <inheritdoc />
        public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Customer? customer = await _repository.GetByIdAsync(id, cancellationToken);
            return customer;
        }

        /// <inheritdoc />
        public async Task<Customer?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            Customer? customer = await _repository.GetByNameAsync(name, cancellationToken);
            return customer;
        }

        /// <inheritdoc />
        public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            Customer? entity = await GetByIdAsync(customer.Id, cancellationToken);
            if (entity == null)
            {
                throw new EntityNotFoundException();
            }

            entity.Name = customer.Name;

            _repository.Update(entity);
            await _repository.SaveAsync(cancellationToken);
        }
    }
}
