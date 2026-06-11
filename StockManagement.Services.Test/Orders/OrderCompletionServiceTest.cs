using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.Orders;

namespace StockManagement.Services.Test.Orders
{
    public class OrderCompletionServiceTest
    {
        /// <summary>
        /// Should complete order and order items
        /// </summary>
        [Fact]
        public async Task ShouldCompleteAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            List<OrderItem> orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 20,
                    Status = OrderStatus.Allocated | OrderStatus.Processed,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.Allocated | OrderStatus.Processed,
                }
            };

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.Update(It.IsAny<Order>()));
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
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
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 2,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 4,
                    OrderId = 1,
                    OrderItemNumber = 2,
                    Quantity = 30,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 5,
                    OrderId = 1,
                    OrderItemNumber = 2,
                    Quantity = 0,
                    Status = StockKeepingUnitAllocationStatus.Delivered,
                    StockKeepingUnitId = 1,
                }
            });
            stockKeepingUnitAllocationRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnitAllocation>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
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

            Order order = new Order
            {
                Id = 1,
                Status = OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IOrderCompletionService service = new OrderCompletionService(
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.CompleteAsync(order, cancellationToken);

            // Assert
            orderRepository.Verify(r => r.Update(It.Is<Order>(order =>
                order.Id == 1 &&
                order.Status == (OrderStatus.Delivered | OrderStatus.Processed))), Times.Once);
            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Quantity == 20 &&
                item.Status == (OrderStatus.Delivered | OrderStatus.Processed))), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 2 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Quantity == 30 &&
                item.Status == (OrderStatus.Delivered | OrderStatus.Processed))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 1 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Delivered &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 2 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Delivered &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 4 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 2 &&
                a.Quantity == 30 &&
                a.Status == StockKeepingUnitAllocationStatus.Delivered &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetByIdsAsync(It.Is<IEnumerable<int>>(ids => ids.SequenceEqual(new[] { 1 })), cancellationToken), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 10 &&
                sku.Id == 1 &&
                sku.Locked == false &&
                sku.MaterialId == 1)), Times.Exactly(3));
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

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync((Order?)null);

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);

            // Act
            IOrderCompletionService service = new OrderCompletionService(
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                await service.CompleteAsync(1, cancellationToken);
            });
        }
    }
}
