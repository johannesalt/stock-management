using Microsoft.Extensions.FileProviders;

namespace StockManagement.Services.Orders
{
    public interface IImportOrdersFromJsonFileService
    {
        /// <summary>
        /// Import the orders from specified file.
        /// </summary>
        /// <param name="file">The file to import from.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A value indicating whether the import was successful or not..</returns>
        Task<bool> ImportAsync(IFileInfo file, CancellationToken cancellationToken);
    }
}