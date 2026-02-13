using BestStoreApi.CustomeValidators;


using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BestStoreApi.Models
{
    public class Order
    {

        public Guid Id { get; set; }

        public int? UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        [Precision(16, 2)]
        public decimal ShippingFee { get; set; }

        [MaxLength(100)]
        public string DeliveryAddress { get; set; } = "";

        [MaxLength(30)]
        public string PaymentMethod { get; set; } = "";

        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "";

        [MaxLength(30)]
        public string OrderStatus { get; set; } = "";

        [Precision(18, 2)]
        [Range(typeof(decimal), "1", "79228162514264337593543950335",
        ErrorMessage = "{0} should be between a valid number")]
        [Display(Name = "Invoice Price")]
        [InvoicePriceValidator]
        public decimal InvoicePrice { get; set; }

        // navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }= new List<OrderItem>();


       
    }
}
