using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.AuditLogs;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.AuditLogs;

namespace StockManagement.Services.Test.AuditLogs
{
    public class AuditLogProcessingServiceTest
    {
        /// <summary>
        /// Should add the flag reprocessing required if locked changed.
        /// </summary>
        [Fact]
        public async Task ShouldAddStatusFlagReprocessingRequiredIfLockedChangedAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IAuditLogRepository> auditLogRepository = new Mock<IAuditLogRepository>(MockBehavior.Strict);
            auditLogRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);
            auditLogRepository.Setup(r => r.Update(It.IsAny<AuditLog>()));

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1, cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Status = OrderStatus.Insufficient | OrderStatus.Processed
                }
            });
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.GetNeitherCanceledNorDeliveredByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken)).ReturnsAsync(new List<Order>
            {
                new Order
                {
                    Id = 1,
                    Status = OrderStatus.Insufficient | OrderStatus.Processed
                }
            });
            orderRepository.Setup(r => r.Update(It.IsAny<Order>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new StockKeepingUnit
            {
                Locked = false,
                Id = 1,
                MaterialId = 1,
                Quantity = 10,
            });

            ILogger<AuditLogProcessingService> logger = CreateLogger();

            AuditLog auditLog = new AuditLog
            {
                ChangeType = EntityState.Modified,
                EntityId = @"{ ""Id"": 1 }",
                EntityName = nameof(StockKeepingUnit),
                Id = 1,
                NewValues = @"{ ""Locked"": false }",
                OldValues = @"{ ""Locked"": true }",
                Status = AuditLogStatus.Created,
            };

            // Act
            IAuditLogProcessingService service = new AuditLogProcessingService(
                auditLogRepository.Object,
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(auditLog, cancellationToken);

            // Assert
            auditLogRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            auditLogRepository.Verify(r => r.Update(It.Is<AuditLog>(a =>
                a.Id == 1 &&
                a.Status == AuditLogStatus.Processed)), Times.Once);
            auditLogRepository.VerifyNoOtherCalls();

            orderItemRepository.Verify(r => r.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.ReprocessingRequired))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.GetNeitherCanceledNorDeliveredByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken), Times.Once);
            orderRepository.Verify(r => r.Update(It.Is<Order>(order =>
                order.Id == 1 &&
                order.Status == (OrderStatus.Insufficient | OrderStatus.ReprocessingRequired))), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should add the flag reprocessing required if quantity changed.
        /// </summary>
        [Fact]
        public async Task ShouldAddStatusFlagReprocessingRequiredIfQuantityChangedAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IAuditLogRepository> auditLogRepository = new Mock<IAuditLogRepository>(MockBehavior.Strict);
            auditLogRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);
            auditLogRepository.Setup(r => r.Update(It.IsAny<AuditLog>()));

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1, cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Status = OrderStatus.Insufficient | OrderStatus.Processed
                }
            });
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.GetNeitherCanceledNorDeliveredByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken)).ReturnsAsync(new List<Order>
            {
                new Order
                {
                    Id = 1,
                    Status = OrderStatus.Insufficient | OrderStatus.Processed
                }
            });
            orderRepository.Setup(r => r.Update(It.IsAny<Order>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new StockKeepingUnit
            {
                Locked = false,
                Id = 1,
                MaterialId = 1,
                Quantity = 10,
            });

            ILogger<AuditLogProcessingService> logger = CreateLogger();

            AuditLog auditLog = new AuditLog
            {
                ChangeType = EntityState.Modified,
                EntityId = @"{ ""Id"": 1 }",
                EntityName = nameof(StockKeepingUnit),
                Id = 1,
                NewValues = @"{ ""AvailableQuantity"": 10, ""Quantity"": 10 }",
                OldValues = @"{ ""AvailableQuantity"": 5, ""Quantity"": 5 }",
                Status = AuditLogStatus.Created,
            };

            // Act
            IAuditLogProcessingService service = new AuditLogProcessingService(
                auditLogRepository.Object,
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(auditLog, cancellationToken);

            // Assert
            auditLogRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            auditLogRepository.Verify(r => r.Update(It.Is<AuditLog>(a =>
                a.Id == 1 &&
                a.Status == AuditLogStatus.Processed)), Times.Once);
            auditLogRepository.VerifyNoOtherCalls();

            orderItemRepository.Verify(r => r.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.ReprocessingRequired))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.GetNeitherCanceledNorDeliveredByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken), Times.Once);
            orderRepository.Verify(r => r.Update(It.Is<Order>(order =>
                order.Id == 1 &&
                order.Status == (OrderStatus.Insufficient | OrderStatus.ReprocessingRequired))), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should add the flag material check required.
        /// </summary>
        [Fact]
        public async Task ShouldAddOrderItemStatusFlagMaterialCheckRequiredAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IAuditLogRepository> auditLogRepository = new Mock<IAuditLogRepository>(MockBehavior.Strict);
            auditLogRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);
            auditLogRepository.Setup(r => r.Update(It.IsAny<AuditLog>()));

            Mock<IOrderItemRepository> orderItemRepository = new Mock<IOrderItemRepository>(MockBehavior.Strict);
            orderItemRepository.Setup(r => r.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1, cancellationToken)).ReturnsAsync(new List<OrderItem>
            {
                new OrderItem
                {
                    ItemNumber = 1,
                    OrderId = 1,
                    MaterialId = 1,
                    Status = OrderStatus.Insufficient | OrderStatus.Processed
                }
            });
            orderItemRepository.Setup(r => r.Update(It.IsAny<OrderItem>()));

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.GetNeitherCanceledNorDeliveredByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken)).ReturnsAsync(new List<Order>
            {
                new Order
                {
                    Id = 1,
                    Status = OrderStatus.Insufficient | OrderStatus.Processed
                }
            });
            orderRepository.Setup(r => r.Update(It.IsAny<Order>()));

            Mock<IStockKeepingUnitRepository> stockKeepingUnitRepository = new Mock<IStockKeepingUnitRepository>(MockBehavior.Strict);
            stockKeepingUnitRepository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new StockKeepingUnit
            {
                Locked = false,
                Id = 1,
                MaterialId = 1,
                Quantity = 10,
            });

            ILogger<AuditLogProcessingService> logger = CreateLogger();

            AuditLog auditLog = new AuditLog
            {
                ChangeType = EntityState.Modified,
                EntityId = @"{ ""Id"": 1 }",
                EntityName = nameof(StockKeepingUnit),
                Id = 1,
                NewValues = @"{ ""AvailableQuantity"": 5, ""Quantity"": 5 }",
                OldValues = @"{ ""AvailableQuantity"": 10, ""Quantity"": 10 }",
                Status = AuditLogStatus.Created,
            };

            // Act
            IAuditLogProcessingService service = new AuditLogProcessingService(
                auditLogRepository.Object,
                logger,
                orderItemRepository.Object,
                orderRepository.Object,
                stockKeepingUnitRepository.Object);
            await service.ProcessAsync(auditLog, cancellationToken);

            // Assert
            auditLogRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            auditLogRepository.Verify(r => r.Update(It.Is<AuditLog>(a =>
                a.Id == 1 &&
                a.Status == AuditLogStatus.Processed)), Times.Once);
            auditLogRepository.VerifyNoOtherCalls();

            orderItemRepository.Verify(r => r.GetNeitherCanceledNorDeliveredByMaterialIdAsync(1, cancellationToken), Times.Once);
            orderItemRepository.Verify(r => r.Update(It.Is<OrderItem>(item =>
                item.ItemNumber == 1 &&
                item.OrderId == 1 &&
                item.MaterialId == 1 &&
                item.Status == (OrderStatus.Insufficient | OrderStatus.MaterialCheckRequired | OrderStatus.ReprocessingRequired))), Times.Once);
            orderItemRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.GetNeitherCanceledNorDeliveredByIdsAsync(It.IsAny<IEnumerable<int>>(), cancellationToken), Times.Once);
            orderRepository.Verify(r => r.Update(It.Is<Order>(order =>
                order.Id == 1 &&
                order.Status == (OrderStatus.Insufficient | OrderStatus.MaterialCheckRequired | OrderStatus.ReprocessingRequired))), Times.Once);
            orderRepository.VerifyNoOtherCalls();

            stockKeepingUnitRepository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            stockKeepingUnitRepository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Create a logger.
        /// </summary>
        /// <returns></returns>
        private ILogger<AuditLogProcessingService> CreateLogger()
        {
            ILoggerFactory loggerFactory = new LoggerFactory();
            return loggerFactory.CreateLogger<AuditLogProcessingService>();
        }
    }
}
