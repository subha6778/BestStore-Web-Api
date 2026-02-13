using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

namespace RepositoryContracts
{
    public interface IOrderRepository
    {
        IQueryable<Order> GetOrdersQuery();
        Task<Order?> GetByIdAsync(Guid id);
        // Task<Order?> GetWithDetailsAsync(Guid id);
        Task<Order?> GetWithDetailsAsync(Guid orderId, int userId, bool isAdmin);
        Task AddAsync(Order order);
        Task DeleteAsync(Order order);
        Task SaveAsync();
    }
}
