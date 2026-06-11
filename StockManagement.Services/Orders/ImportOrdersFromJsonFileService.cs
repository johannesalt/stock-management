using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.Customers;
using StockManagement.Repositories.Materials;
using StockManagement.Repositories.Orders;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StockManagement.Services.Orders
{
    public class ImportOrdersFromJsonFileService : IImportOrdersFromJsonFileService
    {
        /// <summary>
        /// Used to create, retrieve and update customers.
        /// </summary>
        private readonly ICustomerRepository _customerRepository;

        /// <summary>
        /// Used to perform logging.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Used to create, retrieve and update orders.
        /// </summary>
        private readonly IOrderRepository _orderRepository;

        /// <summary>
        /// Used to create, retrieve and update products.
        /// </summary>
        private readonly IMaterialRepository _materialRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportOrdersFromJsonFileService" /> class.
        /// </summary>
        /// <param name="customerRepository">Used to create, retrieve and update customers.</param>
        /// <param name="logger">Used to perform logging.</param>
        /// <param name="orderRepository">Used to create, retrieve and update orders.</param>
        /// <param name="materialRepository">Used to create, retrieve and update products.</param>
        public ImportOrdersFromJsonFileService(
            ICustomerRepository customerRepository,
            ILogger<ImportOrdersFromJsonFileService> logger,
            IOrderRepository orderRepository,
            IMaterialRepository materialRepository)
        {
            _customerRepository = customerRepository;
            _logger = logger;
            _orderRepository = orderRepository;
            _materialRepository = materialRepository;
        }

        /// <inheritdoc />
        public async Task<bool> ImportAsync(IFileInfo file, CancellationToken cancellationToken)
        {
            if (!file.Exists)
            {
                _logger.LogWarning("File '{0}' does not exists. Skip import", file);
                return false;
            }

            OrderFromJsonFile[]? orders = await ParseAsync(file, cancellationToken);
            if (orders == null)
            {
                return false;
            }

            if (!await ImportAsync(orders, cancellationToken))
            {
                return false;
            }

            DeleteFile(file);
            return true;
        }

        /// <summary>
        /// Delete the file.
        /// </summary>
        /// <param name="file">File to delete.</param>
        private void DeleteFile(IFileInfo file)
        {
            if (string.IsNullOrEmpty(file.PhysicalPath))
            {
                return;
            }

            try
            {
                File.Delete(file.PhysicalPath);
            }
            catch
            {
                // ignore
            }
        }

        /// <summary>
        /// Gets the customers or create new entities.
        /// </summary>
        /// <param name="orders">The orders.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The material.</returns>
        private async Task<Dictionary<string, Customer>> GetOrCreateCustomersAsync(IEnumerable<OrderFromJsonFile> orders, CancellationToken cancellationToken)
        {
            Dictionary<string, Customer> customers = new Dictionary<string, Customer>();

            string[] names = orders
                .Select(item => item.CustomerName)
                .Distinct()
                .OfType<string>()
                .ToArray();
            foreach (string name in names)
            {
                Customer customer = await GetOrCreateCustomerAsync(name, cancellationToken);
                customers.Add(name, customer);
            }

            return customers;
        }

        /// <summary>
        /// Try to find existing customer. If no customer was found, create a new entity.
        /// </summary>
        /// <param name="name">Name of the customer.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The customer.</returns>
        private async Task<Customer> GetOrCreateCustomerAsync(string? name, CancellationToken cancellationToken)
        {
            Customer? customer = await _customerRepository.GetByNameAsync(name ?? throw new ArgumentNullException(nameof(name)), cancellationToken);
            if (customer == null)
            {
                customer = new Customer { Name = name };
                await _customerRepository.AddAsync(customer);
            }

            return customer;
        }

        /// <summary>
        /// Gets the materials or create new entities.
        /// </summary>
        /// <param name="orders">The orders.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The material.</returns>
        private async Task<Dictionary<string, Material>> GetOrCreateMaterialsAsync(IEnumerable<OrderFromJsonFile> orders, CancellationToken cancellationToken)
        {
            Dictionary<string, Material> materials = new Dictionary<string, Material>();

            string[] names = orders
                .SelectMany(order => order.Items)
                .Select(item => item.MaterialName)
                .Distinct()
                .OfType<string>()
                .ToArray();
            foreach (string name in names)
            {
                Material material = await GetOrCreateMaterialAsync(name, cancellationToken);
                materials.Add(name, material);
            }

            return materials;
        }

        /// <summary>
        /// Try to find existing material. If not material was found, create a new entity.
        /// </summary>
        /// <param name="name">Name of the material.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The material.</returns>
        private async Task<Material> GetOrCreateMaterialAsync(string name, CancellationToken cancellationToken = default)
        {
            Material? material = await _materialRepository.GetByNameAsync(name, cancellationToken);
            if (material == null)
            {
                material = new Material { Name = name };
                await _materialRepository.AddAsync(material);
            }

            return material;
        }

        /// <summary>
        /// Imports the given order items.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="orderItems">The order items to import.</param>
        /// <param name="materials">The materials.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ImportAsync(Order order, IEnumerable<OrderItemFromJsonFile> orderItems, Dictionary<string, Material> materials, CancellationToken cancellationToken)
        {
            foreach (OrderItemFromJsonFile item in orderItems)
            {
                if (string.IsNullOrEmpty(item.MaterialName))
                {
                    continue;
                }

                order.Items.Add(new OrderItem
                {
                    CreatedOn = DateTimeOffset.UtcNow,
                    Material = materials[item.MaterialName],
                    ModifiedOn = DateTimeOffset.UtcNow,
                    ItemNumber = item.ItemNumber ?? throw new InvalidDataException(),
                    Order = order,
                    Quantity = item.Quantity ?? throw new InvalidDataException(),
                    Status = OrderStatus.Created
                });
            }
        }

        /// <summary>
        /// Imports the given orders.
        /// </summary>
        /// <param name="orders">The orders to imports.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>True, if the orders were imported; otherwise false.</returns>
        private async Task<bool> ImportAsync(OrderFromJsonFile[] orders, CancellationToken cancellationToken)
        {
            if (!Validate(orders))
            {
                _logger.LogWarning("Orders are not valid. Skip import");
                return false;
            }

            try
            {
                Dictionary<string, Customer> customers = await GetOrCreateCustomersAsync(orders, cancellationToken);
                Dictionary<string, Material> materials = await GetOrCreateMaterialsAsync(orders, cancellationToken);

                foreach (OrderFromJsonFile order in orders)
                {
                    if (string.IsNullOrEmpty(order.CustomerName))
                    {
                        continue;
                    }

                    Order entity = new Order
                    {
                        CreatedOn = DateTimeOffset.UtcNow,
                        Customer = customers[order.CustomerName],
                        CompleteDeliveryRequired = order.CompleteDeliveryRequired,
                        ModifiedOn = DateTimeOffset.UtcNow,
                        Priority = order.Priority ?? throw new InvalidDataException(),
                        Status = OrderStatus.Created
                    };

                    await ImportAsync(entity, order.Items, materials, cancellationToken);
                    await _orderRepository.AddAsync(entity, cancellationToken);
                }

                await _orderRepository.SaveAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not import the orders: {0}", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Parse the given file and return the orders.
        /// </summary>
        /// <param name="file">The file to parse.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders or null.</returns>
        private async Task<OrderFromJsonFile[]?> ParseAsync(IFileInfo file, CancellationToken cancellationToken)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                using (Stream stream = file.CreateReadStream())
                {
                    return await JsonSerializer.DeserializeAsync<OrderFromJsonFile[]>(stream, options, cancellationToken: cancellationToken);
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Could not parse orders. Skip import.");
                return null;
            }
        }

        /// <summary>
        /// Test whether the given object instance is valid.
        /// </summary>
        /// <typeparam name="T">Type of object to validate.</typeparam>
        /// <param name="obj">The object instance to validate.</param>
        /// <returns>True if the object instance is valid; otherwise false.</returns>
        private bool IsValid<T>(T obj)
        {
            if (obj == null)
            {
                _logger.LogWarning("Cannot validate object, as it is null");
                return false;
            }

            List<ValidationResult> validationResults = new List<ValidationResult>();

            ValidationContext validationContext = new ValidationContext(obj);
            if (!Validator.TryValidateObject(obj, validationContext, validationResults, true))
            {
                string errorMessage = string.Join(Environment.NewLine, validationResults.Select(validationResult => validationResult.ErrorMessage));
                _logger.LogWarning("Object is invalid: {0}", errorMessage);

                return false;
            }

            return true;
        }

        /// <summary>
        /// Test whether the given orders are valid.
        /// </summary>
        /// <param name="orders">The orders to validate.</param>
        /// <returns>True if the orders are valid; otherwise false.</returns>
        private bool Validate(IEnumerable<OrderFromJsonFile> orders)
        {
            return orders.All(Validate);
        }

        /// <summary>
        /// Test whether the given order is valid.
        /// </summary>
        /// <param name="order">The order to validate.</param>
        /// <returns>True if the order is valid; otherwise false.</returns>
        private bool Validate(OrderFromJsonFile order)
        {
            return IsValid(order) && Validate(order.Items);
        }

        /// <summary>
        /// Test whether the given order items are valid.
        /// </summary>
        /// <param name="items">The order items to validate.</param>
        /// <returns>True if the order items are valid; otherwise false.</returns>
        private bool Validate(IEnumerable<OrderItemFromJsonFile> items)
        {
            return items.All(Validate);
        }

        /// <summary>
        /// Test whether the given order item is valid.
        /// </summary>
        /// <param name="item">The order item to validate.</param>
        /// <returns>True if the order item is valid; otherwise false.</returns>
        private bool Validate(OrderItemFromJsonFile item)
        {
            return IsValid(item);
        }

        private class OrderFromJsonFile
        {
            /// <summary>
            /// Gets or sets the customer name.
            /// </summary>
            [Required]
            [StringLength(256)]
            public string? CustomerName { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether complete delivery is required.
            /// </summary>
            public bool CompleteDeliveryRequired { get; set; }

            /// <summary>
            /// Gets or sets the order items.
            /// </summary>
            public List<OrderItemFromJsonFile> Items { get; set; } = new List<OrderItemFromJsonFile>();

            /// <summary>
            /// Gets or sets the priority.
            /// </summary>
            [Required]
            [EnumDataType(typeof(Priority))]
            [JsonConverter(typeof(JsonStringEnumConverter<Priority>))]
            public Priority? Priority { get; set; }
        }

        private class OrderItemFromJsonFile
        {
            /// <summary>
            /// Gets or sets the item number.
            /// </summary>
            [Required]
            [Range(0, int.MaxValue)]
            public int? ItemNumber { get; set; }

            /// <summary>
            /// Gets or sets the name of the material.
            /// </summary>
            [Required]
            [StringLength(256)]
            public string? MaterialName { get; set; }

            /// <summary>
            /// Gets or sets the quantity.
            /// </summary>
            [Required]
            [Range(0, double.MaxValue)]
            public decimal? Quantity { get; set; }
        }
    }
}