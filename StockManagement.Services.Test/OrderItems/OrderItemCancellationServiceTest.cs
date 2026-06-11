using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.OrderItems;
using StockManagement.Services.Orders;

namespace StockManagement.Services.Test.OrderItems
{
    public class OrderItemCancellationServiceTest
    {
        /// <summary>
        /// Should delete the allocation.
        /// </summary>
        [Fact]
        public async Task ShouldDeleteAllocation()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);
            orderService.Setup(s => s.EnforceReprocessingAsync(1, cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderItemIdAsync(new OrderItemId(1, 1), cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                }
            });
            stockKeepingUnitAllocationRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnitAllocation>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetByIdsAsync(It.Is<IEnumerable<int>>(ids => ids.SequenceEqual(new[] { 1 })), cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = 10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 60,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            OrderItem orderItem = new OrderItem
            {
                ItemNumber = 1,
                OrderId = 1,
                MaterialId = 1,
                Quantity = 20,
                Status = OrderStatus.Allocated | OrderStatus.Processed,
            };

            // Act
            IOrderItemCancellationService service = new OrderItemCancellationService(
                orderItemRepository.Object,
                orderService.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.CancelAsync(orderItem, cancellationToken);

            // Assert
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Quantity == 20 &&
                item.Status == (OrderStatus.Canceled | OrderStatus.Processed))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderService.Verify(s => s.EnforceReprocessingAsync(1, cancellationToken), Times.Once);
            orderService.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 1 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Deleted &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 2 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Deleted &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderItemIdAsync(orderItem, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetByIdsAsync(It.Is<IEnumerable<int>>(ids => ids.SequenceEqual(new[] { 1 })), cancellationToken), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.Id == 1 &&
                sku.Locked == false &&
                sku.MaterialId == 1 &&
                sku.Quantity == 60)), Times.Exactly(2));
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Shouldn't delete the allocation.
        /// </summary>
        [Fact]
        public async Task ShouldNotDeleteAllocation()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);
            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);

            OrderItem orderItem = new OrderItem
            {
                ItemNumber = 1,
                OrderId = 1,
                MaterialId = 1,
                Quantity = 20,
                Status = OrderStatus.Canceled | OrderStatus.Processed,
            };

            // Act
            IOrderItemCancellationService service = new OrderItemCancellationService(
                orderItemRepository.Object,
                orderService.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.CancelAsync(orderItem, cancellationToken);

            // Assert
            orderItemRepository.VerifyNoOtherCalls();
            orderService.VerifyNoOtherCalls();
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should throw entity not found exception.
        /// </summary>
        [Fact]
        public async Task ShouldThrowEntityNotFoundExceptionAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByIdAsync(It.IsAny<OrderItemId>(), cancellationToken)).ReturnsAsync((OrderItem?)null);

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);
            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);

            // Act
            IOrderItemCancellationService service = new OrderItemCancellationService(
                orderItemRepository.Object,
                orderService.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                OrderItemId id = new OrderItemId(1, 10);
                await service.CancelAsync(id, cancellationToken);
            });
        }
    }
}
