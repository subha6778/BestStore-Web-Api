using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories
{
    public class PasswordResetRepository:IPasswordResetRepository
    {
        private readonly ApplicationDbContext _context;

        public PasswordResetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PasswordReset reset)
        {
            await _context.PasswordResets.AddAsync(reset);
        }

        public async Task<PasswordReset?> GetByTokenAsync(string token)
        {
            return await _context.PasswordResets
                .FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task RemoveByEmailAsync(string email)
        {
            var resets = _context.PasswordResets
                .Where(x => x.Email == email);

            _context.PasswordResets.RemoveRange(resets);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task RemoveAsync(PasswordReset reset)
        {
            _context.PasswordResets.Remove(reset);
            await Task.CompletedTask;
        }
    }
}
