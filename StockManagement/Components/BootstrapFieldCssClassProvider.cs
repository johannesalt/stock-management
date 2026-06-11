using Microsoft.AspNetCore.Components.Forms;

namespace StockManagement.Components
{
    public class BootstrapFieldCssClassProvider : FieldCssClassProvider
    {
        /// <inheritdoc />
        public override string GetFieldCssClass(EditContext editContext, in FieldIdentifier fieldIdentifier)
        {
            if (editContext.IsModified(fieldIdentifier))
            {
                return editContext.IsValid(fieldIdentifier) ? "is-valid" : "is-invalid";
            }

            return string.Empty;
        }
    }
}
