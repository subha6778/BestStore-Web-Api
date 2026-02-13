//using BestStoreApi.Helpers;
using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTO;

namespace BestStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart(string productIdentifiers)
        {
            if (string.IsNullOrWhiteSpace(productIdentifiers))
            {
                return BadRequest("Product identifiers are required");
            }

            try
            {
                var cart = await _cartService.GetCartAsync(productIdentifiers);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                
                return BadRequest(ex.Message);
            }
        }










        /*
        [HttpGet]
        public async Task<IActionResult> GetCart(string productIdentifiers)
        
        
        {
            CartDto cartDto = new CartDto();
            cartDto.CartItems = new List<CartItemDto>();
            cartDto.SubTotal = 0;
            cartDto.ShippingFee = OrderHelper.ShippingFee;
            cartDto.TotalPrice = 0;

            var productDictionary = OrderHelper.GetProductDictionary(productIdentifiers);

            foreach (var pair in productDictionary)
            {
                Guid productId = pair.Key;
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    continue;
                }


                var cartItemDto = new CartItemDto();
                cartItemDto.Product = product;
                cartItemDto.Quantity = pair.Value;

                cartDto.CartItems.Add(cartItemDto);
                cartDto.SubTotal += product.Price * pair.Value;
                cartDto.TotalPrice = cartDto.SubTotal + cartDto.ShippingFee;
            }

            return Ok(cartDto);

        }
        */
    }
}
