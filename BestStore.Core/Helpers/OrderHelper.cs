using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

namespace Services.Helpers
{
    public class OrderHelper
    {
        public static decimal ShippingFee { get; } = 5;

        public static Dictionary<string, string> PaymentMethods { get; } = new()
        {
            { "Cash", "Cash on Delivery" },
            { "Paypal", "Paypal" },
            { "Credit Card", "Credit Card" }
        };
        public static List<string> PaymentStatuses { get; } = new()
        {
            "Pending", "Accepted", "Canceled"
        };
        public static List<string> OrderStatuses { get; } = new()
        {
            "Created", "Accepted", "Canceled", "Shipped", "Delivered", "Returned"
        };
        public static Dictionary<Guid, int> GetProductDictionary(string productIdentifiers)
        {
            var productDictionary = new Dictionary<Guid, int>();

            if (productIdentifiers.Length > 0)
            {
                string[] productIdArray = productIdentifiers.Split('*');
                foreach (var productId in productIdArray)
                {
                    try
                    {
                        Guid id = Guid.Parse(productId);

                        if (productDictionary.ContainsKey(id))
                        {
                            productDictionary[id] += 1;
                        }
                        else
                        {
                            productDictionary.Add(id, 1);
                        }
                    }
                    catch (Exception) { }
                }
            }


            return productDictionary;
        }
        public static void FixInvoiceIfTampered(Order order)
        {
            decimal correctTotal = order.OrderItems
                .Sum(i => i.UnitPrice * i.Quantity);

            if (order.InvoicePrice != correctTotal)
            {
                order.InvoicePrice = correctTotal;
            }
        }

    }
}
