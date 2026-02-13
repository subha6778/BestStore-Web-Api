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
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> CountAsync()
        => await _context.Users.CountAsync();

        public async Task<User?> GetByIdAsync(int id)
         => await _context.Users.FindAsync(id);

        public async Task<List<User>> GetPagedAsync(int page, int pageSize)
      => await _context.Users
          .OrderByDescending(u => u.Id)
          .Skip((page - 1) * pageSize)
          .Take(pageSize)
          .ToListAsync();
    }
}
