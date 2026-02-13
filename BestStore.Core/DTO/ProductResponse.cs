using BestStoreApi.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class ProductResponse
    {
        public Guid ProductId { get; set; }


        public string Name { get; set; } = "";

        public string Brand { get; set; } = "";


        public string Category { get; set; } = "";


        public decimal Price { get; set; }

        public string Description { get; set; } = "";

        public string ImageFileName { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public static class ProductExtensions
    {
        public static ProductResponse ToProductResponse(this Product product)
        {
            ProductResponse productResponse = new ProductResponse()
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description,
                ImageFileName = product.ImageFileName,
                CreatedAt = product.CreatedAt


            };
            return productResponse;
        }
    }

}
