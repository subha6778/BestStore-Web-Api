//using BestStoreApi.Helpers;
using BestStoreApi.Exceptions.Enum;
using BestStoreApi.Models;
//using BestStoreApi.Services;
using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServicesException;

namespace Services
{
    public class AccountService : IAccountService
    {
       //private readonly ApplicationDbContext _context;
         private readonly JwtService _jwt;
       // private readonly EmailSender _email;
        private readonly IAccountRepository _userRepo;

        public AccountService(IAccountRepository userRepo, JwtService jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
            //_email = email;
        }

      /*  public async Task ForgotPasswordAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email)
                ?? throw new Exception("User not found");

            string token = Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString();

            _context.PasswordResets.RemoveRange(
                _context.PasswordResets.Where(x => x.Email == email));

            _context.PasswordResets.Add(new PasswordReset
            {
                Email = email,
                Token = token,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
         

            string emailSubject = "Password Reset";
            string username = user.FirstName + " " + user.LastName;
            string emailMessage = "Dear " + username + "\n" +
                "We received your password reset request.\n" +
                "Please copy the following token and paste it in the Password Reset Form:\n" +
                token + "\n\n" +
            "Best Regards\n";


            await _email.SendEmail(emailSubject, email, username, emailMessage);



           
        }
      */

        public async Task<AuthResponseDto> RegisterAsync(UserRequest req)
        {
            if (await _userRepo.EmailExistsAsync(req.Email))
                throw new BusinessException("Email already exists", StatusCode.Conflict);

           
            var passwordHasher = new PasswordHasher<User>();
            var encryptedPassword = passwordHasher.HashPassword(new User(), req.Password);
            User user = req.ToUserRequest();
            user.Password = encryptedPassword;
            user.Role = "client";

            await _userRepo.AddAsync(user);
            await _userRepo.SaveAsync();

           

            var jwtToken = _jwt.CreateJWToken(user);
            var userResponse = user.ToUserResponse();
           return new AuthResponseDto
            {
                Token = jwtToken,
                User = userResponse
            };

        }

        public async Task<AuthResponseDto> LoginAsync(string email, string password)
        {
          

            var user = await _userRepo.GetByEmailAsync(email)
               ?? throw new BusinessException("Invalid login",StatusCode.Unauthorized);



            var hasher = new PasswordHasher<User>();
            if (hasher.VerifyHashedPassword(new User(), user.Password, password)
                == PasswordVerificationResult.Failed)
                throw new BusinessException("Invalid login", StatusCode.Unauthorized);


            var jwtToken = _jwt.CreateJWToken(user);
            var userResponse = user.ToUserResponse();
            return new AuthResponseDto
            {
                Token = jwtToken,
                User = userResponse
            };
        }



       /* public async Task ResetPasswordAsync(string token, string password)
        {
            var pwdReset = await _context.PasswordResets.FirstOrDefaultAsync(x => x.Token == token)
                ?? throw new Exception("Wrong or Expired Token");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == pwdReset.Email);
            if (user == null)
            {
                throw new Exception("Wrong or Expired Token");
                
            }

            var hasher = new PasswordHasher<User>();
            string encryptedPassword = hasher.HashPassword(new User(), password);
            user.Password = encryptedPassword;

            _context.PasswordResets.Remove(pwdReset);
            await _context.SaveChangesAsync();
        }
       */
        public async Task UpdatePasswordAsync(int id, string password)
        {
            
            var user = await _userRepo.GetByIdAsync(id)
                ?? throw new BusinessException("Invalid login", StatusCode.Unauthorized);

            var passwordHasher = new PasswordHasher<User>();
            string encryptedPassword = passwordHasher.HashPassword(new User(), password);
            user.Password = encryptedPassword;

            await _userRepo.SaveAsync();


        }
        public async Task<UserResponse> UpdateProfileAsync(int id, UserProfileUpdateDto userProfileUpdateDto)
        {
            

            var user = await _userRepo.GetByIdAsync(id)
               ?? throw new BusinessException("Invalid login", StatusCode.Unauthorized);



            user.FirstName = userProfileUpdateDto.FirstName;
            user.LastName = userProfileUpdateDto.LastName;
            user.Email = userProfileUpdateDto.Email;
            user.Phone = userProfileUpdateDto.Phone ?? "";
            user.Address = userProfileUpdateDto.Address;

            await _userRepo.SaveAsync();
            return user.ToUserResponse();


        }
    }
}
