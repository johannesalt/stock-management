using Moq;
using StockManagement.Data.Models;
using StockManagement.Repositories;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.StockKeepingUnits;

namespace StockManagement.Services.Test.StockKeepingUnits
{
    public class StockKeepingUnitServiceTest
    {
        /// <summary>
        /// Should call <see cref="IRepository{StockKeepingUnit}.AddAsync(StockKeepingUnit, CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallAddAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IStockKeepingUnitRepository> repository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            repository.Setup(r => r.AddAsync(It.IsAny<StockKeepingUnit>(), cancellationToken)).Returns(Task.CompletedTask);
            repository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            // Act
            IStockKeepingUnitService testSubject = new StockKeepingUnitService(repository.Object);
            await testSubject.AddAsync(new StockKeepingUnit { AvailableQuantity = 10, Locked = false, MaterialId = 1, Quantity = 50 }, cancellationToken);

            // Assert
            repository.Verify(r => r.AddAsync(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 10 &&
                sku.Id == 0 &&
                sku.Locked == false &&
                sku.MaterialId == 1 &&
                sku.Quantity == 50), cancellationToken), Times.Once);
            repository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IStockKeepingUnitRepository.GetAllAsync(CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallGetAllAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IStockKeepingUnitRepository> repository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>());

            // Act
            IStockKeepingUnitService testSubject = new StockKeepingUnitService(repository.Object);
            List<StockKeepingUnit> stockKeepingUnits = await testSubject.GetAllAsync(cancellationToken);

            // Assert
            Assert.Empty(stockKeepingUnits);

            repository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IRepository{StockKeepingUnit}.GetByIdAsync(int, CancellationToken)" />
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task ShouldCallGetByIdAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IStockKeepingUnitRepository> repository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 1, Quantity = 50 });

            // Act
            IStockKeepingUnitService testSubject = new StockKeepingUnitService(repository.Object);
            StockKeepingUnit? stockKeepingUnit = await testSubject.GetByIdAsync(1, cancellationToken);

            // Assert
            Assert.NotNull(stockKeepingUnit);
            Assert.Equal(10, stockKeepingUnit.AvailableQuantity);
            Assert.Equal(1, stockKeepingUnit.Id);
            Assert.False(stockKeepingUnit.Locked);
            Assert.Equal(1, stockKeepingUnit.MaterialId);
            Assert.Equal(50, stockKeepingUnit.Quantity);

            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should throw an entity not found exception.
        /// </summary>
        [Fact]
        public async Task ShouldThrowEntityNotFoundExceptionAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IStockKeepingUnitRepository> repository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync((StockKeepingUnit?)null);

            // Act
            IStockKeepingUnitService testSubject = new StockKeepingUnitService(repository.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                StockKeepingUnit stockKeepingUnit = new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 1, Quantity = 50 };
                await testSubject.UpdateAsync(stockKeepingUnit, cancellationToken);
            });

            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should unlock the stock keeping unit.
        /// </summary>
        [Fact]
        public async Task ShouldUpdateAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            StockKeepingUnit stockKeepingUnit = new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = true, MaterialId = 1, Quantity = 50 };

            Mock<IStockKeepingUnitRepository> repository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(stockKeepingUnit);
            repository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);
            repository.Setup(r => r.Update(stockKeepingUnit));

            // Act
            IStockKeepingUnitService testSubject = new StockKeepingUnitService(repository.Object);
            await testSubject.UpdateAsync(new StockKeepingUnit { AvailableQuantity = 10, Id = 1, Locked = false, MaterialId = 2, Quantity = 35 }, cancellationToken);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == -5 &&
                sku.Id == 1 &&
                sku.Locked == false &&
                sku.MaterialId == 2 &&
                sku.Quantity == 35)), Times.Once);
            repository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }
    }
}
