using Microsoft.AspNetCore.Components;
using StockManagement.Resources;

namespace StockManagement.Components.Pages
{
    public partial class Home
    {
        /// <summary>
        /// Navigation manager.
        /// </summary>
        private readonly NavigationManager _navigationManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="Home"/> class.
        /// </summary>
        /// <param name="navigationManager">Navigation manager.</param>
        public Home(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
        }

        /// <summary>
        /// Navigate to the audit logs.
        /// </summary>
        public void NavigateToLogs()
        {
            _navigationManager.NavigateTo(URLs.AuditLogs);
        }

        /// <summary>
        /// Navigate to the customers.
        /// </summary>
        public void NavigateToCustomers()
        {
            _navigationManager.NavigateTo(URLs.Customers);
        }

        /// <summary>
        /// Navigate to the orders.
        /// </summary>
        public void NavigateToOrders()
        {
            _navigationManager.NavigateTo(URLs.Orders);
        }

        /// <summary>
        /// Navigate to the materials.
        /// </summary>
        public void NavigateToMaterials()
        {
            _navigationManager.NavigateTo(URLs.Materials);
        }

        /// <summary>
        /// Navigate to stock management.
        /// </summary>
        public void NavigateToStockManagement()
        {
            _navigationManager.NavigateTo(URLs.StockManagement);
        }
    }
}
