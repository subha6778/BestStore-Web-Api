using System.ComponentModel.DataAnnotations;
using BestStoreApi.Models;
namespace ServiceContracts.DTO
{
    public class UserResponse
    {

        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Role { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public static class UserExtension
    {
        public static UserResponse ToUserResponse(this User user)
        {
            var response = new UserResponse()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Role,
                CreatedAt = user.CreatedAt,


            };
            return response;


        }
    }
}
