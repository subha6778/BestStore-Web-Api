using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

namespace RepositoryContracts
{
    public interface IUserRepository
    {
        Task<int> CountAsync();
        Task<List<User>> GetPagedAsync(int page, int pageSize);
        Task<User?> GetByIdAsync(int id);
    }
}
