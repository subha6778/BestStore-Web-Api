using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UserResponse User { get; set; } = null!;
    }
}
