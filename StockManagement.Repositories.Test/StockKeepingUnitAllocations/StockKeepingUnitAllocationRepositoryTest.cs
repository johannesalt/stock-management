using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.StockKeepingUnitAllocations
{
    public class StockKeepingUnitAllocationRepositoryTest
    {
        /// <summary>
        /// Should add.
        /// </summary>
        [Fact]
        public async Task ShouldAddAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                DateTimeOffset createdOn = DateTimeOffset.UtcNow;

                // Arrange
                await context.Materials.AddAsync(new Material { Id = 1, Name = "Test" });
                await context.StockKeepingUnits.AddAsync(new StockKeepingUnit { AvailableQuantity = 0, Id = 1, Locked = false, Quantity = 0 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitAllocationRepository testSubject = new StockKeepingUnitAllocationRepository(context);
                await testSubject.AddAsync(new StockKeepingUnitAllocation
                {
                    CreatedOn = createdOn,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1
                });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.StockKeepingUnitAllocations.AnyAsync();
                Assert.True(exists);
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
                DateTimeOffset createdOn = DateTimeOffset.UtcNow;

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.StockKeepingUnitAllocations.AddRangeAsync(
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 1, OrderId = 1, OrderItemNumber = 10, Quantity = 10, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 2, OrderId = 1, OrderItemNumber = 20, Quantity = 75, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 3, OrderId = 1, OrderItemNumber = 30, Quantity = 65, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 4, OrderId = 1, OrderItemNumber = 40, Quantity = 98, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitAllocationRepository testSubject = new StockKeepingUnitAllocationRepository(context);
                StockKeepingUnitAllocation? stockKeepingUnitAllocation = await testSubject.GetByIdAsync(2);

                // Assert
                Assert.NotNull(stockKeepingUnitAllocation);
                Assert.Equal(createdOn, stockKeepingUnitAllocation.CreatedOn);
                Assert.Equal(2, stockKeepingUnitAllocation.Id);
                Assert.Equal(1, stockKeepingUnitAllocation.OrderId);
                Assert.Equal(20, stockKeepingUnitAllocation.OrderItemNumber);
                Assert.Equal(75, stockKeepingUnitAllocation.Quantity);
                Assert.Equal(StockKeepingUnitAllocationStatus.Allocated, stockKeepingUnitAllocation.Status);
                Assert.Equal(1, stockKeepingUnitAllocation.StockKeepingUnitId);
            }
        }

        /// <summary>
        /// Should return null when Id does not exists.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullIdDoesNotExistsAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                DateTimeOffset createdOn = DateTimeOffset.UtcNow;

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.StockKeepingUnitAllocations.AddRangeAsync(
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 1, OrderId = 1, OrderItemNumber = 10, Quantity = 10, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 2, OrderId = 1, OrderItemNumber = 20, Quantity = 75, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 3, OrderId = 1, OrderItemNumber = 30, Quantity = 65, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 4, OrderId = 1, OrderItemNumber = 40, Quantity = 98, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitAllocationRepository testSubject = new StockKeepingUnitAllocationRepository(context);
                StockKeepingUnitAllocation? stockKeepingUnitAllocation = await testSubject.GetByIdAsync(10);

                // Assert
                Assert.Null(stockKeepingUnitAllocation);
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
                DateTimeOffset createdOn = DateTimeOffset.UtcNow;

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.StockKeepingUnitAllocations.AddRangeAsync(
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 1, OrderId = 1, OrderItemNumber = 10, Quantity = 10, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 2, OrderId = 2, OrderItemNumber = 10, Quantity = 75, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 3, OrderId = 2, OrderItemNumber = 20, Quantity = 65, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 4, OrderId = 1, OrderItemNumber = 20, Quantity = 98, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitAllocationRepository testSubject = new StockKeepingUnitAllocationRepository(context);
                List<StockKeepingUnitAllocation> stockKeepingUnitAllocations = await testSubject.GetByOrderIdAsync(2);

                // Assert
                Assert.Collection(stockKeepingUnitAllocations,
                    allocation =>
                    {
                        Assert.Equal(createdOn, allocation.CreatedOn);
                        Assert.Equal(2, allocation.Id);
                        Assert.Equal(2, allocation.OrderId);
                        Assert.Equal(10, allocation.OrderItemNumber);
                        Assert.Equal(75, allocation.Quantity);
                        Assert.Equal(StockKeepingUnitAllocationStatus.Allocated, allocation.Status);
                        Assert.Equal(1, allocation.StockKeepingUnitId);
                    },
                    allocation =>
                    {
                        Assert.Equal(createdOn, allocation.CreatedOn);
                        Assert.Equal(3, allocation.Id);
                        Assert.Equal(2, allocation.OrderId);
                        Assert.Equal(20, allocation.OrderItemNumber);
                        Assert.Equal(65, allocation.Quantity);
                        Assert.Equal(StockKeepingUnitAllocationStatus.Allocated, allocation.Status);
                        Assert.Equal(2, allocation.StockKeepingUnitId);
                    });
            }
        }

        /// <summary>
        /// Should return by order item Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnByOrderItemIdAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                DateTimeOffset createdOn = DateTimeOffset.UtcNow;

                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.StockKeepingUnitAllocations.AddRangeAsync(
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 1, OrderId = 1, OrderItemNumber = 10, Quantity = 10, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 2, OrderId = 1, OrderItemNumber = 10, Quantity = 75, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 1 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 3, OrderId = 1, OrderItemNumber = 20, Quantity = 65, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 },
                    new StockKeepingUnitAllocation { CreatedOn = createdOn, Id = 4, OrderId = 1, OrderItemNumber = 20, Quantity = 98, Status = StockKeepingUnitAllocationStatus.Allocated, StockKeepingUnitId = 2 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitAllocationRepository testSubject = new StockKeepingUnitAllocationRepository(context);
                List<StockKeepingUnitAllocation> stockKeepingUnitAllocations = await testSubject.GetByOrderItemIdAsync(new OrderItemId(1, 20));

                // Assert
                Assert.Collection(stockKeepingUnitAllocations,
                    allocation =>
                    {
                        Assert.Equal(createdOn, allocation.CreatedOn);
                        Assert.Equal(3, allocation.Id);
                        Assert.Equal(1, allocation.OrderId);
                        Assert.Equal(20, allocation.OrderItemNumber);
                        Assert.Equal(65, allocation.Quantity);
                        Assert.Equal(StockKeepingUnitAllocationStatus.Allocated, allocation.Status);
                        Assert.Equal(2, allocation.StockKeepingUnitId);
                    },
                    allocation =>
                    {
                        Assert.Equal(createdOn, allocation.CreatedOn);
                        Assert.Equal(4, allocation.Id);
                        Assert.Equal(1, allocation.OrderId);
                        Assert.Equal(20, allocation.OrderItemNumber);
                        Assert.Equal(98, allocation.Quantity);
                        Assert.Equal(StockKeepingUnitAllocationStatus.Allocated, allocation.Status);
                        Assert.Equal(2, allocation.StockKeepingUnitId);
                    });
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
