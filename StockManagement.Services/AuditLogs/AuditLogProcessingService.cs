using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.AuditLogs;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnits;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace StockManagement.Services.AuditLogs
{
    public class AuditLogProcessingService : IAuditLogProcessingService
    {
        /// <summary>
        /// Used to retrieve and update the audit logs.
        /// </summary>
        private readonly IAuditLogRepository _auditLogRepository;

        /// <summary>
        /// Used to perform logging.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Used to retrieve the order items.
        /// </summary>
        private readonly IOrderItemRepository _orderItemRepository;

        /// <summary>
        /// Used to retrieve the orders.
        /// </summary>
        private readonly IOrderRepository _orderRepository;

        /// <summary>
        /// Used to retrieve and update stock keeping units.
        /// </summary>
        private readonly IStockKeepingUnitRepository _stockKeepingUnitRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogProcessingService" /> class.
        /// </summary>
        /// <param name="auditLogRepository">Used to retrieve and update the audit logs.</param>
        /// <param name="logger">Used to perform logging.</param>
        /// <param name="orderItemRepository">Used to retrieve the order items.</param>
        /// <param name="orderRepository">Used to retrieve the orders.</param>
        public AuditLogProcessingService(
            IAuditLogRepository auditLogRepository,
            ILogger<AuditLogProcessingService> logger,
            IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IStockKeepingUnitRepository stockKeepingUnitRepository)
        {
            _auditLogRepository = auditLogRepository;
            _logger = logger;
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _stockKeepingUnitRepository = stockKeepingUnitRepository;
        }

        /// <inheritdoc />
        public async Task ProcessAsync(IEnumerable<AuditLog> auditLogEntries, CancellationToken cancellationToken = default)
        {
            foreach (AuditLog auditLogEntry in auditLogEntries)
            {
                await ProcessInternalAsync(auditLogEntry, cancellationToken);
            }

            await _auditLogRepository.SaveAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task ProcessAsync(AuditLog auditEntry, CancellationToken cancellationToken = default)
        {
            await ProcessInternalAsync(auditEntry, cancellationToken);
            await _auditLogRepository.SaveAsync(cancellationToken);
        }

        /// <summary>
        /// Reads the JSON value.
        /// </summary>
        /// <param name="json">JSON value to read.</param>
        /// <returns>JSON node.</returns>
        private JsonNode? Deserialize(string? json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            return JsonSerializer.Deserialize<JsonNode>(json);
        }

        /// <summary>
        /// Gets a value indicating whether reprocessing is required or not.
        /// </summary>
        /// <param name="auditEntry">The audit log entry to process.</param>
        /// <param name="newValue">New value.</param>
        /// <param name="oldValue">Old value.</param>
        /// <returns>A value indicating whether reprocessing is required.</returns>
        private bool ReprocessingRequired(AuditLog auditEntry, JsonObject? newValue, JsonObject? oldValue)
        {
            if (auditEntry.ChangeType == EntityState.Added)
            {
                return true;
            }

            return
                (
                    TryGetPropertyValue(newValue, nameof(StockKeepingUnit.Locked), out bool newLocked) &&
                    TryGetPropertyValue(oldValue, nameof(StockKeepingUnit.Locked), out bool oldLocked) &&
                    newLocked != oldLocked &&
                    newLocked == false
                ) ||
                (
                    TryGetPropertyValue(newValue, nameof(StockKeepingUnit.AvailableQuantity), out decimal _) &&
                    TryGetPropertyValue(oldValue, nameof(StockKeepingUnit.AvailableQuantity), out decimal _) &&
                    TryGetPropertyValue(newValue, nameof(StockKeepingUnit.Quantity), out decimal newQuantity) &&
                    TryGetPropertyValue(oldValue, nameof(StockKeepingUnit.Quantity), out decimal oldQuantity) &&
                    newQuantity != oldQuantity
                );
        }

        /// <summary>
        /// Gets a value indicating whether material check is required.
        /// </summary>
        /// <param name="auditEntry">The audit log entry to process.</param>
        /// <param name="newValue">New value.</param>
        /// <param name="oldValue">Old value.</param>
        /// <returns>A value indicating whether material check is required..</returns>
        private bool MaterialCheckRequired(AuditLog auditEntry, JsonObject? newValue, JsonObject? oldValue)
        {
            if (auditEntry.ChangeType != EntityState.Modified)
            {
                return false;
            }

            return
                (
                    TryGetPropertyValue(newValue, nameof(StockKeepingUnit.Locked), out bool newLocked) &&
                    TryGetPropertyValue(oldValue, nameof(StockKeepingUnit.Locked), out bool oldLocked) &&
                    newLocked != oldLocked &&
                    newLocked == true
                ) ||
                (
                    TryGetPropertyValue(newValue, nameof(StockKeepingUnit.AvailableQuantity), out decimal _) &&
                    TryGetPropertyValue(oldValue, nameof(StockKeepingUnit.AvailableQuantity), out decimal _) &&
                    TryGetPropertyValue(newValue, nameof(StockKeepingUnit.Quantity), out decimal newQuantity) &&
                    TryGetPropertyValue(oldValue, nameof(StockKeepingUnit.Quantity), out decimal oldQuantity) &&
                    newQuantity < oldQuantity
                );
        }

        /// <summary>
        /// Processes the audit log entry.
        /// </summary>
        /// <param name="auditEntry">The audit log entry to process.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ProcessInternalAsync(AuditLog auditEntry, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("Process audit log entry: {0}", auditEntry.Id);

            try
            {
                if (auditEntry.EntityName == nameof(StockKeepingUnit))
                {
                    await ProcessStockKeepingUnitChangeAsync(auditEntry, cancellationToken);
                }
                else
                {
                    auditEntry.Status = AuditLogStatus.Processed;
                }
            }
            catch (Exception ex)
            {
                auditEntry.Status = AuditLogStatus.Error;
                _logger.LogError(ex, "Could not process audit entry: {0}", auditEntry.Id);
            }

            _auditLogRepository.Update(auditEntry);
        }

        /// <summary>
        /// Process the change on the stock keeping unit.
        /// </summary>
        /// <param name="auditEntry">The audit log entry to process.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ProcessStockKeepingUnitChangeAsync(AuditLog auditEntry, CancellationToken cancellationToken = default)
        {
            // Read the entity ID
            JsonObject? entityIdObj = Deserialize(auditEntry.EntityId)?.AsObject();
            if (!TryGetPropertyValue(entityIdObj, nameof(StockKeepingUnit.Id), out int id))
            {
                auditEntry.Status = AuditLogStatus.Error;
                _logger.LogWarning("Could not parse entity Id. Skip processing of audit log: {0}", auditEntry.Id);
                return;
            }

            // Reads the values
            JsonObject? newValue = Deserialize(auditEntry.NewValues)?.AsObject();
            JsonObject? oldValue = Deserialize(auditEntry.OldValues)?.AsObject();

            // Skipping not relevant changes
            if (auditEntry.ChangeType != EntityState.Added && auditEntry.ChangeType != EntityState.Modified)
            {
                auditEntry.Status = AuditLogStatus.Processed;
                _logger.LogInformation("Not relevant. Skip processing of audit log: {0}", auditEntry.Id);
            }

            bool reprocessingRequired = ReprocessingRequired(auditEntry, newValue, oldValue);
            bool materialCheckRequired = MaterialCheckRequired(auditEntry, newValue, oldValue);
            if (!reprocessingRequired && !materialCheckRequired)
            {
                auditEntry.Status = AuditLogStatus.Processed;
                _logger.LogInformation("Not relevant. Skip processing of audit log: {0}", auditEntry.Id);
            }

            // Gets the stock keeping unit
            StockKeepingUnit? stockKeepingUnit = await _stockKeepingUnitRepository.GetByIdAsync(id, cancellationToken);
            if (stockKeepingUnit == null)
            {
                auditEntry.Status = AuditLogStatus.Processed;
                _logger.LogWarning("Could not find stock keeping unit with Id: {0}. Skip processing of audit log: {1}", id, auditEntry.Id);
                return;
            }

            // Gets the order items that must be processed again.
            List<OrderItem> orderItems = new List<OrderItem>();
            if (stockKeepingUnit.MaterialId != null)
            {
                orderItems = await _orderItemRepository.GetNeitherCanceledNorDeliveredByMaterialIdAsync((int)stockKeepingUnit.MaterialId, cancellationToken);
            }

            // Update the status flag of the order items
            foreach (OrderItem orderItem in orderItems)
            {
                if (reprocessingRequired)
                {
                    _logger.LogDebug("Reprocessing required: {0} / {1}", orderItem.OrderId, orderItem.ItemNumber);
                    orderItem.Status &= ~OrderStatus.Processed;
                    orderItem.Status |= OrderStatus.ReprocessingRequired;
                }

                if (materialCheckRequired)
                {
                    _logger.LogDebug("Material check required: {0} / {1}", orderItem.OrderId, orderItem.ItemNumber);
                    orderItem.Status &= ~OrderStatus.Processed;
                    orderItem.Status |= OrderStatus.MaterialCheckRequired;
                }

                if (reprocessingRequired || materialCheckRequired)
                {
                    _orderItemRepository.Update(orderItem);
                }
            }

            // Update the status flag of the orders
            // Setting the status flag of the order avoid querying all positions and improve the performance.
            HashSet<int> orderIds = orderItems
                .Select(orderItem => orderItem.OrderId)
                .ToHashSet();
            List<Order> orders = await _orderRepository.GetNeitherCanceledNorDeliveredByIdsAsync(orderIds, cancellationToken);
            foreach (Order order in orders)
            {
                if (reprocessingRequired)
                {
                    _logger.LogDebug("Reprocessing required: {0}", order.Id);
                    order.Status &= ~OrderStatus.Processed;
                    order.Status |= OrderStatus.ReprocessingRequired;
                }

                if (materialCheckRequired)
                {
                    _logger.LogDebug("Material check required: {0}", order.Id);
                    order.Status &= ~OrderStatus.Processed;
                    order.Status |= OrderStatus.MaterialCheckRequired;
                }

                if (reprocessingRequired || materialCheckRequired)
                {
                    _orderRepository.Update(order);
                }
            }

            // Set status to processed
            auditEntry.Status = AuditLogStatus.Processed;
        }

        /// <summary>
        /// Returns the value of a property with the specified name.
        /// </summary>
        /// <param name="obj">The JSON object.</param>
        /// <param name="propertyName">The name of the property to return.</param>
        /// <param name="value">The Value of the property with the specified name.</param>
        /// <returns>True if a property with the specified name was found; otherwise, false</returns>
        private bool TryGetPropertyValue<T>(JsonObject? obj, string propertyName, out T value) where T : struct
        {
            value = default;

            if (obj == null)
            {
                return false;
            }

            if (obj.TryGetPropertyValue(propertyName, out JsonNode? jsonNode) && jsonNode != null)
            {
                value = jsonNode.GetValue<T>();
                return true;
            }

            return false;
        }
    }
}
