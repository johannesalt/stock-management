using Microsoft.AspNetCore.Components;
using StockManagement.Data.Models;
using StockManagement.Services.Customers;
using System.ComponentModel.DataAnnotations;

namespace StockManagement.Components.Components
{
    public partial class CustomerRow : Editor
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// The Id of the customer.
        /// </summary>
        private int? _id;

        /// <summary>
        /// The name of the customer.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerRow" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public CustomerRow(IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory) : base(serviceProvider)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the row is currently in edit mode.
        /// </summary>
        public bool EditMode { get; set; }

        /// <summary>
        /// Gets or sets the Id of the customer.
        /// </summary>
        [Required]
        public int? Id
        {
            get => _id;
            set
            {
                if (Id == value)
                {
                    return;
                }

                _id = value;
                NotifyFieldChanged(() => Id);
            }
        }

        /// <summary>
        /// Sets the customer.
        /// </summary>
        [Parameter]
        public Customer? Customer
        {
            set
            {
                Update(value);
            }
        }

        /// <summary>
        /// Gets or sets the name of the customer.
        /// </summary>
        [Required]
        [StringLength(256)]
        public string? Name
        {
            get => _name;
            set
            {
                if (Name == value)
                {
                    return;
                }

                _name = value;
                NotifyFieldChanged(() => Name);
            }
        }

        /// <summary>
        /// Discard the changes.
        /// </summary>
        public async Task DiscardAsync()
        {
            EditMode = false;

            MarkAsUnmodified(() => Id);
            MarkAsUnmodified(() => Name);

            await ReloadAsync();
        }

        /// <summary>
        /// Edit the customer.
        /// </summary>
        public void Edit()
        {
            EditMode = true;
        }

        /// <summary>
        /// Returns true if all fields are valid.
        /// </summary>
        /// <returns>True if vall fields are valid.</returns>
        public bool IsValid()
        {
            return
                Context.IsValid(Context.Field(nameof(Id))) &&
                Context.IsValid(Context.Field(nameof(Name)));
        }

        /// <summary>
        /// Reload the customer.
        /// </summary>
        public async Task ReloadAsync()
        {
            await ReloadAsync(CancellationToken);
        }

        /// <summary>
        /// Reload the customer.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ReloadAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Reload the customer.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Id == null)
            {
                return;
            }

            ICustomerService service = serviceProvider.GetRequiredService<ICustomerService>();

            Customer? customer = await service.GetByIdAsync((int)Id, cancellationToken);
            Update(customer);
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
            if (Id == null)
            {
                return;
            }

            if (!Context.Validate())
            {
                return;
            }

            Customer customer = new Customer
            {
                Id = Id!.Value,
                Name = Name
            };

            ICustomerService service = serviceProvider.GetRequiredService<ICustomerService>();
            await service.UpdateAsync(customer);

            EditMode = false;

            MarkAsUnmodified(() => Id);
            MarkAsUnmodified(() => Name);
        }

        /// <summary>
        /// Update the values.
        /// </summary>
        /// <param name="customer">The customer.</param>
        private void Update(Customer? customer)
        {
            Id = customer?.Id;

            if (!IsModified(() => Name))
            {
                _name = customer?.Name;
                StateHasChanged();
            }
        }
    }
}
