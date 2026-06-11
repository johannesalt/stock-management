using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StockManagement.Data.Models;
using StockManagement.Repositories.AuditLogs;
using StockManagement.Repositories.Orders;
using StockManagement.Services.AuditLogs;

namespace StockManagement.Services.StockManagement
{
    public class StockManagementBackgroundService : BackgroundService
    {
        /// <summary>
        /// Used to retrieve objects from dependency injection.
        /// </summary>
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="StockManagementBackgroundService" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve objects from dependency injection.</param>
        public StockManagementBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await ProcessAuditLogEntriesAsync(cancellationToken);
                await ProcessMaterialCheckRequiredOrdersAsync(cancellationToken);
                await ProcessNextOrderAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Process the audit log entries.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ProcessAuditLogEntriesAsync(CancellationToken cancellationToken)
        {
            List<AuditLog> auditLogEntries;

            do
            {
                using (IServiceScope scope = _serviceProvider.CreateScope())
                {
                    IAuditLogRepository repository = scope.ServiceProvider.GetRequiredService<IAuditLogRepository>();
                    IAuditLogProcessingService service = scope.ServiceProvider.GetRequiredService<IAuditLogProcessingService>();

                    auditLogEntries = await repository.GetNotProcessedAsync(100, cancellationToken);
                    await service.ProcessAsync(auditLogEntries, cancellationToken);
                }
            }
            while (auditLogEntries.Any() && !cancellationToken.IsCancellationRequested);
        }

        /// <summary>
        /// Process potential oversupplied orders.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ProcessMaterialCheckRequiredOrdersAsync(CancellationToken cancellationToken)
        {
            Order? order = null;

            do
            {
                using (IServiceScope scope = _serviceProvider.CreateScope())
                {
                    IOrderRepository repository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

                    order = await repository.GetNextMaterialCheckRequiredAsync(cancellationToken);
                    if (order != null)
                    {
                        IMaterialAvailabilityCheckService service = scope.ServiceProvider.GetRequiredService<IMaterialAvailabilityCheckService>();
                        await service.ProcessAsync(order, cancellationToken);
                    }
                }
            }
            while (order != null && !cancellationToken.IsCancellationRequested);
        }

        /// <summary>
        /// Process the next order.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ProcessNextOrderAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IOrderRepository repository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

                Order? order = await repository.GetNextOrderAsync(cancellationToken);
                if (order != null)
                {
                    IAllocationService allocationService = scope.ServiceProvider.GetRequiredService<IAllocationService>();
                    await allocationService.ProcessAsync(order, cancellationToken);
                }
                else
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(50), cancellationToken);
                }
            }
        }
    }
}
