using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.OrderItems
{
    public class OrderItemRepositoryTest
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                await testSubject.AddAsync(new OrderItem
                {
                    CreatedOn = DateTimeOffset.UtcNow,
                    ItemNumber = 10,
                    MaterialId = 2,
                    ModifiedOn = DateTimeOffset.UtcNow,
                    OrderId = 1,
                    Quantity = 10,
                    Status = OrderStatus.Created,
                });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.OrderItems.AnyAsync(item => item.OrderId == 1 && item.ItemNumber == 10);
                Assert.True(exists);
            }
        }

        /// <summary>
        /// Should return count by order Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnCountByOrderIdAsync()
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.Orders.AddRangeAsync(
                    new Order { CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.OrderItems.AddRangeAsync(
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 1, Quantity = 10, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 2, OrderId = 1, Quantity = 20, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 10, MaterialId = 3, OrderId = 2, Quantity = 30, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 4, OrderId = 2, Quantity = 40, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                int count = await testSubject.CountByOrderIdAsync(2);

                // Assert
                Assert.Equal(2, count);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.Orders.AddRangeAsync(
                    new Order { CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.OrderItems.AddRangeAsync(
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 1, Quantity = 10, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 2, OrderId = 1, Quantity = 20, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 10, MaterialId = 3, OrderId = 2, Quantity = 30, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 4, OrderId = 2, Quantity = 40, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                OrderItem? orderItem = await testSubject.GetByIdAsync(new OrderItemId(1, 20));

                // Assert
                Assert.NotNull(orderItem);

                Assert.Equal(20, orderItem.ItemNumber);
                Assert.Equal(2, orderItem.MaterialId);
                Assert.Equal(1, orderItem.OrderId);
                Assert.Equal(20, orderItem.Quantity);
                Assert.Equal(OrderStatus.Created, orderItem.Status);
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
                await context.Database.EnsureCreatedAsync();
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.Orders.AddRangeAsync(
                    new Order { CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.OrderItems.AddRangeAsync(
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 1, Quantity = 10, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 2, OrderId = 1, Quantity = 20, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 10, MaterialId = 3, OrderId = 2, Quantity = 30, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 4, OrderId = 2, Quantity = 40, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                List<OrderItem> orderItems = await testSubject.GetByIdsAsync(
                [
                    new OrderItemId(1, 10),
                    new OrderItemId(2, 10),
                    new OrderItemId(2, 20),
                ]);

                // Assert
                Assert.Collection(orderItems,
                    orderItem =>
                    {
                        Assert.Equal(10, orderItem.ItemNumber);
                        Assert.Equal(1, orderItem.MaterialId);
                        Assert.Equal(1, orderItem.OrderId);
                        Assert.Equal(10, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Created, orderItem.Status);
                    },
                    orderItem =>
                    {
                        Assert.Equal(10, orderItem.ItemNumber);
                        Assert.Equal(3, orderItem.MaterialId);
                        Assert.Equal(2, orderItem.OrderId);
                        Assert.Equal(30, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Created, orderItem.Status);
                    },
                    orderItem =>
                    {
                        Assert.Equal(20, orderItem.ItemNumber);
                        Assert.Equal(4, orderItem.MaterialId);
                        Assert.Equal(2, orderItem.OrderId);
                        Assert.Equal(40, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Created, orderItem.Status);
                    });
            }
        }

        /// <summary>
        /// Should return by order Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnByOrderIdAsync()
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.Orders.AddRangeAsync(
                    new Order { CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.OrderItems.AddRangeAsync(
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 1, Quantity = 10, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 2, OrderId = 1, Quantity = 20, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 10, MaterialId = 3, OrderId = 2, Quantity = 30, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 4, OrderId = 2, Quantity = 40, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                List<OrderItem> orderItems = await testSubject.GetByOrderIdAsync(2);

                // Assert
                Assert.Collection(orderItems,
                    orderItem =>
                    {
                        Assert.Equal(10, orderItem.ItemNumber);
                        Assert.Equal(3, orderItem.MaterialId);
                        Assert.Equal(30, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Created, orderItem.Status);
                    },
                    orderItem =>
                    {
                        Assert.Equal(20, orderItem.ItemNumber);
                        Assert.Equal(4, orderItem.MaterialId);
                        Assert.Equal(40, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Created, orderItem.Status);
                    });
            }
        }

        /// <summary>
        /// Should return neither canceled nor delivered order items by material Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNeitherCanceledNorDeliveredByMaterialIdAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Customers.AddRangeAsync(
                    new Customer { Id = 1, Name = "Meritage Homes" },
                    new Customer { Id = 2, Name = "Timken" },
                    new Customer { Id = 3, Name = "Tribune Media" },
                    new Customer { Id = 4, Name = "Dow Chemical" });
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" });
                await context.Orders.AddRangeAsync(
                    new Order { CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Processed },
                    new Order { CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Processed });
                await context.OrderItems.AddRangeAsync(
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 1, Quantity = 10, Status = OrderStatus.Allocated | OrderStatus.Processed },
                    new OrderItem { ItemNumber = 20, MaterialId = 1, OrderId = 1, Quantity = 20, Status = OrderStatus.Insufficient | OrderStatus.Processed },
                    new OrderItem { ItemNumber = 30, MaterialId = 1, OrderId = 1, Quantity = 20, Status = OrderStatus.Delivered | OrderStatus.Processed },
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 2, Quantity = 30, Status = OrderStatus.Insufficient | OrderStatus.Processed },
                    new OrderItem { ItemNumber = 20, MaterialId = 2, OrderId = 2, Quantity = 40, Status = OrderStatus.Insufficient | OrderStatus.Processed },
                    new OrderItem { ItemNumber = 30, MaterialId = 2, OrderId = 2, Quantity = 40, Status = OrderStatus.Canceled | OrderStatus.Processed });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                List<OrderItem> orderItems = await testSubject.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1);

                // Assert
                Assert.Collection(orderItems,
                    orderItem =>
                    {
                        Assert.Equal(10, orderItem.ItemNumber);
                        Assert.Equal(1, orderItem.MaterialId);
                        Assert.Equal(10, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Allocated | OrderStatus.Processed, orderItem.Status);
                    },
                    orderItem =>
                    {
                        Assert.Equal(20, orderItem.ItemNumber);
                        Assert.Equal(1, orderItem.MaterialId);
                        Assert.Equal(20, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Insufficient | OrderStatus.Processed, orderItem.Status);
                    },
                    orderItem =>
                    {
                        Assert.Equal(10, orderItem.ItemNumber);
                        Assert.Equal(1, orderItem.MaterialId);
                        Assert.Equal(30, orderItem.Quantity);
                        Assert.Equal(OrderStatus.Insufficient | OrderStatus.Processed, orderItem.Status);
                    });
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.Orders.AddRangeAsync(
                    new Order { CustomerId = 1, Id = 1, Priority = Priority.Normal, Status = OrderStatus.Created },
                    new Order { CustomerId = 2, Id = 2, Priority = Priority.Normal, Status = OrderStatus.Created });
                await context.OrderItems.AddRangeAsync(
                    new OrderItem { ItemNumber = 10, MaterialId = 1, OrderId = 1, Quantity = 10, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 2, OrderId = 1, Quantity = 20, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 10, MaterialId = 3, OrderId = 2, Quantity = 30, Status = OrderStatus.Created },
                    new OrderItem { ItemNumber = 20, MaterialId = 4, OrderId = 2, Quantity = 40, Status = OrderStatus.Created });
                await context.SaveChangesAsync();

                // Act
                IOrderItemRepository testSubject = new OrderItemRepository(context);
                OrderItem? orderItem = await testSubject.GetByIdAsync(new OrderItemId(10, 20));

                // Assert
                Assert.Null(orderItem);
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
