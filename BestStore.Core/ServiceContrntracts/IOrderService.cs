using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IOrderService
    {
        Task<PagedResultDto<Order>> GetOrdersAsync(int userId, string role, int page);
        Task<Order?> GetOrderAsync(Guid id, int userId, string role);
        Task<Order> CreateOrderAsync(int userId, OrderDto dto);
        Task UpdateOrderAsync(Guid id, string? paymentStatus, string? orderStatus);
        Task DeleteOrderAsync(Guid id);
    }
}
