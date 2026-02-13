using System.ComponentModel.DataAnnotations;
using BestStoreApi.Models;
using System.Reflection;

namespace BestStoreApi.CustomeValidators
{
    public class InvoicePriceValidator : ValidationAttribute
    {
        public string DefaultErrorMessage { get; set; } =
            "Invoice Price should be equal to the total cost of all products (i.e. {0}) in the order items.";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            // Get Type of the object validating (Order)
            Type objectType = validationContext.ObjectType;

            // Get "OrderItems" property through Reflection
            PropertyInfo? orderItemsProp = objectType.GetProperty(nameof(Order.OrderItems));

            if (orderItemsProp == null)
            {
                return new ValidationResult("OrderItems property not found.");
            }

            // Get actual value from instance (Order instance)
            object? orderItemsValue = orderItemsProp.GetValue(validationContext.ObjectInstance);

            if (orderItemsValue == null)
            {
                return new ValidationResult("Order does not contain any items.");
            }

            // Convert ICollection<OrderItem> using reflection-safe enumeration
            IEnumerable<object> items = (orderItemsValue as IEnumerable<object>)!;

            decimal totalPrice = 0;

            foreach (var item in items)
            {
                Type itemType = item.GetType();

                PropertyInfo? unitPriceProp = itemType.GetProperty(nameof(OrderItem.UnitPrice));
                PropertyInfo? quantityProp = itemType.GetProperty(nameof(OrderItem.Quantity));

                if (unitPriceProp != null && quantityProp != null)
                {
                    decimal unitPrice = (decimal)(unitPriceProp.GetValue(item) ?? 0);
                    int quantity = (int)(quantityProp.GetValue(item) ?? 0);

                    totalPrice += unitPrice * quantity;
                }
            }

            decimal invoicePrice = (decimal)value;

            if (totalPrice == 0)
            {
                return new ValidationResult("No ordered items found.", new string[] { validationContext.MemberName! });
            }

            if (invoicePrice != totalPrice)
            {
                return new ValidationResult(
                    string.Format(ErrorMessage ?? DefaultErrorMessage, totalPrice),
                    new string[] { validationContext.MemberName! }
                );
            }

            return ValidationResult.Success;
        }
    }
}
