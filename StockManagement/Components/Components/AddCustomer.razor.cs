using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using StockManagement.Data.Models;
using StockManagement.Services.Customers;
using System.ComponentModel.DataAnnotations;

namespace StockManagement.Components.Components
{
    public partial class AddCustomer : Editor
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// The name of the customer.
        /// </summary>
        private string? _name;

        /// <summary>
        /// The validation message store.
        /// </summary>
        private readonly ValidationMessageStore _validationMessageStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCustomer" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public AddCustomer(IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory) : base(serviceProvider)
        {
            _serviceScopeFactory = serviceScopeFactory;

            Context.OnFieldChanged += FieldChanged;
            Context.OnValidationRequested += ValidationRequested;

            _validationMessageStore = new ValidationMessageStore(Context);
        }

        /// <summary>
        /// Occurs when an customer was added.
        /// </summary>
        [Parameter]
        public EventCallback Added { get; set; }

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
        public void Discard()
        {
            MarkAsUnmodified(() => Name);
            _name = null;
        }

        /// <summary>
        /// Returns true if all fields are valid.
        /// </summary>
        /// <returns>True if vall fields are valid.</returns>
        public bool IsValid()
        {
            return Context.IsValid(Context.Field(nameof(Name)));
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

            Customer customer = new Customer { Name = Name };

            ICustomerService service = serviceProvider.GetRequiredService<ICustomerService>();
            await service.AddAsync(customer);

            Discard();

            await Added.InvokeAsync();
        }

        /// <summary>
        /// Validate the item number on change.
        /// </summary>
        /// <param name="sender">Object sender.</param>
        /// <param name="e">Event args.</param>
        private async void FieldChanged(object? sender, FieldChangedEventArgs e)
        {
            if (e.FieldIdentifier.FieldName == nameof(Name))
            {
                await ValidateNameAsync();
            }
        }

        /// <summary>
        /// Validate the name.
        /// </summary>
        private async Task ValidateNameAsync()
        {
            await ValidateNameAsync(CancellationToken);
        }

        /// <summary>
        /// Validate the name.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ValidateNameAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ValidateNameAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Validate the name.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task ValidateNameAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Name == null)
            {
                return;
            }

            _validationMessageStore.Clear(() => Name);

            ICustomerService service = serviceProvider.GetRequiredService<ICustomerService>();
            Customer? customer = await service.GetByNameAsync(Name, cancellationToken);
            if (customer != null)
            {
                _validationMessageStore.Add(() => Name, Resources.Strings.ItemWithSameNameAlreadyExists);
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
            await ValidateNameAsync();
        }
    }
}