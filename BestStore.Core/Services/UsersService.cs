using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServicesException;

namespace Services
{
    public class UsersService : IUsersService
    {
        private readonly IUserRepository _repo;

        public UsersService(IUserRepository repo)
        {
            _repo = repo;
        }
        public  async Task<UserResponse> GetUserByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("User not found");

            return new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
        }
        

        public async Task<PagedResultDto<UserResponse>> GetUsersAsync(int page)
        {
            if (page < 1) page = 1;

            int pageSize = 5;
            int count = await _repo.CountAsync();
            int totalPages = (int)Math.Ceiling(count / (decimal)pageSize);

            var users = await _repo.GetPagedAsync(page, pageSize);

            return new PagedResultDto<UserResponse>
            {
                Items = users.Select(u => new UserResponse
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Address = u.Address,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt
                }).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }
    }
}
