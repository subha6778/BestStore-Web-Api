using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Exceptions.Enum;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServicesException;

namespace Services
{
    public class ProductService: IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IFileStorageService _fileStorage;
        private static readonly List<string> Categories =
        new() { "Phones", "Computers", "Accessories", "Printers", "Cameras", "Other" };

        public ProductService(IProductRepository repo, IFileStorageService fileStorage)
        {
            _repo = repo;
            _fileStorage = fileStorage;
        }
        public List<string> GetCategories() => Categories;
        public async Task<PagedResultDto<ProductResponse>> GetProductsAsync(ProductQueryDto q)
        {
            var query = _repo.Query();

            if (!string.IsNullOrWhiteSpace(q.Search))
                query = query.Where(p => p.Name.Contains(q.Search) || p.Description.Contains(q.Search));

            if (!string.IsNullOrWhiteSpace(q.Category))
                query = query.Where(p => p.Category == q.Category);

            if (q.MinPrice.HasValue)
                query = query.Where(p => p.Price >= q.MinPrice);

            if (q.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= q.MaxPrice);

            string sort = q.Sort?.ToLower() ?? "productid";
            string order = q.Order == "asc" ? "asc" : "desc";

            query = sort switch
            {
                "name" => order == "asc" ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
                "price" => order == "asc" ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                "category" => order == "asc" ? query.OrderBy(p => p.Category) : query.OrderByDescending(p => p.Category),
                "date" => order == "asc" ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt),
                "brand" =>order=="asc" ? query.OrderBy(p => p.Brand) : query.OrderByDescending(p => p.Brand),
                _ => order == "asc" ? query.OrderBy(p => p.ProductId) : query.OrderByDescending(p => p.ProductId)
            };



            int pageSize = 5;
            int page = q.Page < 1 ? 1 : q.Page;

          

            int totalCount = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<ProductResponse>
            {
                Items = products.Select(p => p.ToProductResponse()).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (decimal)pageSize)
            };
        }
        public async Task<ProductResponse> GetProductAsync(Guid id)
        {
            var product = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Product not found");

            return product.ToProductResponse();
        }
        public async Task<ProductResponse> CreateAsync(ProductRequest request)
        {
            if (!Categories.Contains(request.Category))
                throw new BusinessException("Invalid category", StatusCode.NotFound);

            if (request.ImageFile == null)
                throw new BusinessException("Image is required", StatusCode.BadRequest);
           

            string image = await _fileStorage.SaveProductImageAsync(request.ImageFile);

            var product = request.ToProduct();
            product.ImageFileName = image;

            await _repo.AddAsync(product);
            await _repo.SaveAsync();

            return product.ToProductResponse();
        }

        public async Task<ProductResponse> UpdateAsync(Guid id, ProductRequest request)
        {
            var product = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException();

            if (!Categories.Contains(request.Category))
                throw new BusinessException("Invalid category", StatusCode.NotFound);
       

            if (request.ImageFile != null)
            {
                _fileStorage.DeleteProductImage(product.ImageFileName);
                product.ImageFileName = await _fileStorage.SaveProductImageAsync(request.ImageFile);
            }

            product.Name = request.Name;
            product.Brand = request.Brand;
            product.Category = request.Category;
            product.Price = request.Price;
            product.Description = request.Description ?? "";

            await _repo.SaveAsync();
            return product.ToProductResponse();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException();

            _fileStorage.DeleteProductImage(product.ImageFileName);
            await _repo.RemoveAsync(product);
            await _repo.SaveAsync();
        }






    }
}
