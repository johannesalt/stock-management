using Microsoft.AspNetCore.Components.Forms;
using System.Linq.Expressions;

namespace StockManagement.Components
{
    public abstract class Editor : BaseComponent
    {
        /// <summary>
        /// Current editor context.
        /// </summary>
        private readonly EditContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="Editor" /> class.
        /// </summary>
        /// <param name="serviceProvider">Used to retrieve service objects from dependency injection.</param>
        protected Editor(IServiceProvider serviceProvider)
        {
            _context = new EditContext(this);
            _context.EnableDataAnnotationsValidation(serviceProvider);
            _context.SetFieldCssClassProvider(new BootstrapFieldCssClassProvider());
        }

        /// <summary>
        /// Gets the current editor context.
        /// </summary>
        public EditContext Context => _context;

        /// <summary>
        /// Gets the css classes of the specified field.
        /// </summary>
        /// <typeparam name="T">Type of the field.</typeparam>
        /// <param name="fieldExpression">An expression that identifies an object member.</param>
        /// <returns>CSS classes.</returns>
        public string GetFieldCssClass<T>(Expression<Func<T>> fieldExpression)
        {
            FieldIdentifier field = FieldIdentifier.Create(fieldExpression);
            return _context.FieldCssClass(field);
        }

        /// <summary>
        /// Returns the validation messages for the field.
        /// </summary>
        /// <typeparam name="T">Type of field.</typeparam>
        /// <param name="fieldExpression">An expression that identifies an object member.</param>
        /// <returns>Validation messages for the field.</returns>
        public IEnumerable<string> GetValidationMessages<T>(Expression<Func<T>> fieldExpression)
        {
            FieldIdentifier field = FieldIdentifier.Create(fieldExpression);
            return Context.GetValidationMessages(field);
        }

        /// <summary>
        /// Returns true if any field has been modified.
        /// </summary>
        /// <returns>True if any field has been modified.</returns>
        public bool IsModified()
        {
            return _context.IsModified();
        }

        /// <summary>
        /// Returns true if the field was modified by the user.
        /// </summary>
        /// <typeparam name="T">Type of field.</typeparam>
        /// <param name="fieldExpression">An expression that identifies an object member.</param>
        /// <returns>True if the field was modified by the user; otherwise false.</returns>
        protected bool IsModified<T>(Expression<Func<T>> fieldExpression)
        {
            FieldIdentifier field = FieldIdentifier.Create(fieldExpression);
            return Context.IsModified(field);
        }

        /// <summary>
        /// Clears any modification flag of the specified field.
        /// </summary>
        /// <typeparam name="T">Type of the field.</typeparam>
        /// <param name="fieldExpression">An expression that identifies an object member.</param>
        protected void MarkAsUnmodified<T>(Expression<Func<T>> fieldExpression)
        {
            FieldIdentifier field = FieldIdentifier.Create(fieldExpression);
            _context.MarkAsUnmodified(field);
        }

        /// <summary>
        /// Signals that the value for the specified field has changed.
        /// </summary>
        /// <typeparam name="T">Type of field.</typeparam>
        /// <param name="fieldExpression">An expression that identifies an object member.</param>
        protected void NotifyFieldChanged<T>(Expression<Func<T>> fieldExpression)
        {
            FieldIdentifier field = FieldIdentifier.Create(fieldExpression);
            _context.NotifyFieldChanged(field);
            _context.NotifyValidationStateChanged();

            StateHasChanged();
        }
    }
}
