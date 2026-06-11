using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Repositories.Materials;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.Materials
{
    public class MaterialRepositoryTest
    {
        /// <summary>
        /// Should add.
        /// </summary>
        [Fact]
        public async Task ShouldAddAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                await testSubject.AddAsync(new Material { Name = "Test" });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.Materials.AnyAsync(m => m.Name == "Test");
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                List<Material> materials = await testSubject.GetAllAsync();

                // Assert
                Assert.Collection(materials,
                    material =>
                    {
                        Assert.Equal(1, material.Id);
                        Assert.Equal("Handmade Cotton Gloves", material.Name);
                    },
                    material =>
                    {
                        Assert.Equal(3, material.Id);
                        Assert.Equal("Intelligent Steel Sausages", material.Name);
                    },
                    material =>
                    {
                        Assert.Equal(4, material.Id);
                        Assert.Equal("Rustic Plastic Bacon", material.Name);
                    },
                    material =>
                    {
                        Assert.Equal(2, material.Id);
                        Assert.Equal("Tasty Fresh Towels", material.Name);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                Material? material = await testSubject.GetByIdAsync(2);

                // Assert
                Assert.NotNull(material);
                Assert.Equal(2, material.Id);
                Assert.Equal("Tasty Fresh Towels", material.Name);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                Material? material = await testSubject.GetByNameAsync("Intelligent Steel Sausages");

                // Assert
                Assert.NotNull(material);
                Assert.Equal(3, material.Id);
                Assert.Equal("Intelligent Steel Sausages", material.Name);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                Material? material = await testSubject.GetByIdAsync(20);

                // Assert
                Assert.Null(material);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                Material? material = await testSubject.GetByNameAsync("Refined Concrete Pizza");

                // Assert
                Assert.Null(material);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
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
                await context.Materials.AddRangeAsync(
                    new Material { Id = 1, Name = "Handmade Cotton Gloves" },
                    new Material { Id = 2, Name = "Tasty Fresh Towels" },
                    new Material { Id = 3, Name = "Intelligent Steel Sausages" },
                    new Material { Id = 4, Name = "Rustic Plastic Bacon" });
                await context.SaveChangesAsync();

                // Act
                IMaterialRepository testSubject = new MaterialRepository(context);
                List<Material> materials = await testSubject.GetByIdsAsync(new[] { 2, 3 });

                // Assert
                Assert.Collection(materials,
                    material =>
                    {
                        Assert.Equal(2, material.Id);
                        Assert.Equal("Tasty Fresh Towels", material.Name);
                    },
                    material =>
                    {
                        Assert.Equal(3, material.Id);
                        Assert.Equal("Intelligent Steel Sausages", material.Name);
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
