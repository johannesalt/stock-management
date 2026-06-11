using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Primitives;
using System.Collections.Concurrent;

namespace StockManagement.Services.Orders
{
    public class ImportOrdersFromJsonFileBackgroundService : BackgroundService
    {
        /// <summary>
        /// Used to get the files to process.
        /// </summary>
        private readonly IFileProvider _fileProvider;

        /// <summary>
        /// Used to retrieve services.
        /// </summary>
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Files to process.
        /// </summary>
        private readonly ConcurrentQueue<IFileInfo> _files = new ConcurrentQueue<IFileInfo>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportOrdersFromJsonFileBackgroundService" /> class.
        /// </summary>
        /// <param name="fileProvider">Used to get the files to process.</param>
        /// <param name="serviceProvider">Used to retrieve services.</param>
        public ImportOrdersFromJsonFileBackgroundService(IFileProvider fileProvider, IServiceProvider serviceProvider)
        {
            _fileProvider = fileProvider;
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            AddFilesToQueue(cancellationToken);
            await ImportAsync(cancellationToken);
        }

        /// <summary>
        /// Adds the files to the queue.
        /// </summary>
        /// <param name="provider">The file provider.</param>
        private void AddFilesToQueue(CancellationToken cancellationToken)
        {
            AddFilesToQueue("orders", cancellationToken);
        }

        /// <summary>
        /// Adds the files to the queue.
        /// </summary>
        /// <param name="provider">The file provider.</param>
        /// <param name="subpath">The relative path that identifies the directory.</param>
        private void AddFilesToQueue(string subpath, CancellationToken cancellationToken)
        {
            foreach (IFileInfo file in _fileProvider.GetDirectoryContents(subpath))
            {
                if (!_files.Contains(file))
                {
                    _files.Enqueue(file);
                }
            }

            IChangeToken changeToken = _fileProvider.Watch(subpath);
            IDisposable callback = changeToken.RegisterChangeCallback(_ => AddFilesToQueue(subpath, cancellationToken), null);
            cancellationToken.Register(callback.Dispose);
        }

        /// <summary>
        /// Import the orders.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ImportAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (!_files.TryDequeue(out IFileInfo? file))
                {
                    await Task.Delay(TimeSpan.FromSeconds(30));
                }

                await ImportAsync(file, cancellationToken);
            }
        }

        /// <summary>
        /// Import the orders from file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ImportAsync(IFileInfo? file, CancellationToken cancellationToken)
        {
            if (file == null)
            {
                return;
            }

            if (file.IsDirectory)
            {
                return;
            }

            if (!file.Exists)
            {
                return;
            }

            if (string.Equals(file.Name, "schema.json", StringComparison.InvariantCultureIgnoreCase))
            {
                return;
            }

            if (!string.Equals(Path.GetExtension(file.Name), ".json", StringComparison.InvariantCultureIgnoreCase))
            {
                return;
            }

            using (var scope = _serviceProvider.CreateScope())
            {
                IImportOrdersFromJsonFileService service = scope.ServiceProvider.GetRequiredService<IImportOrdersFromJsonFileService>();
                await service.ImportAsync(file, cancellationToken);
            }
        }
    }
}