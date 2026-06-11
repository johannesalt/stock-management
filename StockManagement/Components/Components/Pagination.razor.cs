using Microsoft.AspNetCore.Components;

namespace StockManagement.Components.Components
{
    public partial class Pagination
    {
        /// <summary>
        /// Go to the specified page.
        /// </summary>
        [Parameter]
        public EventCallback<int> GoToPage { get; set; }

        /// <summary>
        /// Gets the displayed pages.
        /// </summary>
        public List<int?> Displayed
        {
            get
            {
                List<int?> pages = new List<int?>();

                int start = Math.Max(1, Page - 5);
                if (start > 2)
                {
                    pages.Add(1);
                    pages.Add(null);
                }

                int end = Math.Min(Pages, Page + 5);
                for (int i = start; i <= end; i++)
                {
                    pages.Add(i);
                }

                if (end < (Pages - 1))
                {
                    pages.Add(null);
                    pages.Add(Pages);
                }

                return pages;
            }
        }

        /// <summary>
        /// Gets or sets the current page number.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the number of pages.
        /// </summary>
        [Parameter]
        public int Pages { get; set; } = 0;

        /// <summary>
        /// Gets the number of items to display per page.
        /// </summary>
        public int PageSize { get; } = 25;

        /// <summary>
        /// Go to the specified page.
        /// </summary>
        public async Task GoToPageAsync(int? page)
        {
            if (page == null)
            {
                return;
            }

            Page = (int)page;
            await GoToPage.InvokeAsync(Page);
        }
    }
}
