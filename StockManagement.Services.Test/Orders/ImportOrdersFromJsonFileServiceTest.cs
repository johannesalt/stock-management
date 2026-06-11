using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Moq;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.Customers;
using StockManagement.Repositories.Materials;
using StockManagement.Repositories.Orders;
using StockManagement.Services.Orders;
using System.Text;

namespace StockManagement.Services.Test.Orders
{
    public class ImportOrdersFromJsonFileServiceTest
    {
        /// <summary>
        /// Should skip import if file not exists.
        /// </summary>
        [Fact]
        public async Task ShouldSkipImportIfFileNotExistsAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IFileInfo> file = new Mock<IFileInfo>(MockBehavior.Strict);
            file.SetupGet(f => f.Exists).Returns(false);

            Mock<ICustomerRepository> customerRepository = new Mock<ICustomerRepository>(MockBehavior.Strict);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);

            Mock<IMaterialRepository> materialRepository = new Mock<IMaterialRepository>(MockBehavior.Strict);

            // Act
            IImportOrdersFromJsonFileService service = new ImportOrdersFromJsonFileService(
                customerRepository.Object,
                CreateLogger(),
                orderRepository.Object,
                materialRepository.Object);
            bool success = await service.ImportAsync(file.Object, cancellationToken);

            // Asserts
            Assert.False(success);
        }

        /// <summary>
        /// Should skip import if file could not be parsed.
        /// </summary>
        [Fact]
        public async Task ShouldSkipImportIfFileCouldNotBeParsedAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IFileInfo> file = new Mock<IFileInfo>(MockBehavior.Strict);
            file.Setup(f => f.CreateReadStream()).Returns(() =>
            {
                MemoryStream ms = new MemoryStream();

                StreamWriter writer = new StreamWriter(ms);
                writer.Write(@"[
                    {
                        ""customerName"": Test,
                        ""completeDeliveryRequired"": false,
                        ""items"": [],
                        ""priority"": ""High""
                    }
                ]");

                return ms;
            });
            file.SetupGet(f => f.Exists).Returns(true);

            Mock<ICustomerRepository> customerRepository = new Mock<ICustomerRepository>(MockBehavior.Strict);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);

            Mock<IMaterialRepository> materialRepository = new Mock<IMaterialRepository>(MockBehavior.Strict);

            // Act
            IImportOrdersFromJsonFileService service = new ImportOrdersFromJsonFileService(
                customerRepository.Object,
                CreateLogger(),
                orderRepository.Object,
                materialRepository.Object);
            bool success = await service.ImportAsync(file.Object, cancellationToken);

            // Asserts
            Assert.False(success);
        }

        /// <summary>
        /// Should skip import if the data is invalid.
        /// </summary>
        [Fact]
        public async Task ShouldSkipImportIfDataIsInvalidAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IFileInfo> file = new Mock<IFileInfo>(MockBehavior.Strict);
            file.Setup(f => f.CreateReadStream()).Returns(() =>
            {
                string json = @"[
                    {
                        ""customerName"": ""Timken"",
                        ""completeDeliveryRequired"": false,
                        ""items"": [
                            {
                                ""itemNumber"": 10,
                                ""materialName"": ""Handmade Cotton Gloves"",
                                ""quantity"": 10
                            },
                            {
                                ""itemNumber"": 20,
                                ""materialName"": ""Rustic Plastic Bacon"",
                                ""quantity"": 159
                            }
                        ],
                        ""priority"": ""High""
                    },
                    {
                        ""customerName"": ""Tribune Media"",
                        ""completeDeliveryRequired"": false,
                        ""items"": [
                            {
                                ""materialName"": ""Tasty Fresh Towels"",
                                ""quantity"": 10
                            },
                            {
                                ""itemNumber"": 20,
                                ""materialName"": ""Intelligent Steel Sausages"",
                                ""quantity"": 59
                            }
                        ],
                        ""priority"": ""Normal""
                    }
                ]";

                byte[] utf8Bytes = Encoding.UTF8.GetBytes(json);
                return new MemoryStream(utf8Bytes);
            });
            file.SetupGet(f => f.Exists).Returns(true);

            Mock<ICustomerRepository> customerRepository = new Mock<ICustomerRepository>(MockBehavior.Strict);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);

            Mock<IMaterialRepository> materialRepository = new Mock<IMaterialRepository>(MockBehavior.Strict);

            // Act
            IImportOrdersFromJsonFileService service = new ImportOrdersFromJsonFileService(
                customerRepository.Object,
                CreateLogger(),
                orderRepository.Object,
                materialRepository.Object);
            bool success = await service.ImportAsync(file.Object, cancellationToken);

            // Asserts
            Assert.False(success);
        }

        /// <summary>
        /// Should import the orders.
        /// </summary>
        [Fact]
        public async Task ShouldImportOrdersAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<IFileInfo> file = new Mock<IFileInfo>(MockBehavior.Strict);
            file.Setup(f => f.CreateReadStream()).Returns(() =>
            {
                string json = @"[
                    {
                        ""customerName"": ""Timken"",
                        ""completeDeliveryRequired"": false,
                        ""items"": [
                            {
                                ""itemNumber"": 10,
                                ""materialName"": ""Handmade Cotton Gloves"",
                                ""quantity"": 10
                            },
                            {
                                ""itemNumber"": 20,
                                ""materialName"": ""Rustic Plastic Bacon"",
                                ""quantity"": 159
                            }
                        ],
                        ""priority"": ""High""
                    },
                    {
                        ""customerName"": ""Tribune Media"",
                        ""completeDeliveryRequired"": true,
                        ""items"": [
                            {
                                ""itemNumber"": 10,
                                ""materialName"": ""Handmade Cotton Gloves"",
                                ""quantity"": 10
                            },
                            {
                                ""itemNumber"": 20,
                                ""materialName"": ""Intelligent Steel Sausages"",
                                ""quantity"": 59
                            }
                        ],
                        ""priority"": ""Normal""
                    }
                ]";

                byte[] utf8Bytes = Encoding.UTF8.GetBytes(json);
                return new MemoryStream(utf8Bytes);
            });
            file.SetupGet(f => f.Exists).Returns(true);
            file.SetupGet(f => f.PhysicalPath).Returns((string?)null);

            Mock<ICustomerRepository> customerRepository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            customerRepository.Setup(r => r.AddAsync(It.IsAny<Customer>(), cancellationToken)).Returns(Task.CompletedTask);
            customerRepository.Setup(r => r.GetByNameAsync("Timken", cancellationToken)).ReturnsAsync(new Customer { Id = 1, Name = "Timken" });
            customerRepository.Setup(r => r.GetByNameAsync("Tribune Media", cancellationToken)).ReturnsAsync((Customer?)null);

            Mock<IOrderRepository> orderRepository = new Mock<IOrderRepository>(MockBehavior.Strict);
            orderRepository.Setup(r => r.AddAsync(It.IsAny<Order>(), cancellationToken)).Returns(Task.CompletedTask);
            orderRepository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            Mock<IMaterialRepository> materialRepository = new Mock<IMaterialRepository>(MockBehavior.Strict);
            materialRepository.Setup(r => r.AddAsync(It.IsAny<Material>(), cancellationToken)).Returns(Task.CompletedTask);
            materialRepository.Setup(r => r.GetByNameAsync("Handmade Cotton Gloves", cancellationToken)).ReturnsAsync((Material?)null);
            materialRepository.Setup(r => r.GetByNameAsync("Rustic Plastic Bacon", cancellationToken)).ReturnsAsync(new Material { Id = 1, Name = "Rustic Plastic Bacon" });
            materialRepository.Setup(r => r.GetByNameAsync("Intelligent Steel Sausages", cancellationToken)).ReturnsAsync((Material?)null);

            // Act
            IImportOrdersFromJsonFileService service = new ImportOrdersFromJsonFileService(
                customerRepository.Object,
                CreateLogger(),
                orderRepository.Object,
                materialRepository.Object);
            bool success = await service.ImportAsync(file.Object, cancellationToken);

            // Asserts
            Assert.True(success);

            customerRepository.Verify(r => r.AddAsync(It.Is<Customer>(c => c.Id == 0 && c.Name == "Tribune Media"), cancellationToken), Times.Once);
            customerRepository.Verify(r => r.GetByNameAsync("Timken", cancellationToken), Times.Once);
            customerRepository.Verify(r => r.GetByNameAsync("Tribune Media", cancellationToken), Times.Once);
            customerRepository.VerifyNoOtherCalls();

            materialRepository.Verify(r => r.AddAsync(It.Is<Material>(m => m.Id == 0 && m.Name == "Handmade Cotton Gloves"), cancellationToken), Times.Once);
            materialRepository.Verify(r => r.AddAsync(It.Is<Material>(m => m.Id == 0 && m.Name == "Intelligent Steel Sausages"), cancellationToken), Times.Once);
            materialRepository.Verify(r => r.GetByNameAsync("Handmade Cotton Gloves", cancellationToken), Times.Once);
            materialRepository.Verify(r => r.GetByNameAsync("Rustic Plastic Bacon", cancellationToken), Times.Once);
            materialRepository.Verify(r => r.GetByNameAsync("Intelligent Steel Sausages", cancellationToken), Times.Once);
            materialRepository.VerifyNoOtherCalls();

            orderRepository.Verify(r => r.AddAsync(It.Is<Order>(order =>
                    order.CreatedOn != default &&
                    order.CompleteDeliveryRequired == false &&
                    order.Customer != null &&
                    order.Customer.Name == "Timken" &&

                    order.Items.Count == 2 &&
                    order.Items[0].CreatedOn != default &&
                    order.Items[0].ItemNumber == 10 &&
                    order.Items[0].Material != null &&
                    order.Items[0].Quantity == 10 &&
                    order.Items[0].Status == OrderStatus.Created &&

                    order.Items[1].CreatedOn != default &&
                    order.Items[1].ItemNumber == 20 &&
                    order.Items[1].Material != null &&
                    order.Items[1].Quantity == 159 &&
                    order.Items[1].Status == OrderStatus.Created &&

                    order.ModifiedOn != default &&
                    order.Priority == Priority.High &&
                    order.Status == OrderStatus.Created),
                cancellationToken), Times.Once);

            orderRepository.Verify(r => r.AddAsync(It.Is<Order>(order =>
                    order.CreatedOn != default &&
                    order.CompleteDeliveryRequired == true &&
                    order.Customer != null &&
                    order.Customer.Name == "Tribune Media" &&

                    order.Items.Count == 2 &&
                    order.Items[0].CreatedOn != default &&
                    order.Items[0].ItemNumber == 10 &&
                    order.Items[0].Material != null &&
                    order.Items[0].Quantity == 10 &&
                    order.Items[0].Status == OrderStatus.Created &&

                    order.Items[1].CreatedOn != default &&
                    order.Items[1].ItemNumber == 20 &&
                    order.Items[1].Material != null &&
                    order.Items[1].Quantity == 59 &&
                    order.Items[1].Status == OrderStatus.Created &&

                    order.ModifiedOn != default &&
                    order.Priority == Priority.Normal &&
                    order.Status == OrderStatus.Created),
                cancellationToken), Times.Once);
            orderRepository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
        }

        /// <summary>
        /// Create a logger.
        /// </summary>
        /// <returns></returns>
        private ILogger<ImportOrdersFromJsonFileService> CreateLogger()
        {
            ILoggerFactory loggerFactory = new LoggerFactory();
            return loggerFactory.CreateLogger<ImportOrdersFromJsonFileService>();
        }
    }
}
