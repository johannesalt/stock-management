using Microsoft.AspNetCore.Components;
using StockManagement.Components.Components;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Services.Customers;
using StockManagement.Services.Orders;
using System.ComponentModel.DataAnnotations;

namespace StockManagement.Components.Pages
{
    public partial class OrderPage : Editor
    {
        /// <summary>
        /// Used to graceful stop the tasks.
        /// </summary>
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        /// <summary>
        /// Navigation manager.
        /// </summary>
        private readonly NavigationManager _navigationManager;

        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// A value indicating whether complete delivery is required.
        /// </summary>
        private bool _completeDeliveryRequired;

        /// <summary>
        /// The Id of the customer.
        /// </summary>
        private int? _customerId;

        /// <summary>
        /// The piority.
        /// </summary>
        private Priority? _priority;

        /// <summary>
        /// The status of the order.
        /// </summary>
        private OrderStatus? _status;

        /// <summary>
        /// Order item table.
        /// </summary>
        private OrderItemTable? _orderItems;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPage" /> class.
        /// </summary>
        /// <param name="navigationManager">The navigation manager.</param>
        /// <param name="serviceProvider">Used to retrieve services.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public OrderPage(NavigationManager navigationManager, IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory) : base(serviceProvider)
        {
            _navigationManager = navigationManager;
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets or sets a value indicating whether complete delivery is required.
        /// </summary>
        [Required]
        public bool CompleteDeliveryRequired
        {
            get => _completeDeliveryRequired;
            set
            {
                if (CompleteDeliveryRequired == value)
                {
                    return;
                }

                _completeDeliveryRequired = value;
                NotifyFieldChanged(() => CompleteDeliveryRequired);
            }
        }

        /// <summary>
        /// Gets or sets the id of the customer.
        /// </summary>
        [Required]
        public int? CustomerId
        {
            get => _customerId;
            set
            {
                if (CustomerId == value)
                {
                    return;
                }

                _customerId = value;
                NotifyFieldChanged(() => CustomerId);
            }
        }

        /// <summary>
        /// Gets or sets the customers.
        /// </summary>
        public List<Customer> Customers { get; set; } = new List<Customer>();

        /// <summary>
        /// Gets or sets the Id of the order.
        /// </summary>
        [Parameter]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        [Required]
        [EnumDataType(typeof(Priority))]
        public Priority? Priority
        {
            get => _priority;
            set
            {
                if (Priority == value)
                {
                    return;
                }

                _priority = value;
                NotifyFieldChanged(() => Priority);
            }
        }

        /// <summary>
        /// Gets the priorities.
        /// </summary>
        public Priority[] Priorities { get; } = Enum.GetValues<Priority>();

        /// <summary>
        /// Gets or sets the order status.
        /// </summary>
        [EnumDataType(typeof(OrderStatus))]
        public OrderStatus? Status
        {
            get => _status;
            set
            {
                if (Status == value)
                {
                    return;
                }

                _status = value;
                NotifyFieldChanged(() => Status);
            }
        }

        /// <inheritdoc />
        public override void Dispose()
        {
            _cancellationTokenSource.Cancel();
        }

        /// <inheritdoc />
        protected override async Task OnInitializedAsync()
        {
            await ReloadAsync();
            EnableAutoReload();
        }

        /// <summary>
        /// Cancel editing.
        /// </summary>
        public async Task ResetAsync()
        {
            await ResetAsync(CancellationToken);
        }

        /// <summary>
        /// Cancel editing.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ResetAsync(CancellationToken cancellationToken)
        {
            if (Id == null)
            {
                _navigationManager.NavigateTo("/orders");
                return;
            }

            MarkAsUnmodified(() => CompleteDeliveryRequired);
            MarkAsUnmodified(() => CustomerId);
            MarkAsUnmodified(() => Priority);
            MarkAsUnmodified(() => Status);

            await ReloadAsync(cancellationToken);
        }

        /// <summary>
        /// Gets the CSS classes of the row.
        /// </summary>
        /// <returns>CSS classes of the row.</returns>
        public string GetCssClass()
        {
            if (Status == null)
            {
                return string.Empty;
            }

            OrderStatus status = Status.Value;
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
        /// Gets the status text.
        /// </summary>
        /// <returns>Status text.</returns>
        public string GetStatusText()
        {
            if (Status == null)
            {
                return string.Empty;
            }

            OrderStatus status = Status.Value;
            if (status.HasFlag(OrderStatus.Canceled))
            {
                return Resources.Strings.Canceled;
            }

            if (status.HasFlag(OrderStatus.Insufficient))
            {
                return Resources.Strings.Insufficient;
            }

            if (status.HasFlag(OrderStatus.Allocated))
            {
                return Resources.Strings.Allocated;
            }

            if (status.HasFlag(OrderStatus.Delivered))
            {
                return Resources.Strings.Delivered;
            }

            return Resources.Strings.Created;
        }

        /// <summary>
        /// Cancel the order.
        /// </summary>
        public async Task CancelAsync()
        {
            await CancelAsync(CancellationToken);
        }

        /// <summary>
        /// Cancel the order.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task CancelAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await CancelAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Cancel the order.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task CancelAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Id != null)
            {
                IOrderCancellationService service = serviceProvider.GetRequiredService<IOrderCancellationService>();
                await service.CancelAsync((int)Id, cancellationToken);

                await ReloadAsync();
            }
        }

        /// <summary>
        /// Complete the order.
        /// </summary>
        public async Task CompleteAsync()
        {
            await CompleteAsync(CancellationToken);
        }

        /// <summary>
        /// Complete the order.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task CompleteAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await CompleteAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Complete the order.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task CompleteAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Id != null)
            {
                IOrderCompletionService service = serviceProvider.GetRequiredService<IOrderCompletionService>();
                await service.CompleteAsync((int)Id, cancellationToken);

                await ReloadAsync();
            }
        }

        /// <summary>
        /// Returns a value indicating whether the order is canceled or not.
        /// </summary>
        /// <returns>True; if the order is canceled.</returns>
        public bool IsCanceled()
        {
            if (Status == null)
            {
                return false;
            }

            return Status.Value.HasFlag(OrderStatus.Canceled);
        }

        /// <summary>
        /// Returns a value indicating whether the order is ready for delivery or not.
        /// </summary>
        /// <returns>True; if the order is ready for delivery.</returns>
        public bool IsReadyForDelivery()
        {
            if (Status == null)
            {
                return false;
            }

            OrderStatus status = Status.Value;
            if (status.HasFlag(OrderStatus.ReprocessingRequired))
            {
                return false;
            }

            return status.HasFlag(OrderStatus.Allocated) && status.HasFlag(OrderStatus.Processed);
        }

        /// <summary>
        /// Returns a value indicating whether the order is completed or not.
        /// </summary>
        /// <returns>True; if the order is completed.</returns>
        public bool IsCompleted()
        {
            if (Status == null)
            {
                return false;
            }

            return Status.Value.HasFlag(OrderStatus.Delivered);
        }

        /// <summary>
        /// Returns a value indicating whether the order is valid or not.
        /// </summary>
        /// <returns>True; if order is valid.</returns>
        public bool IsValid()
        {
            return Context.Validate();
        }

        /// <summary>
        /// Save the changes.
        /// </summary>
        public async Task SaveAsync()
        {
            await SaveAsync(CancellationToken);
        }

        /// <summary>
        /// Save the changes.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task SaveAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await SaveAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Save the changes.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task SaveAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (!Context.Validate())
            {
                return;
            }

            Order order = new Order
            {
                CompleteDeliveryRequired = CompleteDeliveryRequired,
                CustomerId = CustomerId!.Value,
                Priority = Priority!.Value
            };

            if (Id == null)
            {
                await AddAsync(serviceProvider, order, cancellationToken);
            }
            else
            {
                await UpdateAsync(serviceProvider, order, cancellationToken);
            }
        }

        /// <summary>
        /// Adds the specified order.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="order">The order to add.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task AddAsync(IServiceProvider serviceProvider, Order order, CancellationToken cancellationToken)
        {
            IOrderService service = serviceProvider.GetRequiredService<IOrderService>();
            Order result = await service.AddAsync(order, cancellationToken);

            _navigationManager.NavigateTo($"/order/{result.Id}");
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
            CancellationToken ct = _cancellationTokenSource.Token;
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
                await ReloadAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Reload the data.
        /// </summary>
        private async Task ReloadAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ReloadCustomerAsync(scope.ServiceProvider, cancellationToken);
                await ReloadOrderAsync(scope.ServiceProvider, cancellationToken);
            }

            if (_orderItems != null)
            {
                await _orderItems.ReloadAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Reload the data.
        /// </summary>
        private async Task ReloadAsync()
        {
            await ReloadAsync(CancellationToken);
        }

        /// <summary>
        /// Reload the customers.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadCustomerAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            ICustomerService service = serviceProvider.GetRequiredService<ICustomerService>();
            Customers = (await service.GetAllAsync())
                .OrderBy(customer => customer.Name)
                .ToList();
        }

        /// <summary>
        /// Reload the order.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ReloadOrderAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Id == null)
            {
                return;
            }

            IOrderService service = serviceProvider.GetRequiredService<IOrderService>();
            Order? order = await service.GetByIdAsync((int)Id);
            if (order == null)
            {
                _navigationManager.NotFound();
                return;
            }

            if (!IsModified(() => CompleteDeliveryRequired))
            {
                _completeDeliveryRequired = order.CompleteDeliveryRequired;
                await InvokeAsync(StateHasChanged);
            }

            if (!IsModified(() => CustomerId))
            {
                _customerId = order.CustomerId;
                await InvokeAsync(StateHasChanged);
            }

            if (!IsModified(() => Priority))
            {
                _priority = order.Priority;
                await InvokeAsync(StateHasChanged);
            }

            if (!IsModified(() => Status))
            {
                _status = order.Status;
                await InvokeAsync(StateHasChanged);
            }
        }


        /// <summary>
        /// Update the specified order.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="order">The order to update.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns></returns>
        private async Task UpdateAsync(IServiceProvider serviceProvider, Order order, CancellationToken cancellationToken)
        {
            order.Id = Id!.Value;

            IOrderService service = serviceProvider.GetRequiredService<IOrderService>();
            await service.UpdateAsync(order, cancellationToken);

            MarkAsUnmodified(() => CompleteDeliveryRequired);
            MarkAsUnmodified(() => CustomerId);
            MarkAsUnmodified(() => Priority);
            MarkAsUnmodified(() => Status);
        }
    }
}
