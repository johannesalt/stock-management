using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.Orders;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.Orders
{
    public class OrderRepositoryTest
    {
        /// <summary>
        /// Should add.
        /// </summary>
        [Fact]
        public async Task ShouldAddAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                DateTimeOffset createdOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero);

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                await testSubject.AddAsync(new Order
                {
                    CreatedOn = createdOn,
                    CustomerId = 2,
                    Id = 1,
                    ModifiedOn = createdOn,
                    Priority = Priority.Normal,
                    Status = OrderStatus.Created,
                });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.Orders.AnyAsync(item => item.Id == 1);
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
                DateTimeOffset createdOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero);

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = createdOn, CustomerId = 1, Id = 1, ModifiedOn = createdOn, Priority = Priority.Low, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 2, Id = 2, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 3, Id = 3, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 4, Id = 4, ModifiedOn = createdOn, Priority = Priority.High, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                List<Order> orders = await testSubject.GetAllAsync();

                // Assert
                Assert.Collection(orders,
                    order =>
                    {
                        Assert.Equal(createdOn, order.CreatedOn);
                        Assert.Equal(1, order.CustomerId);
                        Assert.Equal(1, order.Id);
                        Assert.Equal(createdOn, order.ModifiedOn);
                        Assert.Equal(Priority.Low, order.Priority);
                        Assert.Equal(OrderStatus.Created, order.Status);
                    },
                    order =>
                    {
                        Assert.Equal(createdOn, order.CreatedOn);
                        Assert.Equal(2, order.CustomerId);
                        Assert.Equal(2, order.Id);
                        Assert.Equal(createdOn, order.ModifiedOn);
                        Assert.Equal(Priority.Normal, order.Priority);
                        Assert.Equal(OrderStatus.Created, order.Status);
                    },
                    order =>
                    {
                        Assert.Equal(createdOn, order.CreatedOn);
                        Assert.Equal(3, order.CustomerId);
                        Assert.Equal(3, order.Id);
                        Assert.Equal(createdOn, order.ModifiedOn);
                        Assert.Equal(Priority.Normal, order.Priority);
                        Assert.Equal(OrderStatus.Created, order.Status);
                    },
                    order =>
                    {
                        Assert.Equal(createdOn, order.CreatedOn);
                        Assert.Equal(4, order.CustomerId);
                        Assert.Equal(4, order.Id);
                        Assert.Equal(createdOn, order.ModifiedOn);
                        Assert.Equal(Priority.High, order.Priority);
                        Assert.Equal(OrderStatus.Created, order.Status);
                    });
            }
        }

        /// <summary>
        /// Should return by Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnById()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                DateTimeOffset createdOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero);

                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = createdOn, CustomerId = 1, Id = 1, ModifiedOn = createdOn, Priority = Priority.Low, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 2, Id = 2, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 3, Id = 3, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 4, Id = 4, ModifiedOn = createdOn, Priority = Priority.High, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetByIdAsync(2);

                // Assert
                Assert.NotNull(order);
                Assert.Equal(createdOn, order.CreatedOn);
                Assert.Equal(2, order.CustomerId);
                Assert.Equal(2, order.Id);
                Assert.Equal(createdOn, order.ModifiedOn);
                Assert.Equal(Priority.Normal, order.Priority);
                Assert.Equal(OrderStatus.Created, order.Status);
            }
        }

        /// <summary>
        /// Should return count:
        /// </summary>
        [Fact]
        public async Task ShouldReturnCountAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                DateTimeOffset createdOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero);

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = createdOn, CustomerId = 1, Id = 1, ModifiedOn = createdOn, Priority = Priority.Low, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 2, Id = 2, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 3, Id = 3, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 4, Id = 4, ModifiedOn = createdOn, Priority = Priority.High, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                int count = await testSubject.CountAsync();

                // Assert
                Assert.Equal(4, count);
            }
        }

        /// <summary>
        /// Should return by Ids.
        /// </summary>
        [Fact]
        public async Task ShouldReturnByIdsAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                DateTimeOffset createdOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero);

                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = createdOn, CustomerId = 1, Id = 1, ModifiedOn = createdOn, Priority = Priority.Low, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 2, Id = 2, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 3, Id = 3, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 4, Id = 4, ModifiedOn = createdOn, Priority = Priority.High, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                List<Order> orders = await testSubject.GetByIdsAsync([1, 2]);

                // Assert
                Assert.Collection(orders,
                    order =>
                    {
                        Assert.Equal(createdOn, order.CreatedOn);
                        Assert.Equal(1, order.CustomerId);
                        Assert.Equal(1, order.Id);
                        Assert.Equal(createdOn, order.ModifiedOn);
                        Assert.Equal(Priority.Low, order.Priority);
                        Assert.Equal(OrderStatus.Created, order.Status);
                    },
                    order =>
                    {
                        Assert.Equal(createdOn, order.CreatedOn);
                        Assert.Equal(2, order.CustomerId);
                        Assert.Equal(2, order.Id);
                        Assert.Equal(createdOn, order.ModifiedOn);
                        Assert.Equal(Priority.Normal, order.Priority);
                        Assert.Equal(OrderStatus.Created, order.Status);
                    });
            }
        }

        /// <summary>
        /// Should return an empty list when all orders were processed.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullWhenAllOrdersWereProcessed()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 3, 0, 0, 0, TimeSpan.Zero), CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 4, 0, 0, 0, TimeSpan.Zero), CustomerId = 3, Id = 3, Priority = Priority.Normal, Status = OrderStatus.Insufficient | OrderStatus.Processed });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetNextOrderAsync();

                // Assert
                Assert.Null(order);
            }
        }

        /// <summary>
        /// Should return order with highest priority.
        /// </summary>
        [Fact]
        public async Task ShouldReturnWithHighestPriority()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 1, Id = 1, Priority = Priority.Low, Status = OrderStatus.Created },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 2, Id = 2, Priority = Priority.High, Status = OrderStatus.Created },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 3, Id = 3, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetNextOrderAsync();

                // Assert
                Assert.NotNull(order);

                Assert.Equal(new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), order.CreatedOn);
                Assert.Equal(2, order.CustomerId);
                Assert.Equal(2, order.Id);
                Assert.Equal(Priority.High, order.Priority);
                Assert.Equal(OrderStatus.Created, order.Status);
            }
        }

        /// <summary>
        /// Should return null when Id does not exists
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullWhenIdDoesNotExists()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                DateTimeOffset createdOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero);

                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = createdOn, CustomerId = 1, Id = 1, ModifiedOn = createdOn, Priority = Priority.Low, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 2, Id = 2, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 3, Id = 3, ModifiedOn = createdOn, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = createdOn, CustomerId = 4, Id = 4, ModifiedOn = createdOn, Priority = Priority.High, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetByIdAsync(20);

                // Assert
                Assert.Null(order);
            }
        }

        /// <summary>
        /// Should return null when no orders has status material check required.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullWhenNotOrderHasStatusMaterialCheckRequiredAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 3, 0, 0, 0, TimeSpan.Zero), CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 4, 0, 0, 0, TimeSpan.Zero), CustomerId = 3, Id = 3, Priority = Priority.Normal, Status = OrderStatus.Insufficient | OrderStatus.Processed });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetNextMaterialCheckRequiredAsync();

                // Assert
                Assert.Null(order);
            }
        }

        /// <summary>
        /// Should return newest order.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNewestOrderAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 3, 0, 0, 0, TimeSpan.Zero), CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 4, 0, 0, 0, TimeSpan.Zero), CustomerId = 3, Id = 3, Priority = Priority.Normal, Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetNextMaterialCheckRequiredAsync();

                // Assert
                Assert.NotNull(order);

                Assert.Equal(new DateTimeOffset(2026, 6, 4, 0, 0, 0, TimeSpan.Zero), order.CreatedOn);
                Assert.Equal(3, order.CustomerId);
                Assert.Equal(3, order.Id);
                Assert.Equal(Priority.Normal, order.Priority);
                Assert.Equal(OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed, order.Status);
            }
        }

        /// <summary>
        /// Should return oldest order.
        /// </summary>
        [Fact]
        public async Task ShouldReturnOldestOrderAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 3, 0, 0, 0, TimeSpan.Zero), CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 4, 0, 0, 0, TimeSpan.Zero), CustomerId = 3, Id = 3, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetNextOrderAsync();

                // Assert
                Assert.NotNull(order);

                Assert.Equal(new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), order.CreatedOn);
                Assert.Equal(2, order.CustomerId);
                Assert.Equal(2, order.Id);
                Assert.Equal(Priority.Normal, order.Priority);
                Assert.Equal(OrderStatus.Created, order.Status);
            }
        }

        /// <summary>
        /// Should return order with lowest priority.
        /// </summary>
        [Fact]
        public async Task ShouldReturnWithLowestPriority()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.Orders.AddRangeAsync(
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 1, Id = 1, Priority = Priority.High, Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 2, Id = 2, Priority = Priority.Low, Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed },
                    new Order { CreatedOn = new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), CustomerId = 3, Id = 3, Priority = Priority.Normal, Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed });
                await context.SaveChangesAsync();

                // Act
                IOrderRepository testSubject = new OrderRepository(context);
                Order? order = await testSubject.GetNextMaterialCheckRequiredAsync();

                // Assert
                Assert.NotNull(order);

                Assert.Equal(new DateTimeOffset(2026, 6, 2, 0, 0, 0, TimeSpan.Zero), order.CreatedOn);
                Assert.Equal(2, order.CustomerId);
                Assert.Equal(2, order.Id);
                Assert.Equal(Priority.Low, order.Priority);
                Assert.Equal(OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.Processed, order.Status);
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
