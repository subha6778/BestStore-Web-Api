using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

namespace RepositoryContracts
{
    public interface IProductRepository
    {
        IQueryable<Product> Query();
        Task<Product?> GetByIdAsync(Guid id);
        Task AddAsync(Product product);
        Task RemoveAsync(Product product);
        Task SaveAsync();
    }
}
