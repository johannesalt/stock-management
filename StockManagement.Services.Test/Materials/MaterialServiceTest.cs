using Moq;
using StockManagement.Data.Models;
using StockManagement.Repositories;
using StockManagement.Repositories.Materials;
using StockManagement.Services.Materials;

namespace StockManagement.Services.Test.Materials
{
    public class MaterialServiceTest
    {
        /// <summary>
        /// Should call <see cref="IRepository{Material}.AddAsync(Material, CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallAddAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.AddAsync(It.Is<Material>(c => c.Id == 0 && c.Name == "Rustic Plastic Bacon"), cancellationToken)).Returns(Task.CompletedTask);
            repository.Setup(r => r.GetByNameAsync(It.IsAny<string>(), cancellationToken)).ReturnsAsync((Material?)null);
            repository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);
            await testSubject.AddAsync(new Material { Name = "Rustic Plastic Bacon" }, cancellationToken);

            // Assert
            repository.Verify(r => r.AddAsync(It.Is<Material>(c => c.Id == 0 && c.Name == "Rustic Plastic Bacon"), cancellationToken), Times.Once);
            repository.Verify(r => r.GetByNameAsync("Rustic Plastic Bacon", cancellationToken), Times.Once);
            repository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should throw an invalid data exception on add.
        /// </summary>
        [Fact]
        public async Task ShouldThrowInvalidDataException()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByNameAsync(It.IsAny<string>(), cancellationToken)).ReturnsAsync(new Material { Id = 2, Name = "Rustic Plastic Bacon" });

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);

            // Assert
            await Assert.ThrowsAsync<InvalidDataException>(async () =>
            {
                await testSubject.AddAsync(new Material { Name = "Rustic Plastic Bacon" }, cancellationToken);
            });
        }

        /// <summary>
        /// Should call <see cref="IMaterialRepository.CountAsync(CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallCountAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.CountAsync(cancellationToken)).ReturnsAsync(0);

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);
            int count = await testSubject.CountAsync(cancellationToken);

            // Assert
            Assert.Equal(0, count);

            repository.Verify(r => r.CountAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IMaterialRepository.GetAllAsync(CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallGetAllAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<Material>());

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);
            List<Material> materials = await testSubject.GetAllAsync(cancellationToken);

            // Assert
            Assert.Empty(materials);

            repository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IRepository{Material}.GetByIdAsync(int, CancellationToken)" />
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task ShouldCallGetByIdAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new Material { Id = 1, Name = "Test" });

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);
            Material? material = await testSubject.GetByIdAsync(1, cancellationToken);

            // Assert
            Assert.NotNull(material);
            Assert.Equal(1, material.Id);
            Assert.Equal("Test", material.Name);

            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should update the material.
        /// </summary>
        [Fact]
        public async Task ShouldUpdateAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Material material = new Material { Id = 1, Name = "Test" };

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(material);
            repository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);
            repository.Setup(r => r.Update(material));

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);
            await testSubject.UpdateAsync(new Material { Id = 1, Name = "Rustic Plastic Bacon" }, cancellationToken);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            repository.Verify(r => r.Update(material), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should throw an entity not found exception.
        /// </summary>
        [Fact]
        public async Task ShouldThrowEntityNotFoundException()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IMaterialRepository> repository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync((Material?)null);

            // Act
            IMaterialService testSubject = new MaterialService(repository.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                Material material = new Material { Id = 1, Name = "Rustic Plastic Bacon" };
                await testSubject.UpdateAsync(material, cancellationToken);
            });

            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }
    }
}
