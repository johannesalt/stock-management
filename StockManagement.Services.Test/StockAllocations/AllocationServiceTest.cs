using Microsoft.Extensions.Logging;
using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services.Test.StockAllocations
{
    public class AllocationServiceTest
    {
        /// <summary>
        /// Should allocate material.
        /// </summary>
        [Fact]
        public async Task ShouldAllocateAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 20
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 2,
                    Quantity = 30
                }
            });
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.AddAsync(It.IsAny<StockKeepingUnitAllocation>(), cancellationToken)).Returns(Task.CompletedTask);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>());

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = 10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                },
                new StockKeepingUnit
                {
                    AvailableQuantity = 30,
                    Id = 2,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 30,
                },
                new StockKeepingUnit
                {
                    AvailableQuantity = 100,
                    Id = 3,
                    Locked = false,
                    MaterialId = 2,
                    Quantity = 100,
                },
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<AllocationService> logger = CreateLogger();

            Order order = new Order
            {
                CompleteDeliveryRequired = false,
                Id = 1,
                Status = OrderStatus.Created
            };

            // Act
            AllocationService service = new AllocationService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.True(order.Status.HasFlag(OrderStatus.Allocated));
            Assert.True(order.Status.HasFlag(OrderStatus.Processed));

            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Quantity == 20 &&
                item.Status == (OrderStatus.Allocated | OrderStatus.Processed))), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 2 &&
                item.OrderId == 1 &&
                item.MaterialId == 2 &&
                item.Quantity == 30 &&
                item.Status == (OrderStatus.Allocated | OrderStatus.Processed))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.AddAsync(It.Is<StockKeepingUnitAllocation>(a =>
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Allocated &&
                a.StockKeepingUnitId == 1), cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.AddAsync(It.Is<StockKeepingUnitAllocation>(a =>
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Allocated &&
                a.StockKeepingUnitId == 2), cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.AddAsync(It.Is<StockKeepingUnitAllocation>(a =>
                a.OrderId == 1 &&
                a.OrderItemNumber == 2 &&
                a.Quantity == 30 &&
                a.Status == StockKeepingUnitAllocationStatus.Allocated &&
                a.StockKeepingUnitId == 3), cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 0 &&
                sku.Id == 1 &&
                sku.Locked == false &&
                sku.MaterialId == 1 &&
                sku.Quantity == 20)), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 20 &&
                sku.Id == 2 &&
                sku.Locked == false &&
                sku.MaterialId == 1 &&
                sku.Quantity == 30)), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 70 &&
                sku.Id == 3 &&
                sku.Locked == false &&
                sku.MaterialId == 2 &&
                sku.Quantity == 100)), Times.Once);
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should not allocated if complete delivery is required.
        /// </summary>
        [Fact]
        public async Task ShouldNotAllocateIfCompleteDeliveryIsRequired()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 20,
                    Status = OrderStatus.Created
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 2,
                    Quantity = 30,
                    Status = OrderStatus.Created
                },
                new OrderItem
                {
                    ItemNumber = 3,
                    OrderId = 1,
                    MaterialId = 2,
                    Quantity = 30,
                    Status = OrderStatus.Canceled
                }
            });
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>());

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = 10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                },
                new StockKeepingUnit
                {
                    AvailableQuantity = 30,
                    Id = 2,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 30,
                },
                new StockKeepingUnit
                {
                    AvailableQuantity = 10,
                    Id = 3,
                    Locked = false,
                    MaterialId = 2,
                    Quantity = 10,
                },
            });

            ILogger<AllocationService> logger = CreateLogger();

            Order order = new Order
            {
                CompleteDeliveryRequired = true,
                Id = 1,
                Status = OrderStatus.Created
            };

            // Act
            AllocationService service = new AllocationService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.True(order.Status.HasFlag(OrderStatus.Insufficient));
            Assert.True(order.Status.HasFlag(OrderStatus.Processed));

            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Quantity == 20 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.Processed))), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 2 &&
                item.OrderId == 1 &&
                item.MaterialId == 2 &&
                item.Quantity == 30 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.Processed))), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 3 &&
                item.OrderId == 1 &&
                item.MaterialId == 2 &&
                item.Quantity == 30 &&
                item.Status == (OrderStatus.Canceled | OrderStatus.Processed))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should not allocated if stock keeping unit is locked.
        /// </summary>
        [Fact]
        public async Task ShouldNotAllocateIfStockKeepingUnitIsLocked()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 20
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 2,
                    Quantity = 30
                }
            });
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.AddAsync(It.IsAny<StockKeepingUnitAllocation>(), cancellationToken)).Returns(Task.CompletedTask);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>());

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = 10,
                    Id = 1,
                    Locked = true,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<AllocationService> logger = CreateLogger();

            Order order = new Order
            {
                Id = 1,
                Status = OrderStatus.Created
            };

            // Act
            AllocationService service = new AllocationService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.True(order.Status.HasFlag(OrderStatus.Insufficient));
            Assert.True(order.Status.HasFlag(OrderStatus.Processed));

            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Quantity == 20 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.Processed))), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 2 &&
                item.OrderId == 1 &&
                item.MaterialId == 2 &&
                item.Quantity == 30 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.Processed))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Create a logger.
        /// </summary>
        /// <returns></returns>
        private ILogger<AllocationService> CreateLogger()
        {
            ILoggerFactory loggerFactory = new LoggerFactory();
            return loggerFactory.CreateLogger<AllocationService>();
        }
    }
}
