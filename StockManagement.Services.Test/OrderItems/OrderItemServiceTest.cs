using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Services.OrderItems;
using StockManagement.Services.Orders;

namespace StockManagement.Services.Test.OrderItems
{
    public class OrderItemServiceTest
    {
        /// <summary>
        /// Should add order item and enforce reprocessing of the order.
        /// </summary>
        [Fact]
        public async Task ShouldAddAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            repository.Setup(r => r.AddAsync(It.IsAny<OrderItem>(), cancellationToken)).Returns(Task.CompletedTask);

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);
            orderService.Setup(s => s.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new Order
            {
                Id = 1,
                Status = OrderStatus.Allocated | OrderStatus.Processed
            });
            orderService.Setup(s => s.EnforceReprocessingAsync(1, cancellationToken)).Returns(Task.CompletedTask);

            // Act
            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);
            OrderItem orderItem = await service.AddAsync(new OrderItem
            {
                CreatedOn = DateTimeOffset.MinValue,
                ItemNumber = 20,
                MaterialId = 4,
                ModifiedOn = DateTimeOffset.MinValue,
                OrderId = 1,
                Quantity = 40,
                Status = OrderStatus.Allocated,
            },
            cancellationToken);

            // Assert
            Assert.NotNull(orderItem);
            Assert.NotEqual(DateTimeOffset.MinValue, orderItem.CreatedOn);
            Assert.Equal(20, orderItem.ItemNumber);
            Assert.Equal(4, orderItem.MaterialId);
            Assert.NotEqual(DateTimeOffset.MinValue, orderItem.ModifiedOn);
            Assert.Equal(40, orderItem.Quantity);
            Assert.Equal(OrderStatus.Created, orderItem.Status);

            repository.Verify(r => r.AddAsync(It.IsAny<OrderItem>(), cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();

            orderService.Verify(s => s.GetByIdAsync(1, cancellationToken), Times.Once);
            orderService.Verify(s => s.EnforceReprocessingAsync(1, cancellationToken), Times.Once);
            orderService.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IOrderItemRepository.CountByOrderIdAsync(int, CancellationToken)"/>.
        /// </summary>
        [Fact]
        public async Task ShouldCallCountByOrderIdAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            repository.Setup(r => r.CountByOrderIdAsync(It.IsAny<int>(), cancellationToken)).ReturnsAsync(2);

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);

            // Act
            OrderItemId id = new OrderItemId(1, 20);

            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);
            int count = await service.CountByOrderIdAsync(1, cancellationToken);

            // Assert
            Assert.Equal(2, count);

            repository.Verify(r => r.CountByOrderIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();

            orderService.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IOrderItemRepository.GetByIdAsync(OrderItemId, CancellationToken)"/>.
        /// </summary>
        [Fact]
        public async Task ShouldCallGetByIdAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(It.IsAny<OrderItemId>(), cancellationToken)).ReturnsAsync(new OrderItem
            {
                CreatedOn = DateTimeOffset.MinValue,
                ItemNumber = 20,
                MaterialId = 4,
                ModifiedOn = DateTimeOffset.MinValue,
                OrderId = 1,
                Quantity = 40,
                Status = OrderStatus.Allocated,
            });

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);

            // Act
            OrderItemId id = new OrderItemId(1, 20);

            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);
            OrderItem? orderItem = await service.GetByIdAsync(id, cancellationToken);

            // Assert
            Assert.NotNull(orderItem);
            Assert.Equal(DateTimeOffset.MinValue, orderItem.CreatedOn);
            Assert.Equal(20, orderItem.ItemNumber);
            Assert.Equal(4, orderItem.MaterialId);
            Assert.Equal(DateTimeOffset.MinValue, orderItem.ModifiedOn);
            Assert.Equal(40, orderItem.Quantity);
            Assert.Equal(OrderStatus.Allocated, orderItem.Status);

            repository.Verify(r => r.GetByIdAsync(id, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();

            orderService.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IOrderItemRepository.GetByIdsAsync(IEnumerable{OrderItemId}, CancellationToken)"/>.
        /// </summary>
        [Fact]
        public async Task ShouldCallGetByIdsAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<OrderItemId>>(), cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    CreatedOn = DateTimeOffset.MinValue,
                    ItemNumber = 10,
                    MaterialId = 2,
                    ModifiedOn = DateTimeOffset.MinValue,
                    OrderId = 1,
                    Quantity = 24,
                    Status = OrderStatus.Allocated,
                },
                new OrderItem
                {
                    CreatedOn = DateTimeOffset.MinValue,
                    ItemNumber = 20,
                    MaterialId = 4,
                    ModifiedOn = DateTimeOffset.MinValue,
                    OrderId = 1,
                    Quantity = 40,
                    Status = OrderStatus.Canceled,
                }
            });

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);

            // Act
            List<OrderItemId> ids = new List<OrderItemId>
            {
                new OrderItemId(1, 10),
                new OrderItemId(1, 20)
            };

            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);
            List<OrderItem> orderItems = await service.GetByIdsAsync(ids, cancellationToken);

            // Assert
            Assert.Collection(orderItems,
                orderItem =>
                {
                    Assert.NotNull(orderItem);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.CreatedOn);
                    Assert.Equal(10, orderItem.ItemNumber);
                    Assert.Equal(2, orderItem.MaterialId);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.ModifiedOn);
                    Assert.Equal(24, orderItem.Quantity);
                    Assert.Equal(OrderStatus.Allocated, orderItem.Status);
                },
                orderItem =>
                {
                    Assert.NotNull(orderItem);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.CreatedOn);
                    Assert.Equal(20, orderItem.ItemNumber);
                    Assert.Equal(4, orderItem.MaterialId);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.ModifiedOn);
                    Assert.Equal(40, orderItem.Quantity);
                    Assert.Equal(OrderStatus.Canceled, orderItem.Status);
                });

            repository.Verify(r => r.GetByIdsAsync(ids, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();

            orderService.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IOrderItemRepository.GetByOrderIdAsync(int, int, int, CancellationToken)"/>.
        /// </summary>
        [Fact]
        public async Task ShouldCallGetByOrderIdAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByOrderIdAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    CreatedOn = DateTimeOffset.MinValue,
                    ItemNumber = 10,
                    MaterialId = 2,
                    ModifiedOn = DateTimeOffset.MinValue,
                    OrderId = 1,
                    Quantity = 24,
                    Status = OrderStatus.Allocated,
                },
                new OrderItem
                {
                    CreatedOn = DateTimeOffset.MinValue,
                    ItemNumber = 20,
                    MaterialId = 4,
                    ModifiedOn = DateTimeOffset.MinValue,
                    OrderId = 1,
                    Quantity = 40,
                    Status = OrderStatus.Canceled,
                }
            });

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);


            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);
            List<OrderItem> orderItems = await service.GetByOrderIdAsync(1, 1, 25, cancellationToken);

            // Assert
            Assert.Collection(orderItems,
                orderItem =>
                {
                    Assert.NotNull(orderItem);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.CreatedOn);
                    Assert.Equal(10, orderItem.ItemNumber);
                    Assert.Equal(2, orderItem.MaterialId);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.ModifiedOn);
                    Assert.Equal(24, orderItem.Quantity);
                    Assert.Equal(OrderStatus.Allocated, orderItem.Status);
                },
                orderItem =>
                {
                    Assert.NotNull(orderItem);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.CreatedOn);
                    Assert.Equal(20, orderItem.ItemNumber);
                    Assert.Equal(4, orderItem.MaterialId);
                    Assert.Equal(DateTimeOffset.MinValue, orderItem.ModifiedOn);
                    Assert.Equal(40, orderItem.Quantity);
                    Assert.Equal(OrderStatus.Canceled, orderItem.Status);
                });

            repository.Verify(r => r.GetByOrderIdAsync(1, 1, 25, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();

            orderService.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should throw entity not found exception if the system could not find the order.
        /// </summary>
        [Fact]
        public async Task ShouldThrowEntityNotFoundExceptionOnAddAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);
            orderService.Setup(s => s.GetByIdAsync(1, cancellationToken)).ReturnsAsync((Order?)null);

            // Act
            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                OrderItem item = new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                };
                await service.AddAsync(item, cancellationToken);
            });
        }

        /// <summary>
        /// Should throw invalid data exception if the order is canceled.
        /// </summary>
        [Fact]
        public async Task ShouldThrowInvalidDataExceptionIfOrderIsCanceledOnAddAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IOrderItemRepository> repository = new Mock<IOrderItemRepository>(MockBehavior.Strict);

            Mock<IOrderService> orderService = new Mock<IOrderService>(MockBehavior.Strict);
            orderService.Setup(s => s.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new Order
            {
                Id = 1,
                Status = OrderStatus.Allocated | OrderStatus.Canceled
            });

            // Act
            IOrderItemService service = new OrderItemService(repository.Object, orderService.Object);

            // Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                OrderItem item = new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                };
                await service.AddAsync(item, cancellationToken);
            });
        }
    }
}
