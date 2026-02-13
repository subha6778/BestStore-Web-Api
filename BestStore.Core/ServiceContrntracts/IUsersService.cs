using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IUsersService
    {
        Task<PagedResultDto<UserResponse>> GetUsersAsync(int page);
        Task<UserResponse> GetUserByIdAsync(int id);
    }
}
