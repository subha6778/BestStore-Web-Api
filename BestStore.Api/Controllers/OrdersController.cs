//using BestStoreApi.Helpers;
using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.AspNetCore.Authorization;
using Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTO;

namespace BestStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {


        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetOrders(int page = 1)
        {
            int userId = JwtReader.GetUserId(User);
            string role = JwtReader.GetUserRole(User);

            var result = await _orderService.GetOrdersAsync(userId, role, page);

            return Ok(new
            {
                Orders = result.Items,
                result.TotalPages,
                result.PageSize,
                result.Page
            });
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            int userId = JwtReader.GetUserId(User);
            string role = JwtReader.GetUserRole(User);

            var order = await _orderService.GetOrderAsync(id, userId, role);
            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderDto dto)
        {
            int userId = JwtReader.GetUserId(User);

            var order = await _orderService.CreateOrderAsync(userId, dto);
            return Ok(order);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateOrder(Guid id,string? paymentStatus,string? orderStatus)
        {
            if (paymentStatus == null && orderStatus == null)
                return BadRequest("There is nothing to update");

            await _orderService.UpdateOrderAsync(id, paymentStatus, orderStatus);
            return Ok();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            await _orderService.DeleteOrderAsync(id);
            return Ok();
        }


        /*
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetOrders(int? page)
        {

              int userId = JwtReader.GetUserId(User);
              string role =JwtReader.GetUserRole(User);

              IQueryable<Order> query = _context.Orders.Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product);

             if (role != "admin")
             {
                query = query.Where(o => o.UserId == userId);
             }

             query = query.OrderByDescending(o => o.Id);

            if (page == null || page < 1)
            {
                page = 1;
            }

               int pageSize = 5;
               int totalPages = 0;

               decimal count = await query.CountAsync();
               totalPages = (int)Math.Ceiling(count / pageSize);

 
               query = query.Skip((int)(page - 1) * pageSize)
                .Take(pageSize);

            
              var orders = await query.ToListAsync();

            foreach (var order in orders)
            {
                // get rid of the object cycle

                TryValidateModel(order);

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }



                foreach (var item in order.OrderItems)
                {
                    item.Order = null;
                }

                if (order.User != null)
                {
                    order.User.Password = string.Empty;
                }
            }

            var response = new
            {
                Orders = orders,
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page
            };

            return Ok(response);

           
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
           int userId = JwtReader.GetUserId(User);
             string role = JwtReader.GetUserRole(User);

            Order? order = null;

            if (role == "admin")
            {
                order =await  _context.Orders.Include(o => o.User)
                    .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(o => o.Id == id);
            }

            else
            {
                order = await _context.Orders.Include(o => o.User)
                    .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            }
            if (order == null)
            {
                return NotFound();
            }

            TryValidateModel(order);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            foreach (var item in order.OrderItems)
            {
                item.Order = null;
            }

            if (order.User != null)
            {
                order.User.Password = string.Empty;
            }

            return Ok(order);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateOrder(Guid id, string? paymentStatus, string? orderStatus)
        {


            if(paymentStatus == null && orderStatus == null)
            {
                // we have nothing to do
                ModelState.AddModelError("Update Order", "There is nothing to update");
                return BadRequest(ModelState);
            }
            if (paymentStatus != null && !OrderHelper.PaymentStatuses.Contains(paymentStatus))
            {
                // the payment status is not valid
                ModelState.AddModelError("Payment Status", "The Payment Status is not valid");
                return BadRequest(ModelState);
            }

            if (orderStatus != null && !OrderHelper.OrderStatuses.Contains(orderStatus))
            {
                // the order status is not valid
                ModelState.AddModelError("Order Status", "The Order Status is not valid");
                return BadRequest(ModelState);
            }

            var order = await _context.Orders.FindAsync(id);


            if (order == null)
            {
                return NotFound();
            }
           
            if (paymentStatus != null)
            {
                order.PaymentStatus = paymentStatus;
            }

            if (orderStatus != null)
            {
                order.OrderStatus = orderStatus;
            }
           await _context.SaveChangesAsync();

            return Ok(order);
            
        }


        [Authorize(Roles = "admin")]
        [HttpDelete("{id:Guid}")]
        public async  Task<IActionResult> DeleteOrder(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
           _context.Orders.Remove(order);
           await  _context.SaveChangesAsync();

            return Ok();
         

        }






        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderDto orderDto)
        {
            if (!OrderHelper.PaymentMethods.ContainsKey(orderDto.PaymentMethod))
            {
                ModelState.AddModelError("Payment Method", "Please select a valid payment method");
                return BadRequest(ModelState);
            }

            int userId = JwtReader.GetUserId(User);
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                ModelState.AddModelError("Order", "Unable to create the order");
                return BadRequest(ModelState);
            }


            var productDictionary = OrderHelper.GetProductDictionary(orderDto.ProductIdentifiers);

            Order order = new Order();
            order.UserId = userId;
            order.CreatedAt = DateTime.Now;
            order.ShippingFee = OrderHelper.ShippingFee;
            order.DeliveryAddress = orderDto.DeliveryAddress;
            order.PaymentMethod = orderDto.PaymentMethod;
            order.PaymentStatus = OrderHelper.PaymentStatuses[0]; // Pending
            order.OrderStatus = OrderHelper.OrderStatuses[0]; // Created

            foreach (var pair in productDictionary)
            {
                    var productId =  pair.Key;
                    var product = await _context.Products.FindAsync(productId);
                    if (product == null)
                    {
                        ModelState.AddModelError("Product", "Product with id " + productId + " is not available");
                        return BadRequest(ModelState);
                    }
                    var orderItem = new OrderItem();
                    orderItem.ProductId = productId;
                    orderItem.Quantity = pair.Value;
                    orderItem.UnitPrice = product.Price;
                    order.OrderItems.Add(orderItem);
            }
            if (order.OrderItems.Count < 1)
            {
                ModelState.AddModelError("Order", "Unable to create the order");
                return BadRequest(ModelState);
            }

            decimal invoiceAmount = 0;
            foreach(var item in  order.OrderItems)
            {
                invoiceAmount += item.Quantity * item.UnitPrice;
            }
           order.InvoicePrice = invoiceAmount;

            TryValidateModel(order);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Orders.Add(order);
             await _context.SaveChangesAsync();


            foreach (var item in order.OrderItems)
            {
                item.Order = null;
            }

            // hide the user password
            if (order.User != null)
            {
                order.User.Password = string.Empty;
            }


            return Ok(order);

           
        }
        */
    }
}
