using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IProductService
    {

        List<string> GetCategories();
        Task<PagedResultDto<ProductResponse>> GetProductsAsync(ProductQueryDto query);
        Task<ProductResponse> GetProductAsync(Guid id);
        Task<ProductResponse> CreateAsync(ProductRequest request);
        Task<ProductResponse> UpdateAsync(Guid id, ProductRequest request);
        Task DeleteAsync(Guid id);
    }
}
