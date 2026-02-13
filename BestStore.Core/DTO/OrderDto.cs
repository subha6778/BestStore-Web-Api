using System.ComponentModel.DataAnnotations;
using BestStoreApi.Models;
namespace ServiceContracts.DTO
{
    public class OrderDto
    {
        [Required]
        public string ProductIdentifiers { get; set; } = "";

        [Required, MinLength(30), MaxLength(100)]
        public string DeliveryAddress { get; set; } = "";

        [Required]
        public string PaymentMethod { get; set; } = "";


    }
}
