using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

namespace RepositoryContracts
{
    public interface IPasswordResetRepository
    {
        Task<PasswordReset?> GetByTokenAsync(string token);
        Task RemoveByEmailAsync(string email);
        Task AddAsync(PasswordReset reset);
        Task SaveAsync();
        Task RemoveAsync(PasswordReset reset);
    }
}
