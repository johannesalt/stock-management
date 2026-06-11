using Microsoft.AspNetCore.Components;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Services.OrderItems;
using System.ComponentModel.DataAnnotations;

namespace StockManagement.Components.Components
{
    public partial class OrderItemRow : Editor
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// The creation date.
        /// </summary>
        private DateTimeOffset? _createdOn;

        /// <summary>
        /// The item number.
        /// </summary>
        private int? _itemNumber;

        /// <summary>
        /// The Id of the material.
        /// </summary>
        private int? _materialId;

        /// <summary>
        /// The order quantity.
        /// </summary>
        private decimal? _quantity;

        /// <summary>
        /// The status of the order item.
        /// </summary>
        private OrderStatus? _status;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemRow" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public OrderItemRow(IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory) : base(serviceProvider)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets a value indicating whether the order item can be canceled.
        /// </summary>
        public bool CanCancel
        {
            get
            {
                OrderStatus orderStatus = OrderStatus.GetValueOrDefault(Data.Models.Enums.OrderStatus.Created);
                if (orderStatus.HasFlag(Data.Models.Enums.OrderStatus.Canceled) || orderStatus.HasFlag(Data.Models.Enums.OrderStatus.Delivered))
                {
                    return false;
                }

                OrderStatus status = Status.GetValueOrDefault(Data.Models.Enums.OrderStatus.Created);
                if (status.HasFlag(Data.Models.Enums.OrderStatus.Canceled) || status.HasFlag(Data.Models.Enums.OrderStatus.Delivered))
                {
                    return false;
                }

                return true;
            }
        }

        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        public DateTimeOffset? CreatedOn
        {
            get => _createdOn;
            set
            {
                if (CreatedOn == value)
                {
                    return;
                }

                _createdOn = value;
                NotifyFieldChanged(() => CreatedOn);
            }
        }

        /// <summary>
        /// Gets or sets the item number.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int? ItemNumber
        {
            get => _itemNumber;
            set
            {
                if (ItemNumber == value)
                {
                    return;
                }

                _itemNumber = value;
                NotifyFieldChanged(() => ItemNumber);
            }
        }

        /// <summary>
        /// Gets or sets the Id of the material.
        /// </summary>
        [Required]
        public int? MaterialId
        {
            get => _materialId;
            set
            {
                if (MaterialId == value)
                {
                    return;
                }

                _materialId = value;
                NotifyFieldChanged(() => MaterialId);
            }
        }

        /// <summary>
        /// Gets the material name.
        /// </summary>
        public string? MaterialName
        {
            get
            {
                Material? material = Materials.FirstOrDefault(m => m.Id == MaterialId);
                return material?.Name;
            }
        }

        /// <summary>
        /// Gets the materials.
        /// </summary>
        [Parameter]
        public List<Material> Materials { get; set; } = new List<Material>();

        /// <summary>
        /// Sets the order item.
        /// </summary>
        [Parameter]
        public OrderItem? Item
        {
            set
            {
                Update(value);
            }
        }

        /// <summary>
        /// Gets or sets the Id of the order.
        /// </summary>
        public int? OrderId { get; set; }

        /// <summary>
        /// Gets or sets the status of the order.
        /// </summary>
        [Parameter]
        public OrderStatus? OrderStatus { get; set; }

        /// <summary>
        /// Gets or sets the order quantity.
        /// </summary>
        [Required]
        [Range(0, double.MaxValue)]
        public decimal? Quantity
        {
            get => _quantity;
            set
            {
                if (Quantity == value)
                {
                    return;
                }

                _quantity = value;
                NotifyFieldChanged(() => Quantity);
            }
        }

        /// <summary>
        /// Gets or sets the status of the order item.
        /// </summary>
        [Required]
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

        /// <summary>
        /// Cancel the order item.
        /// </summary>
        public async Task CancelAsync()
        {
            await CancelAsync(CancellationToken);
        }

        /// <summary>
        /// Cancel the order item.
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
        /// Cancel the order item.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task CancelAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (ItemNumber == null || OrderId == null)
            {
                return;
            }

            OrderItemId id = new OrderItemId((int)OrderId, (int)ItemNumber);

            IOrderItemCancellationService orderItemCancellationService = serviceProvider.GetRequiredService<IOrderItemCancellationService>();
            await orderItemCancellationService.CancelAsync(id, cancellationToken);

            IOrderItemService orderItemService = serviceProvider.GetRequiredService<IOrderItemService>();
            Item = await orderItemService.GetByIdAsync(id, cancellationToken);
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
            if (status.HasFlag(Data.Models.Enums.OrderStatus.Canceled))
            {
                return "text-secondary";
            }

            if (status.HasFlag(Data.Models.Enums.OrderStatus.Insufficient))
            {
                return "text-danger";
            }

            if (status.HasFlag(Data.Models.Enums.OrderStatus.Allocated))
            {
                return "text-success";
            }

            if (status.HasFlag(Data.Models.Enums.OrderStatus.Delivered))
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
            if (status.HasFlag(Data.Models.Enums.OrderStatus.Canceled))
            {
                return Resources.Strings.Canceled;
            }

            if (status.HasFlag(Data.Models.Enums.OrderStatus.Insufficient))
            {
                return Resources.Strings.Insufficient;
            }

            if (status.HasFlag(Data.Models.Enums.OrderStatus.Allocated))
            {
                return Resources.Strings.Allocated;
            }

            if (status.HasFlag(Data.Models.Enums.OrderStatus.Delivered))
            {
                return Resources.Strings.Delivered;
            }

            return Resources.Strings.Created;
        }

        /// <summary>
        /// Update the values.
        /// </summary>
        /// <param name="item">Order item.</param>
        private void Update(OrderItem? item)
        {
            OrderId = item?.OrderId;

            if (!IsModified(() => CreatedOn))
            {
                _createdOn = item?.CreatedOn;
                StateHasChanged();
            }

            if (!IsModified(() => ItemNumber))
            {
                _itemNumber = item?.ItemNumber;
                StateHasChanged();
            }

            if (!IsModified(() => MaterialId))
            {
                _materialId = item?.MaterialId;
                StateHasChanged();
            }

            if (!IsModified(() => Quantity))
            {
                _quantity = item?.Quantity;
                StateHasChanged();
            }

            if (!IsModified(() => Status))
            {
                _status = item?.Status;
                StateHasChanged();
            }
        }
    }
}
