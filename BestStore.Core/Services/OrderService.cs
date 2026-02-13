using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using Services.Helpers;

namespace Services
{
    public class OrderService: IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IUserRepository _userRepo;
        private readonly IProductRepository _productRepo;
        //private readonly ApplicationDbContext _context;
        public OrderService(IOrderRepository orderRepo,IUserRepository userRepository, IProductRepository productRepository)
        {
            _orderRepo = orderRepo;
           // _context = context;
            _userRepo = userRepository;
            _productRepo = productRepository;
        }
        private void Sanitize(List<Order> orders)
        {
            foreach (var order in orders)
            {
                if (order.User != null)
                    order.User.Password = string.Empty;

                foreach (var item in order.OrderItems)
                    item.Order = null;
            }
        }
        public async Task<PagedResultDto<Order>> GetOrdersAsync(int userId, string role, int page)
        {
            page = page < 1 ? 1 : page;
            int pageSize = 5;

            var query = _orderRepo.GetOrdersQuery();

            if (role != "admin")
                query = query.Where(o => o.UserId == userId);

            int count = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();




            foreach (var order in orders)
            {
                OrderHelper.FixInvoiceIfTampered(order);
            }

           
            await _orderRepo.SaveAsync();



            Sanitize(orders);

            return new PagedResultDto<Order>
            {
                Items = orders,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(count / (decimal)pageSize)
            };
        }
        public async Task<Order?> GetOrderAsync(Guid id, int userId, string role)
        {
            bool isAdmin = role == "admin";
            var order = await _orderRepo.GetWithDetailsAsync(id, userId, isAdmin);
            if (order == null) return null;

            OrderHelper.FixInvoiceIfTampered(order);
            await _orderRepo.SaveAsync();

            Sanitize(new List<Order> { order });
            return order;
        }

        public async Task<Order> CreateOrderAsync(int userId, OrderDto dto)
        {
            if (!OrderHelper.PaymentMethods.ContainsKey(dto.PaymentMethod))
                throw new Exception("Invalid payment method");


            //var user = await _context.Users.FindAsync(userId);
                 var user = await _userRepo.GetByIdAsync(userId);



            if (user == null)
            {
                throw new Exception("Unable to create the order");
              
            }

            var productDict = OrderHelper.GetProductDictionary(dto.ProductIdentifiers);

            Order order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                ShippingFee = OrderHelper.ShippingFee,
                DeliveryAddress = dto.DeliveryAddress,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = OrderHelper.PaymentStatuses[0],
                OrderStatus = OrderHelper.OrderStatuses[0]
            };

            foreach (var pair in productDict)
            {
                //var product = await _context.Products.FindAsync(pair.Key)
                  //  ?? throw new Exception($"Product {pair.Key} not found");

                var product = await _productRepo.GetByIdAsync(pair.Key)
                      ?? throw new Exception($"Product {pair.Key} not found");

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = pair.Key,
                    Quantity = pair.Value,
                    UnitPrice = product.Price
                });
            }
            if (order.OrderItems.Count < 1)
            {
                throw new Exception("Unable to create the order");
               
            }

            order.InvoicePrice = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice);

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveAsync();
            foreach (var item in order.OrderItems)
            {
                item.Order = null;
            }

            // hide the user password
            if (order.User != null)
            {
                order.User.Password = string.Empty;
            }

            return order;
        }
        public async Task UpdateOrderAsync(Guid id, string? paymentStatus, string? orderStatus)
        {
            var order = await _orderRepo.GetByIdAsync(id)
                ?? throw new Exception("Order not found");

            if (paymentStatus != null)
            {
                if (!OrderHelper.PaymentStatuses.Contains(paymentStatus))
                    throw new Exception("Invalid payment status");

                order.PaymentStatus = paymentStatus;
            }

            if (orderStatus != null)
            {
                if (!OrderHelper.OrderStatuses.Contains(orderStatus))
                    throw new Exception("Invalid order status");

                order.OrderStatus = orderStatus;
            }

            await _orderRepo.SaveAsync();
        }
        public async Task DeleteOrderAsync(Guid id)
        {
            var order = await _orderRepo.GetByIdAsync(id)
                ?? throw new Exception("Order not found");

            await _orderRepo.DeleteAsync(order);
            await _orderRepo.SaveAsync();
        }

    }
}
