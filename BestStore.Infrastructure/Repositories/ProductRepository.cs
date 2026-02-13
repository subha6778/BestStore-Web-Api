using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using BestStoreApi.Services;
using RepositoryContracts;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<Product> Query()
        => _context.Products.AsQueryable();

        public Task<Product?> GetByIdAsync(Guid id)
            => _context.Products.FindAsync(id).AsTask();

        public async Task AddAsync(Product product)
            => await _context.Products.AddAsync(product);

        public Task RemoveAsync(Product product)
        {
            _context.Products.Remove(product);
            return Task.CompletedTask;
        }

        public Task SaveAsync()
            => _context.SaveChangesAsync();

    }
}
