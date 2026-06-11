using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Repositories.Customers;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.Customers
{
    public class CustomerRepositoryTest
    {
        /// <summary>
        /// Should add.
        /// </summary>
        [Fact]
        public async Task ShouldAddAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                await testSubject.AddAsync(new Customer
                {
                    Name = "Test"
                });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.Customers.AnyAsync(c => c.Name == "Test");
                Assert.True(exists);
            }
        }

        /// <summary>
        /// Should return all.
        /// </summary>
        [Fact]
        public async Task ShouldReturnAllAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                List<Customer> customers = await testSubject.GetAllAsync();

                // Assert
                Assert.Collection(customers,
                    customer =>
                    {
                        Assert.Equal(4, customer.Id);
                        Assert.Equal("Dow Chemical", customer.Name);
                    },
                    customer =>
                    {
                        Assert.Equal(1, customer.Id);
                        Assert.Equal("Meritage Homes", customer.Name);
                    },
                    customer =>
                    {
                        Assert.Equal(2, customer.Id);
                        Assert.Equal("Timken", customer.Name);
                    },
                    customer =>
                    {
                        Assert.Equal(3, customer.Id);
                        Assert.Equal("Tribune Media", customer.Name);
                    });
            }
        }

        /// <summary>
        /// Should return by Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnByIdAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                Customer? customer = await testSubject.GetByIdAsync(2);

                // Assert
                Assert.NotNull(customer);
                Assert.Equal(2, customer.Id);
                Assert.Equal("Timken", customer.Name);
            }
        }

        /// <summary>
        /// Should return by name.
        /// </summary>
        [Fact]
        public async Task ShouldReturnByNameAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                Customer? customer = await testSubject.GetByNameAsync("Tribune Media");

                // Assert
                Assert.NotNull(customer);
                Assert.Equal(3, customer.Id);
                Assert.Equal("Tribune Media", customer.Name);
            }
        }

        /// <summary>
        /// Should return null when Id does not exists.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullWhenIdDoesNotExistsAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                Customer? customer = await testSubject.GetByIdAsync(10);

                // Assert
                Assert.Null(customer);
            }
        }

        /// <summary>
        /// Should return null when name does not exists.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullWhenNameDoesNotExistsAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                Customer? customer = await testSubject.GetByNameAsync("Test");

                // Assert
                Assert.Null(customer);
            }
        }

        /// <summary>
        /// Should return the count.
        /// </summary>
        [Fact]
        public async Task ShouldReturnCountAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                ICustomerRepository testSubject = new CustomerRepository(context);
                int count = await testSubject.CountAsync();

                // Assert
                Assert.Equal(4, count);
            }
        }

        /// <summary>
        /// Gets the options to create a new EF core context instance.
        /// </summary>
        /// <param name="name">Name of the in-memory database.</param>
        /// <returns>The options to create a new EF core context.</returns>
        private DbContextOptions<StockManagementContext> CreateOptions([CallerFilePath] string filePath = "", [CallerMemberName] string name = "")
        {
            return new DbContextOptionsBuilder<StockManagementContext>()
                .UseInMemoryDatabase($"{filePath}-{name}")
                .Options;
        }
    }
}
