using Microsoft.AspNetCore.Components;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Services.Materials;
using StockManagement.Services.OrderItems;

namespace StockManagement.Components.Components
{
    public partial class OrderItemTable : BaseComponent
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemTable" /> class.
        /// </summary>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public OrderItemTable(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Occurs when an order item was added.
        /// </summary>
        [Parameter]
        public EventCallback Added { get; set; }

        /// <summary>
        /// Gets the order items.
        /// </summary>
        public List<OrderItem> Items { get; } = new List<OrderItem>();

        /// <summary>
        /// Gets the materials.
        /// </summary>
        public List<Material> Materials { get; } = new List<Material>();

        /// <summary>
        /// Gets or sets the Id of the order.
        /// </summary>
        [Parameter]
        public int? OrderId { get; set; }

        /// <summary>
        /// Gets or sets the status of the order.
        /// </summary>
        [Parameter]
        public OrderStatus? OrderStatus { get; set; }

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
            await GoToPageAsync(1);
            await ReloadMaterialsAsync(CancellationToken);
        }

        /// <summary>
        /// Returns a value indicating whether the order is canceled or not.
        /// </summary>
        /// <returns>True; if the order is canceled.</returns>
        public bool IsCanceled()
        {
            if (OrderStatus == null)
            {
                return false;
            }

            OrderStatus status = OrderStatus.Value;
            return status.HasFlag(Data.Models.Enums.OrderStatus.Canceled);
        }

        /// <summary>
        /// Returns a value indicating whether the order is completed or not.
        /// </summary>
        /// <returns>True; if the order is completed.</returns>
        public bool IsCompleted()
        {
            if (OrderStatus == null)
            {
                return false;
            }

            OrderStatus status = OrderStatus.Value;
            return status.HasFlag(Data.Models.Enums.OrderStatus.Delivered);
        }

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        /// <param name="page">Page number.</param>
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
                await GoToPageAsync(scope.ServiceProvider, page, cancellationToken);
            }
        }

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="page">Page number.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object representing the operation.</returns>
        public async Task GoToPageAsync(IServiceProvider serviceProvider, int page, CancellationToken cancellationToken)
        {
            IOrderItemService service = serviceProvider.GetRequiredService<IOrderItemService>();

            Page = page;
            Pages = await GetPagesAsync(service, cancellationToken);

            List<OrderItem> orderItems = await GetByOrderIdAsync(service, cancellationToken);
            Items.Clear();
            Items.AddRange(orderItems);

            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Reload the order items.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadAsync(CancellationToken cancellationToken)
        {
            await GoToPageAsync(Page, cancellationToken);
            await ReloadMaterialsAsync(cancellationToken);
        }

        /// <summary>
        /// Gets all order items.
        /// </summary>
        /// <param name="service">Used to get the order items.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The materials.</returns>
        private async Task<List<OrderItem>> GetByOrderIdAsync(IOrderItemService service, CancellationToken cancellationToken)
        {
            if (OrderId == null)
            {
                return new List<OrderItem>();
            }

            int page = Math.Max(1, Page);
            return await service.GetByOrderIdAsync((int)OrderId, page, PageSize, cancellationToken);
        }

        /// <summary>
        /// Gets the number of pages.
        /// </summary>
        /// <param name="service">Used to get the order items.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Number of pages.</returns>
        private async Task<int> GetPagesAsync(IOrderItemService service, CancellationToken cancellationToken)
        {
            if (OrderId == null)
            {
                return 0;
            }

            double totalCount = await service.CountByOrderIdAsync((int)OrderId, cancellationToken);
            return (int)Math.Ceiling(totalCount / PageSize);
        }

        /// <summary>
        /// Reload the materials.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadMaterialsAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ReloadMaterialsAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Reload the materials.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadMaterialsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            try
            {
                IMaterialService service = serviceProvider.GetRequiredService<IMaterialService>();
                List<Material> materials = await service.GetAllAsync(cancellationToken);

                Materials.Clear();
                Materials.AddRange(materials);

                await InvokeAsync(StateHasChanged);
            }
            catch (OperationCanceledException)
            {
                // Ignore
            }
        }
    }
}
