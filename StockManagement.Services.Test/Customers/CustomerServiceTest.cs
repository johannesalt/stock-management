using Moq;
using StockManagement.Data.Models;
using StockManagement.Repositories;
using StockManagement.Repositories.Customers;
using StockManagement.Services.Customers;

namespace StockManagement.Services.Test.Customers
{
    public class CustomerServiceTest
    {
        /// <summary>
        /// Should call <see cref="IRepository{Customer}.AddAsync(Customer, CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallAddAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.AddAsync(It.Is<Customer>(c => c.Id == 0 && c.Name == "Timken"), cancellationToken)).Returns(Task.CompletedTask);
            repository.Setup(r => r.GetByNameAsync(It.IsAny<string>(), cancellationToken)).ReturnsAsync((Customer?)null);
            repository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);
            await testSubject.AddAsync(new Customer { Name = "Timken" }, cancellationToken);

            // Assert
            repository.Verify(r => r.AddAsync(It.Is<Customer>(c => c.Id == 0 && c.Name == "Timken"), cancellationToken), Times.Once);
            repository.Verify(r => r.GetByNameAsync("Timken", cancellationToken), Times.Once);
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

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByNameAsync(It.IsAny<string>(), cancellationToken)).ReturnsAsync(new Customer { Id = 2, Name = "Timken" });

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);

            // Assert
            await Assert.ThrowsAsync<InvalidDataException>(async () =>
            {
                await testSubject.AddAsync(new Customer { Name = "Timken" }, cancellationToken);
            });
        }

        /// <summary>
        /// Should call <see cref="ICustomerRepository.CountAsync(CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallCountAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.CountAsync(cancellationToken)).ReturnsAsync(0);

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);
            int count = await testSubject.CountAsync(cancellationToken);

            // Assert
            Assert.Equal(0, count);

            repository.Verify(r => r.CountAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="ICustomerRepository.GetAllAsync(CancellationToken)" />.
        /// </summary>
        [Fact]
        public async Task ShouldCallGetAllAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetAllAsync(cancellationToken)).ReturnsAsync(new List<Customer>());

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);
            List<Customer> customers = await testSubject.GetAllAsync(cancellationToken);

            // Assert
            Assert.Empty(customers);

            repository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should call <see cref="IRepository{Customer}.GetByIdAsync(int, CancellationToken)" />
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task ShouldCallGetByIdAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(new Customer { Id = 1, Name = "Test" });

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);
            Customer? customer = await testSubject.GetByIdAsync(1, cancellationToken);

            // Assert
            Assert.NotNull(customer);
            Assert.Equal(1, customer.Id);
            Assert.Equal("Test", customer.Name);

            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Should update the customer.
        /// </summary>
        [Fact]
        public async Task ShouldUpdateAsync()
        {
            // Arrange
            CancellationToken cancellationToken = default;

            Customer customer = new Customer { Id = 1, Name = "Test" };

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync(customer);
            repository.Setup(r => r.SaveAsync(cancellationToken)).Returns(Task.CompletedTask);
            repository.Setup(r => r.Update(customer));

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);
            await testSubject.UpdateAsync(new Customer { Id = 1, Name = "Timken" }, cancellationToken);

            // Assert
            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.Verify(r => r.SaveAsync(cancellationToken), Times.Once);
            repository.Verify(r => r.Update(customer), Times.Once);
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

            Mock<ICustomerRepository> repository = new Mock<ICustomerRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetByIdAsync(1, cancellationToken)).ReturnsAsync((Customer?)null);

            // Act
            ICustomerService testSubject = new CustomerService(repository.Object);

            // Assert
            await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            {
                Customer customer = new Customer { Id = 1, Name = "Timken" };
                await testSubject.UpdateAsync(customer, cancellationToken);
            });

            repository.Verify(r => r.GetByIdAsync(1, cancellationToken), Times.Once);
            repository.VerifyNoOtherCalls();
        }
    }
}
