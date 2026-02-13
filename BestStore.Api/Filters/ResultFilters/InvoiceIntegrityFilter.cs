using System.Reflection;
using BestStoreApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BestStoreApi.Filters.ResultFilters
{
    public class InvoiceIntegrityFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ObjectResult result && result.Value != null)
            {
                ProcessResult(result.Value);
            }
        }

        public void OnResultExecuted(ResultExecutedContext context) { }

        private void ProcessResult(object value)
        {
            // Case 1: Single order
            if (value is Order order)
            {
                FixInvoice(order);
                return;
            }

            // Case 2: List of orders
            if (value is IEnumerable<Order> orders)
            {
                foreach (var o in orders)
                    FixInvoice(o);
                return;
            }

            // Case 3: Wrapped response (like GetOrders)
            PropertyInfo? ordersProp = value.GetType().GetProperty("Orders");

            if (ordersProp != null)
            {
                var ordersValue = ordersProp.GetValue(value);

                if (ordersValue is IEnumerable<Order> wrappedOrders)
                {
                    foreach (var o in wrappedOrders)
                        FixInvoice(o);
                }
            }
        }

        private void FixInvoice(Order order)
        {
            if (order.OrderItems == null || order.OrderItems.Count == 0)
                return;

            decimal correctTotal = 0;

            foreach (var item in order.OrderItems)
            {
                correctTotal += item.UnitPrice * item.Quantity;
            }

            if (order.InvoicePrice != correctTotal)
            {
                order.InvoicePrice = correctTotal; // fix response
            }
        }
    }
}
