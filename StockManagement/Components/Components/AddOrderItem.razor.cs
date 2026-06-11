using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using StockManagement.Data.Models;
using StockManagement.Services.OrderItems;
using System.ComponentModel.DataAnnotations;

namespace StockManagement.Components.Components
{
    public partial class AddOrderItem : Editor
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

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
        /// The validation message store.
        /// </summary>
        private readonly ValidationMessageStore _validationMessageStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOrderItem" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public AddOrderItem(IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory) : base(serviceProvider)
        {
            _serviceScopeFactory = serviceScopeFactory;

            Context.OnFieldChanged += FieldChanged;
            Context.OnValidationRequested += ValidationRequested;

            _validationMessageStore = new ValidationMessageStore(Context);
        }

        /// <summary>
        /// Occurs when an order item was added.
        /// </summary>
        [Parameter]
        public EventCallback Added { get; set; }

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
                NotifyFieldChanged(() => ItemNumber);
            }
        }

        /// <summary>
        /// Gets the materials.
        /// </summary>
        [Parameter]
        public List<Material> Materials { get; set; } = new List<Material>();

        /// <summary>
        /// Gets or sets the Id of the order.
        /// </summary>
        [Parameter]
        [Required]
        public int? OrderId { get; set; }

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
        /// Adds the order item.
        /// </summary>
        public async Task AddAsync()
        {
            await AddAsync(CancellationToken);
        }

        /// <summary>
        /// Adds the order item.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task AddAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await AddAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Adds the order item.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task AddAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (!Context.Validate())
            {
                return;
            }

            OrderItem orderItem = new OrderItem
            {
                ItemNumber = ItemNumber!.Value,
                MaterialId = MaterialId!.Value,
                OrderId = OrderId!.Value,
                Quantity = Quantity!.Value,
            };

            IOrderItemService service = serviceProvider.GetRequiredService<IOrderItemService>();
            await service.AddAsync(orderItem, cancellationToken);

            Reset();
            await Added.InvokeAsync();
        }

        /// <summary>
        /// Returns true if all fields are valid.
        /// </summary>
        /// <returns>True if vall fields are valid.</returns>
        public bool IsValid()
        {
            return
                Context.IsValid(Context.Field(nameof(ItemNumber))) &&
                Context.IsValid(Context.Field(nameof(MaterialId))) &&
                Context.IsValid(Context.Field(nameof(OrderId))) &&
                Context.IsValid(Context.Field(nameof(Quantity)));
        }

        /// <summary>
        /// Reset the UI.
        /// </summary>
        public void Reset()
        {
            ItemNumber = null;
            MaterialId = null;
            Quantity = null;

            MarkAsUnmodified(() => ItemNumber);
            MarkAsUnmodified(() => Quantity);
            MarkAsUnmodified(() => ItemNumber);
        }

        /// <summary>
        /// Validate the item number on change.
        /// </summary>
        /// <param name="sender">Object sender.</param>
        /// <param name="e">Event args.</param>
        private async void FieldChanged(object? sender, FieldChangedEventArgs e)
        {
            if (e.FieldIdentifier.FieldName == nameof(ItemNumber))
            {
                await ValidateItemNumberAsync();
            }
        }

        /// <summary>
        /// Validate the item number.
        /// </summary>
        private async Task ValidateItemNumberAsync()
        {
            await ValidateItemNumberAsync(CancellationToken);
        }

        /// <summary>
        /// Validate the item number
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ValidateItemNumberAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ValidateItemNumberAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Validate the item number
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ValidateItemNumberAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (OrderId == null)
            {
                return;
            }

            if (ItemNumber == null)
            {
                return;
            }

            _validationMessageStore.Clear(() => ItemNumber);

            OrderItemId id = new OrderItemId((int)OrderId, (int)ItemNumber);

            IOrderItemService service = serviceProvider.GetRequiredService<IOrderItemService>();
            OrderItem? orderItem = await service.GetByIdAsync(id, cancellationToken);
            if (orderItem != null)
            {
                _validationMessageStore.Add(() => ItemNumber, Resources.Strings.OrderHasAlreadyAnItemWithNumber);
                Context.NotifyValidationStateChanged();
            }
        }

        /// <summary>
        /// Validate the item number.
        /// </summary>
        /// <param name="sender">Object sender.</param>
        /// <param name="e">Event args.</param>
        private async void ValidationRequested(object? sender, ValidationRequestedEventArgs e)
        {
            await ValidateItemNumberAsync();
        }
    }
}
