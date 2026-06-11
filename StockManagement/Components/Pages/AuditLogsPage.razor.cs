using Microsoft.JSInterop;
using StockManagement.Data.Models;
using StockManagement.Services.AuditLogs;

namespace StockManagement.Components.Pages
{
    public partial class AuditLogsPage : BaseComponent
    {
        /// <summary>
        /// Javascript runtime.
        /// </summary>
        private readonly IJSRuntime _javascriptRuntime;

        /// <summary>
        /// Used to create a new service scope.
        /// </summary>
        private readonly IServiceScopeFactory _serviceScopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogsPage" /> class.
        /// </summary>
        /// <param name="javascriptRuntime">Javascript runtime.</param>
        /// <param name="serviceScopeFactory">Used to create a new service scope.</param>
        public AuditLogsPage(IJSRuntime javascriptRuntime, IServiceScopeFactory serviceScopeFactory)
        {
            _javascriptRuntime = javascriptRuntime;
            _serviceScopeFactory = serviceScopeFactory;
        }

        /// <summary>
        /// Gets the audit logs.
        /// </summary>
        public List<AuditLog> AuditLogs { get; } = new List<AuditLog>();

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
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await _javascriptRuntime.InvokeVoidAsync("Prism.highlightAll");
        }

        /// <inheritdoc />
        protected override async Task OnInitializedAsync()
        {
            await GoToPageAsync(1);
            EnableAutoReload();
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
                await GoToPageAsync(Page, cancellationToken);
            }
        }

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        /// <param name="page">Page number.</param>
        /// <returns>A task object representing the operation.</returns>
        public async Task GoToPageAsync(int page)
        {
            CancellationToken ct = CancellationToken;
            await GoToPageAsync(page, ct);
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
                IAuditLogService service = scope.ServiceProvider.GetRequiredService<IAuditLogService>();

                Page = page;
                Pages = await GetPagesAsync(service, cancellationToken);

                List<AuditLog> auditLogs = await GetAllAsync(service, cancellationToken);
                AuditLogs.Clear();
                AuditLogs.AddRange(auditLogs);
            }
        }

        /// <summary>
        /// Gets all audit logs.
        /// </summary>
        /// <param name="service">Used to get the audit logs.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The materials.</returns>
        private async Task<List<AuditLog>> GetAllAsync(IAuditLogService service, CancellationToken cancellationToken)
        {
            int page = Math.Max(1, Page);
            return await service.GetAllAsync(page, PageSize, cancellationToken);
        }

        /// <summary>
        /// Gets the number of pages.
        /// </summary>
        /// <param name="service">Used to get the total number of audit logs.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Number of pages.</returns>
        private async Task<int> GetPagesAsync(IAuditLogService service, CancellationToken cancellationToken)
        {
            double totalCount = await service.CountAsync();
            return (int)Math.Ceiling(totalCount / PageSize);
        }
    }
}
