using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.OrderItems;
using StockManagement.Services.Orders;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services.Test.Orders
{
    public class OrderCancellationServiceTest
    {
        /// <summary>
        /// Shouldn't delete the allocation.
        /// </summary>
        [Fact]
        public async Task ShouldCancelAllItemsAsync()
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

            Mock<IOrderItemCancellationService> orderItemCancellationSerivce = new Mock<IOrderItemCancellationService>(MockBehavior.Strict);
            orderItemCancellationSerivce.Setup(s => s.Cancel(It.IsAny<Allocations>(), It.IsAny<OrderItem>(), It.IsAny<StockManagement.StockKeepingUnits>()));

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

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
                }
            });

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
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

            Order order = new Order
            {
                Id = 1,
                Status = OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IOrderCancellationService service = new OrderCancellationService(
                orderItemCancellationSerivce.Object,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.CancelAsync(order, cancellationToken);

            // Assert
            orderRepository.Verify(r => r.Update(It.Is<Order>(order =>
                order.Id == 1 &&
                order.Status == (OrderStatus.Canceled | OrderStatus.Processed))), Times.Once);
            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            orderItemCancellationSerivce.Verify(s => s.Cancel(It.IsAny<Allocations>(), orderItems[0], It.IsAny<StockManagement.StockKeepingUnits>()), Times.Once);
            orderItemCancellationSerivce.Verify(s => s.Cancel(It.IsAny<Allocations>(), orderItems[1], It.IsAny<StockManagement.StockKeepingUnits>()), Times.Once);
            orderItemCancellationSerivce.VerifyNoOtherCalls();

            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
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

            Mock<IOrderItemCancellationService> orderItemCancellationSerivce = new Mock<IOrderItemCancellationService>(MockBehavior.Strict);
            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);

            // Act
            IOrderCancellationService service = new OrderCancellationService(
                orderItemCancellationSerivce.Object,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                await service.CancelAsync(1, cancellationToken);
            });
        }
    }
}
