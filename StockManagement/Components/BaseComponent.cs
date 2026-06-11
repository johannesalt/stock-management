using Microsoft.AspNetCore.Components;

namespace StockManagement.Components
{
    public abstract class BaseComponent : ComponentBase, IDisposable
    {
        /// <summary>
        /// Used to graceful stop the tasks.
        /// </summary>
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        /// <summary>
        /// Gets the cancellation token.
        /// </summary>
        public CancellationToken CancellationToken => _cancellationTokenSource.Token;

        /// <inheritdoc />
        public virtual void Dispose()
        {
            _cancellationTokenSource.Cancel();
        }
    }
}
