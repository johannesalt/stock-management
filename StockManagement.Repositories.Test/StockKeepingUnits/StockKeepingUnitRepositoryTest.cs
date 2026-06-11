using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Repositories.StockKeepingUnits;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.StockKeepingUnits
{
    public class StockKeepingUnitRepositoryTest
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
                await context.Database.EnsureCreatedAsync();
                await context.Materials.AddAsync(new Material { Id = 1, Name = "Test" });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitRepository testSubject = new StockKeepingUnitRepository(context);
                await testSubject.AddAsync(new StockKeepingUnit
                {
                    AvailableQuantity = 0,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 10
                });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.StockKeepingUnits.AnyAsync();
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
                await context.StockKeepingUnits.AddRangeAsync(
                    new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 1, Quantity = 50 },
                    new StockKeepingUnit { AvailableQuantity = 36, Id = 2, Locked = false, MaterialId = 1, Quantity = 85 },
                    new StockKeepingUnit { AvailableQuantity = 47, Id = 3, Locked = false, MaterialId = 1, Quantity = 98 },
                    new StockKeepingUnit { AvailableQuantity = 58, Id = 4, Locked = false, MaterialId = 1, Quantity = 60 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitRepository testSubject = new StockKeepingUnitRepository(context);
                List<StockKeepingUnit> stockKeepingUnits = await testSubject.GetAllAsync();

                // Assert
                Assert.Collection(stockKeepingUnits,
                    stockKeepingUnit =>
                    {
                        Assert.Equal(10, stockKeepingUnit.AvailableQuantity);
                        Assert.Equal(1, stockKeepingUnit.Id);
                        Assert.False(stockKeepingUnit.Locked);
                        Assert.Equal(1, stockKeepingUnit.MaterialId);
                        Assert.Equal(50, stockKeepingUnit.Quantity);
                    },
                    stockKeepingUnit =>
                    {
                        Assert.Equal(36, stockKeepingUnit.AvailableQuantity);
                        Assert.Equal(2, stockKeepingUnit.Id);
                        Assert.False(stockKeepingUnit.Locked);
                        Assert.Equal(1, stockKeepingUnit.MaterialId);
                        Assert.Equal(85, stockKeepingUnit.Quantity);
                    },
                    stockKeepingUnit =>
                    {
                        Assert.Equal(47, stockKeepingUnit.AvailableQuantity);
                        Assert.Equal(3, stockKeepingUnit.Id);
                        Assert.False(stockKeepingUnit.Locked);
                        Assert.Equal(1, stockKeepingUnit.MaterialId);
                        Assert.Equal(98, stockKeepingUnit.Quantity);
                    },
                    stockKeepingUnit =>
                    {
                        Assert.Equal(58, stockKeepingUnit.AvailableQuantity);
                        Assert.Equal(4, stockKeepingUnit.Id);
                        Assert.False(stockKeepingUnit.Locked);
                        Assert.Equal(1, stockKeepingUnit.MaterialId);
                        Assert.Equal(60, stockKeepingUnit.Quantity);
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
                await context.StockKeepingUnits.AddRangeAsync(
                    new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 1, Quantity = 50 },
                    new StockKeepingUnit { AvailableQuantity = 36, Id = 2, Locked = false, MaterialId = 1, Quantity = 85 },
                    new StockKeepingUnit { AvailableQuantity = 47, Id = 3, Locked = false, MaterialId = 1, Quantity = 98 },
                    new StockKeepingUnit { AvailableQuantity = 58, Id = 4, Locked = false, MaterialId = 1, Quantity = 60 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitRepository testSubject = new StockKeepingUnitRepository(context);
                StockKeepingUnit? stockKeepingUnit = await testSubject.GetByIdAsync(2);

                // Assert
                Assert.NotNull(stockKeepingUnit);
                Assert.False(stockKeepingUnit.Locked);
                Assert.Equal(36, stockKeepingUnit.AvailableQuantity);
                Assert.Equal(2, stockKeepingUnit.Id);
                Assert.Equal(1, stockKeepingUnit.MaterialId);
                Assert.Equal(85, stockKeepingUnit.Quantity);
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
                await context.StockKeepingUnits.AddRangeAsync(
                    new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 1, Quantity = 50 },
                    new StockKeepingUnit { AvailableQuantity = 36, Id = 2, Locked = false, MaterialId = 1, Quantity = 85 },
                    new StockKeepingUnit { AvailableQuantity = 47, Id = 3, Locked = false, MaterialId = 1, Quantity = 98 },
                    new StockKeepingUnit { AvailableQuantity = 58, Id = 4, Locked = false, MaterialId = 1, Quantity = 60 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitRepository testSubject = new StockKeepingUnitRepository(context);
                List<StockKeepingUnit> stockKeepingUnits = await testSubject.GetByIdsAsync([2, 3]);

                // Assert
                Assert.Collection(stockKeepingUnits,
                    stockKeepingUnit =>
                    {
                        Assert.Equal(36, stockKeepingUnit.AvailableQuantity);
                        Assert.Equal(2, stockKeepingUnit.Id);
                        Assert.False(stockKeepingUnit.Locked);
                        Assert.Equal(1, stockKeepingUnit.MaterialId);
                        Assert.Equal(85, stockKeepingUnit.Quantity);
                    },
                    stockKeepingUnit =>
                    {
                        Assert.Equal(47, stockKeepingUnit.AvailableQuantity);
                        Assert.Equal(3, stockKeepingUnit.Id);
                        Assert.False(stockKeepingUnit.Locked);
                        Assert.Equal(1, stockKeepingUnit.MaterialId);
                        Assert.Equal(98, stockKeepingUnit.Quantity);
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
                await context.StockKeepingUnits.AddRangeAsync(
                    new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 1, Quantity = 50 },
                    new StockKeepingUnit { AvailableQuantity = 36, Id = 2, Locked = false, MaterialId = 1, Quantity = 85 },
                    new StockKeepingUnit { AvailableQuantity = 47, Id = 3, Locked = false, MaterialId = 1, Quantity = 98 },
                    new StockKeepingUnit { AvailableQuantity = 58, Id = 4, Locked = false, MaterialId = 1, Quantity = 60 });
                await context.SaveChangesAsync();

                // Act
                IStockKeepingUnitRepository testSubject = new StockKeepingUnitRepository(context);
                StockKeepingUnit? stockKeepingUnit = await testSubject.GetByIdAsync(10);

                // Assert
                Assert.Null(stockKeepingUnit);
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
