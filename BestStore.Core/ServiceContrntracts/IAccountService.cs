using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IAccountService
    {
        Task<AuthResponseDto> RegisterAsync(UserRequest request);
        Task<AuthResponseDto> LoginAsync(string email, string password);
      // Task ForgotPasswordAsync(string email);
       // Task ResetPasswordAsync(string token, string password);
        Task<UserResponse> UpdateProfileAsync(int userId, UserProfileUpdateDto dto);
        Task UpdatePasswordAsync(int userId, string password);
    }
}
