using System.ComponentModel.DataAnnotations;
using BestStoreApi.Models;
namespace ServiceContracts.DTO
{
    public class UserRequest
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = "";

        [Required, MaxLength(100)]
        public string LastName { get; set; } = "";

        [Required, MaxLength(100)]
        public string Email { get; set; } = "";
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required, MaxLength(100)]
        public string Address { get; set; } = "";

        [Required, MaxLength(100)]
        public string Password { get; set; } = "";

        public User ToUserRequest()
        {
            var user = new User()
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Phone = Phone ?? "",
                Address = Address,

            };
            return user;
        }


    }
}
