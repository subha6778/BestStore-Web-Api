using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BestStoreApi.CustomeValidators;

using Microsoft.EntityFrameworkCore;

namespace BestStoreApi.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }

        public Guid? OrderId { get; set; }

        public Guid? ProductId { get; set; }

        public int Quantity { get; set; }

        [Precision(16, 2)]
        public decimal UnitPrice { get; set; }

        // navigation properties
        [ForeignKey("OrderId")]
        public  virtual Order? Order { get; set; }

        [ForeignKey("ProductId")]
        public  virtual Product? Product { get; set; } 
    }
}
