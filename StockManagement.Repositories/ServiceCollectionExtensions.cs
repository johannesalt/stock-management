using Microsoft.Extensions.DependencyInjection;
using StockManagement.Repositories.AuditLogs;
using StockManagement.Repositories.Customers;
using StockManagement.Repositories.Materials;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;

namespace StockManagement.Repositories
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the repositories to the specified service collection.
        /// </summary>
        /// <param name="services">The service collection to add the services to.</param>
        /// <returns>A reference to this instance after the operation has completed.</returns>
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddTransient<ICustomerRepository, CustomerRepository>();
            services.AddTransient<IAuditLogRepository, AuditLogRepository>();
            services.AddTransient<IMaterialRepository, MaterialRepository>();
            services.AddTransient<IOrderItemRepository, OrderItemRepository>();
            services.AddTransient<IOrderRepository, OrderRepository>();
            services.AddTransient<IStockKeepingUnitAllocationRepository, StockKeepingUnitAllocationRepository>();
            services.AddTransient<IStockKeepingUnitRepository, StockKeepingUnitRepository>();
            return services;
        }
    }
}