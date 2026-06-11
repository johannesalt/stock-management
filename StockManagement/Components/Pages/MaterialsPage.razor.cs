using StockManagement.Services.Materials;

namespace StockManagement.Components.Pages
{
    public partial class MaterialsPage : BaseComponent
    {
        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPage" /> class.
        /// </summary>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public MaterialsPage(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets the materials.
        /// </summary>
        public List<Data.Models.Material> Materials { get; } = new List<Data.Models.Material>();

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
        }

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        /// <param name="page">Page number.</param>
        /// <returns>A task object representing the operation.</returns>
        public async Task GoToPageAsync(int page)
        {
            await GoToPageAsync(page, default);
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
                IMaterialService service = scope.ServiceProvider.GetRequiredService<IMaterialService>();

                Page = page;
                Pages = await GetPagesAsync(service, cancellationToken);

                List<Data.Models.Material> materials = await GetAllAsync(service, cancellationToken);
                Materials.Clear();
                Materials.AddRange(materials);

                await InvokeAsync(StateHasChanged);
            }
        }

        /// <summary>
        /// Reload the materials.
        /// </summary>
        public async Task ReloadAsync()
        {
            await ReloadAsync(CancellationToken);
        }

        /// <summary>
        /// Reload the materials.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        public async Task ReloadAsync(CancellationToken cancellationToken)
        {
            await GoToPageAsync(Page);
        }

        /// <summary>
        /// Gets all materials.
        /// </summary>
        /// <param name="service">Used to get the materials.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The materials.</returns>
        private async Task<List<Data.Models.Material>> GetAllAsync(IMaterialService service, CancellationToken cancellationToken)
        {
            int page = Math.Max(1, Page);
            return await service.GetAllAsync(page, PageSize, cancellationToken);
        }

        /// <summary>
        /// Gets the number of pages.
        /// </summary>
        /// <param name="service">Used to get the number of items.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Number of pages.</returns>
        private async Task<int> GetPagesAsync(IMaterialService service, CancellationToken cancellationToken)
        {
            double totalCount = await service.CountAsync();
            return (int)Math.Ceiling(totalCount / PageSize);
        }
    }
}
