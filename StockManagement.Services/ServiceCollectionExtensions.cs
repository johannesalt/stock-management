using Microsoft.Extensions.DependencyInjection;
using StockManagement.Services.AuditLogs;
using StockManagement.Services.Customers;
using StockManagement.Services.Materials;
using StockManagement.Services.OrderItems;
using StockManagement.Services.Orders;
using StockManagement.Services.StockKeepingUnits;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the background services to the specified service collection.
        /// </summary>
        /// <param name="services">The service collection to add the background services to.</param>
        /// <returns>A reference to this instance after the operation has completed.</returns>
        public static IServiceCollection AddBackgroundServices(this IServiceCollection services)
        {
            services.AddHostedService<ImportOrdersFromJsonFileBackgroundService>();
            services.AddHostedService<StockManagementBackgroundService>();
            return services;
        }

        /// <summary>
        /// Adds the services to the specified service collection.
        /// </summary>
        /// <param name="services">The service collection to add the services to.</param>
        /// <returns>A reference to this instance after the operation has completed.</returns>
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddTransient<IAllocationService, AllocationService>();
            services.AddTransient<IAuditLogProcessingService, AuditLogProcessingService>();
            services.AddTransient<IAuditLogService, AuditLogService>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<IImportOrdersFromJsonFileService, ImportOrdersFromJsonFileService>();
            services.AddTransient<IMaterialService, MaterialService>();
            services.AddTransient<IMaterialAvailabilityCheckService, MaterialAvailabilityCheckService>();
            services.AddTransient<IOrderCancellationService, OrderCancellationService>();
            services.AddTransient<IOrderCompletionService, OrderCompletionService>();
            services.AddTransient<IOrderItemCancellationService, OrderItemCancellationService>();
            services.AddTransient<IOrderItemService, OrderItemService>();
            services.AddTransient<IOrderService, OrderService>();
            services.AddTransient<IStockKeepingUnitService, StockKeepingUnitService>();
            return services;
        }
    }
}
