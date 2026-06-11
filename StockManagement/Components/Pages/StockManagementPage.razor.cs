using StockManagement.Data.Models;
using StockManagement.Services.Materials;
using StockManagement.Services.StockKeepingUnits;

namespace StockManagement.Components.Pages
{
    public partial class StockManagementPage : BaseComponent
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnit" /> class.
        /// </summary>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public StockManagementPage(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets the materials.
        /// </summary>
        public Dictionary<int, Material> Materials { get; } = new Dictionary<int, Material>();

        /// <summary>
        /// Gets the stock keeping units.
        /// </summary>
        public List<StockKeepingUnit> StockKeepingUnits { get; } = new List<StockKeepingUnit>();

        /// <inheritdoc />
        protected override async Task OnInitializedAsync()
        {
            await ReloadStockKeepingUnitsAsync();
            await ReloadMaterialsAsync();
            EnableAutoReload();
        }

        /// <summary>
        /// Adds a new stock keeping unit.
        /// </summary>
        public async Task AddAsync()
        {
            await AddAsync(CancellationToken);
        }

        /// <summary>
        /// Adds a new stock keeping unit.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task AddAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await AddAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Adds a new stock keeping unit.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task AddAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            StockKeepingUnit stockKeepingUnit = new StockKeepingUnit
            {
                AvailableQuantity = 0,
                Locked = false,
                MaterialId = null,
                Quantity = 0
            };

            IStockKeepingUnitService service = serviceProvider.GetRequiredService<IStockKeepingUnitService>();
            await service.AddAsync(stockKeepingUnit);
            await ReloadStockKeepingUnitsAsync();
        }

        /// <summary>
        /// Reload the materials.
        /// </summary>
        public async Task ReloadMaterialsAsync()
        {
            await ReloadMaterialsAsync(CancellationToken);
        }

        /// <summary>
        /// Reload the materials.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadMaterialsAsync(CancellationToken cancellationToken)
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
        public async Task ReloadMaterialsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            IMaterialService service = serviceProvider.GetRequiredService<IMaterialService>();

            List<Material> materials = await service.GetAllAsync(cancellationToken);
            Materials.Clear();

            foreach (Material material in materials)
            {
                Materials.Add(material.Id, material);
            }

            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Reload the stock keeping units.
        /// </summary>
        public async Task ReloadStockKeepingUnitsAsync()
        {
            await ReloadStockKeepingUnitsAsync(CancellationToken);
        }

        /// <summary>
        /// Reload the stock keeping units.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadStockKeepingUnitsAsync(CancellationToken cancellationToken)
        {
            using (IServiceScope scope = _serviceScopeFactory.CreateScope())
            {
                await ReloadStockKeepingUnitsAsync(scope.ServiceProvider, cancellationToken);
            }
        }

        /// <summary>
        /// Reload the stock keeping units.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadStockKeepingUnitsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            IStockKeepingUnitService service = serviceProvider.GetRequiredService<IStockKeepingUnitService>();

            List<StockKeepingUnit> stockKeepingUnits = await service.GetAllAsync(cancellationToken);
            StockKeepingUnits.Clear();
            StockKeepingUnits.AddRange(stockKeepingUnits);

            await InvokeAsync(StateHasChanged);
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
                await ReloadMaterialsAsync(cancellationToken);
                await ReloadStockKeepingUnitsAsync(cancellationToken);
            }
        }
    }
}
