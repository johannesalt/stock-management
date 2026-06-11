using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.AuditLogs;
using System.Runtime.CompilerServices;

namespace StockManagement.Repositories.Test.AuditLogs
{
    public class AuditLogRepositoryTest
    {
        /// <summary>
        /// Should add.
        /// </summary>
        [Fact]
        public async Task ShouldAddAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();

                // Act
                IAuditLogRepository testSubject = new AuditLogRepository(context);
                await testSubject.AddAsync(new AuditLog
                {
                    ChangeType = EntityState.Modified,
                    EntityName = "a",
                    Id = 1,
                    Status = AuditLogStatus.Created,
                    Timestamp = DateTimeOffset.UtcNow,
                });
                await testSubject.SaveAsync();

                // Assert
                bool exists = await context.AuditLogs.AnyAsync(auditLog => auditLog.Id == 1);
                Assert.True(exists);
            }
        }

        /// <summary>
        /// Should return by Id.
        /// </summary>
        [Fact]
        public async Task ShouldReturnByIdAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.AuditLogs.AddRangeAsync(
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "a",
                        Id = 1,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "a",
                        Id = 2,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "b",
                        Id = 3,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    });
                await context.SaveChangesAsync();

                // Act
                IAuditLogRepository testSubject = new AuditLogRepository(context);
                AuditLog? auditLog = await testSubject.GetByIdAsync(2);

                // Assert
                Assert.NotNull(auditLog);
                Assert.Equal(EntityState.Modified, auditLog.ChangeType);
                Assert.Equal("a", auditLog.EntityName);
                Assert.Equal(2, auditLog.Id);
                Assert.Equal(AuditLogStatus.Created, auditLog.Status);
                Assert.NotEqual(DateTimeOffset.MinValue, auditLog.Timestamp);
            }
        }

        /// <summary>
        /// Should return not processed audit log entries.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNotProcessedAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.AuditLogs.AddRangeAsync(
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "a",
                        Id = 1,
                        Status = AuditLogStatus.Processed,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "a",
                        Id = 2,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "b",
                        Id = 3,
                        Status = AuditLogStatus.Error,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "b",
                        Id = 4,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    });
                await context.SaveChangesAsync();

                // Act
                IAuditLogRepository testSubject = new AuditLogRepository(context);
                List<AuditLog> auditLogEntries = await testSubject.GetNotProcessedAsync();

                // Act
                Assert.Collection(auditLogEntries,
                    auditLog =>
                    {
                        Assert.Equal(EntityState.Modified, auditLog.ChangeType);
                        Assert.Equal("a", auditLog.EntityName);
                        Assert.Equal(2, auditLog.Id);
                        Assert.Equal(AuditLogStatus.Created, auditLog.Status);
                        Assert.NotEqual(DateTimeOffset.MinValue, auditLog.Timestamp);
                    },
                    auditLog =>
                    {
                        Assert.Equal(EntityState.Modified, auditLog.ChangeType);
                        Assert.Equal("b", auditLog.EntityName);
                        Assert.Equal(4, auditLog.Id);
                        Assert.Equal(AuditLogStatus.Created, auditLog.Status);
                        Assert.NotEqual(DateTimeOffset.MinValue, auditLog.Timestamp);
                    });
            }
        }

        /// <summary>
        /// Should return null when Id does not exists.
        /// </summary>
        [Fact]
        public async Task ShouldReturnNullWhenIdDoesNotExistsAsync()
        {
            using (StockManagementContext context = new StockManagementContext(CreateOptions()))
            {
                // Arrange
                await context.Database.EnsureCreatedAsync();
                await context.AuditLogs.AddRangeAsync(
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "a",
                        Id = 1,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "a",
                        Id = 2,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    },
                    new AuditLog
                    {
                        ChangeType = EntityState.Modified,
                        EntityName = "b",
                        Id = 3,
                        Status = AuditLogStatus.Created,
                        Timestamp = DateTimeOffset.UtcNow,
                    });
                await context.SaveChangesAsync();

                // Act
                IAuditLogRepository testSubject = new AuditLogRepository(context);
                AuditLog? auditLog = await testSubject.GetByIdAsync(20);

                // Act
                Assert.Null(auditLog);
            }
        }

        /// <summary>
        /// Gets the options to create a new EF core context instance.
        /// </summary>
        /// <param name="name">Name of the in-memory database.</param>
        /// <returns>The options to create a new EF core context.</returns>
        private DbContextOptions<StockManagementContext> CreateOptions([CallerFilePath] string filePath = "", [CallerMemberName] string name = "")
        {
            return new DbContextOptionsBuilder<StockManagementContext>()
                .UseInMemoryDatabase($"{filePath}-{name}")
                .Options;
        }
    }
}
