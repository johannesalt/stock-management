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
    public class MaterialAvailabilityCheckServiceTest
    {
        /// <summary>
        /// Should adjust the quantity of the allocation.
        /// </summary>
        [Fact]
        public async Task ShoudAdjustQuantityAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 2 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Allocated &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 0 &&
                sku.Id == 1 &&
                sku.Locked == false &&
                sku.MaterialId == 1 &&
                sku.Quantity == 20)));
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should delete the allocation.
        /// </summary>
        [Fact]
        public async Task ShouldDeleteAllocationAsync()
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
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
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
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            orderItemRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitAllocationRepository.Verify(r => r.Update(It.Is<StockKeepingUnitAllocation>(a =>
                a.Id == 2 &&
                a.OrderId == 1 &&
                a.OrderItemNumber == 1 &&
                a.Quantity == 10 &&
                a.Status == StockKeepingUnitAllocationStatus.Deleted &&
                a.StockKeepingUnitId == 1)), Times.Once);
            stockKeepingUnitAllocationRepository.Verify(r => r.GetByOrderIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitAllocationRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            stockKeepingUnitRepository.Verify(r => r.Update(It.Is<StockKeepingUnit>(sku =>
                sku.AvailableQuantity == 0 &&
                sku.Id == 1 &&
                sku.Locked == false &&
                sku.MaterialId == 1 &&
                sku.Quantity == 20)));
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should add the order item status flag <see cref="OrderStatus.Insufficient" />.
        /// </summary>
        [Fact]
        public async Task ShouldAddOrderItemStatusFlagInsufficientAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.True(orderItems[0].Status.HasFlag(OrderStatus.Insufficient));
        }

        /// <summary>
        /// Should remove the order item status flag <see cref="OrderStatus.Allocated" />.
        /// </summary>
        [Fact]
        public async Task ShouldRemoveOrderItemStatusFlagAllocatedAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
                    StockKeepingUnitId = 1
                }
            });
            stockKeepingUnitAllocationRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnitAllocation>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.False(orderItems[0].Status.HasFlag(OrderStatus.Allocated));
        }

        /// <summary>
        /// Should remove the order item status flag <see cref="OrderStatus.MaterialCheckRequired" />.
        /// </summary>
        [Fact]
        public async Task ShouldRemoveOrderItemStatusFlagMaterialCheckRequiredAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.False(orderItems[0].Status.HasFlag(OrderStatus.MaterialCheckRequired));
            Assert.False(orderItems[1].Status.HasFlag(OrderStatus.MaterialCheckRequired));
        }

        /// <summary>
        /// Should add the order status flag <see cref="OrderStatus.Insufficient" />.
        /// </summary>
        [Fact]
        public async Task ShouldAddOrderStatusFlagInsufficientAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.True(order.Status.HasFlag(OrderStatus.Insufficient));
        }

        /// <summary>
        /// Should remove the order status flag <see cref="OrderStatus.Allocated" />.
        /// </summary>
        [Fact]
        public async Task ShouldRemoveOrderStatusFlagAllocatedAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
                    StockKeepingUnitId = 0,
                }
            });
            stockKeepingUnitAllocationRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnitAllocation>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.False(order.Status.HasFlag(OrderStatus.Allocated));
        }

        /// <summary>
        /// Should remove the order status flag <see cref="OrderStatus.MaterialCheckRequired" />.
        /// </summary>
        [Fact]
        public async Task ShouldRemoveOrderStatusFlagMaterialCheckRequiredAsync()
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
                    Quantity = 40,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired,
                },
                new OrderItem
                {
                    ItemNumber = 2,
                    OrderId = 1,
                    MaterialId = 1,
                    Quantity = 30,
                    Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
                }
            };

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(orderItems);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IStockKeepingUnitAllocationRepository> stockKeepingUnitAllocationRepository = new Mock<IStockKeepingUnitAllocationRepository>(MockBehavior.Strict);
            stockKeepingUnitAllocationRepository.Setup(r => r.GetByOrderIdAsync(1, cancellationToken)).ReturnsAsync(new List<StockKeepingUnitAllocation>
            {
                new StockKeepingUnitAllocation
                {
                    Id = 1,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 10,
                    Status = StockKeepingUnitAllocationStatus.Deleted,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 2,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = 1,
                },
                new StockKeepingUnitAllocation
                {
                    Id = 3,
                    OrderId = 1,
                    OrderItemNumber = 1,
                    Quantity = 20,
                    Status = StockKeepingUnitAllocationStatus.Allocated,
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
            stockKeepingUnitRepository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<StockKeepingUnit>
            {
                new StockKeepingUnit
                {
                    AvailableQuantity = -10,
                    Id = 1,
                    Locked = false,
                    MaterialId = 1,
                    Quantity = 20,
                }
            });
            stockKeepingUnitRepository.Setup(r => r.Update(It.IsAny<StockKeepingUnit>()));

            ILogger<MaterialAvailabilityCheckService> logger = CreateLogger();

            Order order = new Order()
            {
                Id = 1,
                Status = OrderStatus.MaterialCheckRequired | OrderStatus.Allocated | OrderStatus.ReprocessingRequired
            };

            // Act
            IMaterialAvailabilityCheckService service = new MaterialAvailabilityCheckService(
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitAllocationRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(order, cancellationToken);

            // Assert
            Assert.False(order.Status.HasFlag(OrderStatus.MaterialCheckRequired));
        }

        /// <summary>
        /// Create a logger.
        /// </summary>
        /// <returns></returns>
        private ILogger<MaterialAvailabilityCheckService> CreateLogger()
        {
            ILoggerFactory loggerFactory = new LoggerFactory();
            return loggerFactory.CreateLogger<MaterialAvailabilityCheckService>();
        }
    }
}
