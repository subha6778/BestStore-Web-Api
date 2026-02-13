using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using BestStoreApi.Models;
namespace ServiceContracts.DTO
{
    public class ProductRequest
    {

        [MaxLength(100)]
        public string Name { get; set; } = "";

        [MaxLength(100)]
        public string Brand { get; set; } = "";

        [MaxLength(100)]
        public string Category { get; set; } = "";

        [Precision(16, 2)]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public IFormFile? ImageFile { get; set; }


        public Product ToProduct()
        {
            Product product = new Product()
            {
                ProductId = Guid.NewGuid(),
                Name = Name,
                Brand = Brand,
                Price = Price,
                Category = Category,
                Description = Description ?? "",
                CreatedAt = DateTime.Now,
            };
            return product;
        }
    }


}
