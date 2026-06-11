using Microsoft.AspNetCore.Components;
using StockManagement.Data.Models;
using StockManagement.Services.StockKeepingUnits;
using System.ComponentModel.DataAnnotations;

namespace StockManagement.Components.Components
{
    public partial class StockKeepingUnit : Editor
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// Id of the stock keeping unit.
        /// </summary>
        private int? _id;

        /// <summary>
        /// The stock keeping unit.
        /// </summary>
        private Data.Models.StockKeepingUnit? _item;

        /// <summary>
        /// A value indicating whether the stock keeping unit is currently locked.
        /// </summary>
        private bool? _locked;

        /// <summary>
        /// The Id of the material.
        /// </summary>
        private int? _materialId;

        /// <summary>
        /// The quantity.
        /// </summary>
        private decimal? _quantity;

        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnit" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public StockKeepingUnit(IServiceProvider serviceProvider, IServiceScopeFactory serviceScopeFactory) : base(serviceProvider)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets the available quantity.
        /// </summary>
        public decimal? Available => Item?.AvailableQuantity;

        /// <summary>
        /// Gets the available quantity in percent.
        /// </summary>
        public decimal AvailableInPercent
        {
            get
            {
                if (Quantity == null || Quantity == 0)
                {
                    return 0;
                }

                decimal available = Available.GetValueOrDefault(0);
                decimal quantity = Quantity.Value;
                return (available / quantity) * 100;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the stock keeping unit is in edit mode or not.
        /// </summary>
        public bool EditMode { get; set; }

        /// <summary>
        /// Gets or sets the Id of the stock keeping unit.
        /// </summary>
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
        /// Gets or sets a value indicating whether the stock keeping unit is currently locked.
        /// </summary>
        public bool Locked
        {
            get => _locked ?? false;
            set
            {
                if (Locked == value)
                {
                    return;
                }

                _locked = value;
                NotifyFieldChanged(() => Locked);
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
        /// Gets or sets the quantity.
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
        /// Gets or sets the stock keeping unit.
        /// </summary>
        [Parameter]
        public Data.Models.StockKeepingUnit? Item
        {
            get => _item;
            set
            {
                if (Item == value)
                {
                    return;
                }

                _item = value;
                Update(value);
                StateHasChanged();
            }
        }

        /// <summary>
        /// Gets the materials.
        /// </summary>
        [Parameter]
        public Dictionary<int, Material> Materials { get; set; } = new Dictionary<int, Material>();

        /// <summary>
        /// Edit the stock keeping unit.
        /// </summary>
        public void Edit()
        {
            if (Id == null)
            {
                return;
            }

            EditMode = true;
        }

        /// <summary>
        /// Gets the material name.
        /// </summary>
        /// <param name="materialId">Material Id.</param>
        /// <returns>The material name.</returns>
        public string? GetMaterialName(int? materialId)
        {
            if (materialId == null)
            {
                return null;
            }

            Material? material = Materials.GetValueOrDefault((int)materialId);
            return material?.Name;
        }

        /// <summary>
        /// Discard the changes.
        /// </summary>
        public async Task DiscardAsync()
        {
            await DiscardAsync(CancellationToken);
        }

        /// <summary>
        /// Discard the changes.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task DiscardAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await DiscardAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Discard the changes.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task DiscardAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Id == null)
            {
                return;
            }

            MarkAsUnmodified(() => Available);
            MarkAsUnmodified(() => Id);
            MarkAsUnmodified(() => Locked);
            MarkAsUnmodified(() => MaterialId);
            MarkAsUnmodified(() => Quantity);

            await ReloadAsync(serviceProvider, cancellationToken);

            EditMode = false;
        }

        /// <summary>
        /// Returns true if all fields are valid.
        /// </summary>
        /// <returns>True if vall fields are valid.</returns>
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
            if (Id == null)
            {
                return;
            }

            if (Item == null)
            {
                return;
            }

            if (!Context.Validate())
            {
                return;
            }

            decimal quantity = Quantity!.Value;
            Data.Models.StockKeepingUnit stockKeepingUnit = new Data.Models.StockKeepingUnit
            {
                Id = Id!.Value,
                Locked = Locked,
                MaterialId = Item.MaterialId ?? MaterialId,
                Quantity = quantity,
            };

            IStockKeepingUnitService service = serviceProvider.GetRequiredService<IStockKeepingUnitService>();
            await service.UpdateAsync(stockKeepingUnit, cancellationToken);

            await DiscardAsync(serviceProvider, cancellationToken);
        }

        /// <summary>
        /// Reload the stock keeping unit.
        /// </summary>
        public async Task ReloadAsync()
        {
            await ReloadAsync(CancellationToken);
        }

        /// <summary>
        /// Reload the stock keeping unit..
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
        /// Reload the stock keeping unit.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            if (Id == null)
            {
                return;
            }

            IStockKeepingUnitService service = serviceProvider.GetRequiredService<IStockKeepingUnitService>();

            Data.Models.StockKeepingUnit? stockKeepingUnit = await service.GetByIdAsync((int)Id, cancellationToken);
            await InvokeAsync(() =>
            {
                Item = stockKeepingUnit;
            });
        }

        /// <summary>
        /// Update the values.
        /// </summary>
        /// <param name="stockKeepingUnit">The stock keeping unit.</param>
        private void Update(Data.Models.StockKeepingUnit? stockKeepingUnit)
        {
            _id = stockKeepingUnit?.Id;

            if (!IsModified(() => Locked))
            {
                _locked = stockKeepingUnit?.Locked;
            }

            if (!IsModified(() => MaterialId))
            {
                _materialId = stockKeepingUnit?.MaterialId;
            }

            if (!IsModified(() => Quantity))
            {
                _quantity = stockKeepingUnit?.Quantity;
            }
        }
    }
}
