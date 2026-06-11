using Microsoft.AspNetCore.Components;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Resources;
using StockManagement.Services.Customers;
using StockManagement.Services.Orders;

namespace StockManagement.Components.Pages
{
    public partial class OrdersPage : BaseComponent
    {
        /// <summary>
        /// Navigation manager.
        /// </summary>
        private readonly NavigationManager _navigationManager;

        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPage" /> class.
        /// </summary>
        /// <param name="navigationManager">The navigation manager.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public OrdersPage(
            NavigationManager navigationManager,
            IServiceScopeFactory serviceScopeFactory)
        {
            _navigationManager = navigationManager;
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets the customers.
        /// </summary>
        public Dictionary<int, Customer> Customers { get; } = new Dictionary<int, Customer>();

        /// <summary>
        /// Gets the orders.
        /// </summary>
        public List<Order> Orders { get; } = new List<Order>();

        /// <summary>
        /// Gets or sets the current page number.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the number of pages.
        /// </summary>
        public int Pages { get; private set; } = 0;

        /// <summary>
        /// Gets the number of items to display per page.
        /// </summary>
        public int PageSize { get; } = 25;

        /// <inheritdoc />
        protected override async Task OnInitializedAsync()
        {
            await ReloadCustomersAsync(CancellationToken);
            await GoToPageAsync(1);
            EnableAutoReload();
        }

        /// <summary>
        /// Adds/creates an order.
        /// </summary>
        public void Create()
        {
            string url = URLs.CreateOrder;
            _navigationManager.NavigateTo(url);
        }

        /// <summary>
        /// Gets the CSS classes of the row.
        /// </summary>
        /// <param name="orderStatus">Status of the order.</param>
        /// <returns>CSS classes of the row.</returns>
        public string GetCssClass(OrderStatus? orderStatus)
        {
            if (orderStatus == null)
            {
                return string.Empty;
            }

            OrderStatus status = orderStatus.Value;
            if (status.HasFlag(OrderStatus.Canceled))
            {
                return "text-secondary";
            }

            if (status.HasFlag(OrderStatus.Insufficient))
            {
                return "text-danger";
            }

            if (status.HasFlag(OrderStatus.Allocated))
            {
                return "text-success";
            }

            if (status.HasFlag(OrderStatus.Delivered))
            {
                return "text-success";
            }

            return string.Empty;
        }

        /// <summary>
        /// Gets the name of the customer.
        /// </summary>
        /// <param name="customerId">Id of the customer.</param>
        /// <returns>The name of the customer.</returns>
        public string? GetCustomerName(int? customerId)
        {
            if (customerId == null)
            {
                return string.Empty;
            }

            Customer? customer = Customers.GetValueOrDefault((int)customerId);
            return customer?.Name;
        }

        /// <summary>
        /// Gets the status text.
        /// </summary>
        /// <param name="orderStatus">Status of the order.</param>
        /// <returns>Status text.</returns>
        public string GetStatusText(OrderStatus? orderStatus)
        {
            if (orderStatus == null)
            {
                return string.Empty;
            }

            OrderStatus status = orderStatus.Value;
            if (status.HasFlag(OrderStatus.Canceled))
            {
                return Strings.Canceled;
            }

            if (status.HasFlag(OrderStatus.Insufficient))
            {
                return Strings.Insufficient;
            }

            if (status.HasFlag(OrderStatus.Allocated))
            {
                return Strings.Allocated;
            }

            if (status.HasFlag(OrderStatus.Delivered))
            {
                return Strings.Delivered;
            }

            return Strings.Created;
        }

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        /// <param name="page">Page number.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object representing the operation.</returns>
        public async Task GoToPageAsync(int page)
        {
            await GoToPageAsync(page, CancellationToken);
        }

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        /// <param name="page">Page number.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object representing the operation.</returns>
        public async Task GoToPageAsync(int page, CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                IOrderService service = scope.ServiceProvider.GetRequiredService<IOrderService>();

                Page = page;
                Pages = await GetPagesAsync(service, cancellationToken);

                List<Order> orders = await GetAllAsync(service, cancellationToken);
                Orders.Clear();
                Orders.AddRange(orders);

                await InvokeAsync(StateHasChanged);
            }
        }

        /// <summary>
        /// View the order.
        /// </summary>
        /// <param name="id">Id of the order.</param>
        public void View(int id)
        {
            string url = string.Format(URLs.Order, id);
            _navigationManager.NavigateTo(url);
        }

        /// <summary>
        /// Enables auto reload.
        /// </summary>
        private void EnableAutoReload()
        {
            EnableAutoReload(TimeSpan.FromSeconds(10));
        }

        /// <summary>
        /// Enables auto reload.
        /// </summary>
        /// <param name="interval">Auto reload interval.</param>
        private void EnableAutoReload(TimeSpan interval)
        {
            CancellationToken ct = CancellationToken;
            Task.Run(async () => await EnableAutoReloadAsync(interval, ct), ct);
        }

        /// <summary>
        /// Enables auto reload.
        /// </summary>
        /// <param name="interval">Auto reload interval.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task EnableAutoReloadAsync(TimeSpan interval, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(interval);
                await ReloadCustomersAsync(cancellationToken);
                await ReloadOrdersAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Reload the cutomers.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadCustomersAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ReloadCustomersAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Reload the customers.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadCustomersAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            ICustomerService service = serviceProvider.GetRequiredService<ICustomerService>();
            List<Customer> customers = await service.GetAllAsync(cancellationToken);
            Customers.Clear();

            foreach (Customer customer in customers)
            {
                Customers.Add(customer.Id, customer);
            }

            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Reload the orders.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadOrdersAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ReloadOrdersAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Reload the orders.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadOrdersAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            int[] ids = Orders
                .Select(order => order.Id)
                .Distinct()
                .ToArray();

            IOrderService service = serviceProvider.GetRequiredService<IOrderService>();
            List<Order> orders = await service.GetByIdsAsync(ids, cancellationToken);
            Orders.Clear();
            Orders.AddRange(orders);

            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Gets all orders.
        /// </summary>
        /// <param name="service">Used to get the orders.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders.</returns>
        private async Task<List<Order>> GetAllAsync(IOrderService service, CancellationToken cancellationToken)
        {
            int page = Math.Max(1, Page);
            return await service.GetAllAsync(page, PageSize, cancellationToken);
        }

        /// <summary>
        /// Gets the number of pages.
        /// </summary>
        /// <param name="service">Used to get the orders.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Number of pages.</returns>
        private async Task<int> GetPagesAsync(IOrderService service, CancellationToken cancellationToken)
        {
            double totalCount = await service.CountAsync();
            return (int)Math.Ceiling(totalCount / PageSize);
        }
    }
}
