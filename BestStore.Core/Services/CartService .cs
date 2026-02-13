using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using RepositoryContracts;
using ServiceContracts;
using Services.Helpers;

namespace Services
{
    public class CartService: ICartService
    {
        private readonly IProductRepository _productRepo;

        public CartService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }
        public async Task<CartDto> GetCartAsync(string productIdentifiers)
        {
            var cartDto = new CartDto
            {
                CartItems = new List<CartItemDto>(),
                SubTotal = 0,
                ShippingFee = OrderHelper.ShippingFee,
                TotalPrice = 0
            };

            var productDictionary = OrderHelper.GetProductDictionary(productIdentifiers);

            foreach (var pair in productDictionary)
            {
                var product = await _productRepo.GetByIdAsync(pair.Key);
                if (product == null) continue;

                cartDto.CartItems.Add(new CartItemDto
                {
                    Product = product,
                    Quantity = pair.Value
                });

                cartDto.SubTotal += product.Price * pair.Value;
            }

            cartDto.TotalPrice = cartDto.SubTotal + cartDto.ShippingFee;

            return cartDto;
        }
    }
}
