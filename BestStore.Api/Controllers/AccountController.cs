using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using Services.Helpers;
//using BestStoreApi.Helpers;
using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiceContracts;
using ServiceContracts.DTO;

namespace BestStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IPasswordResetService _passwordResetService;


        public AccountController(IAccountService accountService,IPasswordResetService passwordResetService)
        {
            _accountService = accountService;
            _passwordResetService = passwordResetService;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserRequest request)
        {
           
                var result = await _accountService.RegisterAsync(request);
                return Ok(result);
            
           
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            
                var result = await _accountService.LoginAsync(email, password);
                return Ok(result);
           
        }

        [Authorize]
        [HttpGet("AuthorizedAuthenticatedUser")]
        public IActionResult Myfunction()
        {
            return Ok("You are Authorized");
        }

        [Authorize(Roles = "client")]
        [HttpGet("AuthorizedAdminAuthenticatedUser")]
        public IActionResult Myadminfunction()
        {
            return Ok("You are Authorized");
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            await _passwordResetService.ForgotPasswordAsync(email);
            return Ok();
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string token, string password)
        {
            await _passwordResetService.ResetPasswordAsync(token, password);
            return Ok();
        }

        [Authorize]
        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(UserProfileUpdateDto dto)
        {
            int userId = JwtReader.GetUserId(User);
            var result = await _accountService.UpdateProfileAsync(userId, dto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword([Required, MinLength(8), MaxLength(100)] string password)
        {
            int userId = JwtReader.GetUserId(User);
            await _accountService.UpdatePasswordAsync(userId, password);
            return Ok();
        }












        //previous old without service//////

        /*
           private readonly IConfiguration _configuration;
           private readonly ApplicationDbContext _context;
           private readonly EmailSender emailSender;

           public AccountController(IConfiguration configuration,ApplicationDbContext context, EmailSender emailSender)
           {
               _configuration = configuration;
               _context = context;
               this.emailSender = emailSender;
           }





           [HttpPost("Register")]
           public async Task<IActionResult> Register(UserRequest userRequest)
           {
               var emailCount = await _context.Users.CountAsync(e => e.Email == userRequest.Email);
               if (emailCount > 0)
               {
                   ModelState.AddModelError("Email", "This Email address is already used");
                   return BadRequest(ModelState);
               }

               var passwordHasher = new PasswordHasher<User>();
               var encryptedPassword = passwordHasher.HashPassword(new User(), userRequest.Password);


               User user = userRequest.ToUserRequest();
               user.Password = encryptedPassword;
               user.Role = "client";

                _context.Users.Add(user);
               await _context.SaveChangesAsync();
               var jwt = CreateJWToken(user);

               var userResponse=user.ToUserResponse();


               var response = new
               {
                   Token = jwt,
                   User = userResponse
               };

               return Ok(response);



           }

           [HttpPost("Login")]
           public async Task<IActionResult> Login(string email, string password)
           {
               var user=await _context.Users.FirstOrDefaultAsync(e=>e.Email == email);
               if (user == null)
               {
                   ModelState.AddModelError("Error", "Email or Password not valid");
                   return BadRequest(ModelState);
               }

               var passwordHasher = new PasswordHasher<User>();
               var result = passwordHasher.VerifyHashedPassword(new User(), user.Password, password);

               if (result == PasswordVerificationResult.Failed)
               {
                   ModelState.AddModelError("Password", "Wrong Password");
                   return BadRequest(ModelState);
               }

               var jwt = CreateJWToken(user);
               var userResponse = user.ToUserResponse();
               var response = new
               {
                   Token = jwt,
                   User = userResponse
               };


               return Ok(response);
           }

           [Authorize]
           [HttpGet("AuthorizedAuthenticatedUser")]
           public IActionResult Myfunction()
           {
               return Ok("You are Authorized");
           }

           [Authorize(Roles="client")]
           [HttpGet("AuthorizedAdminAuthenticatedUser")]
           public IActionResult Myadminfunction()
           {
               return Ok("You are Authorized");
           }



           [HttpPost("ForgotPassword")]
           public async Task<IActionResult> ForgotPassword(string email)
           {
               var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
               if (user == null)
               {
                   return NotFound();
               }
               var oldPwdReset = await _context.PasswordResets.FirstOrDefaultAsync(r => r.Email == email);


               if (oldPwdReset != null)
               {

                   _context.Remove(oldPwdReset);
               }


               // create Password Reset Token
               string token = Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString();

               var pwdReset = new PasswordReset()
               {
                   Email = email,
                   Token = token,
                   CreatedAt = DateTime.Now
               };
               _context.PasswordResets.Add(pwdReset);
                await _context.SaveChangesAsync();


               string emailSubject = "Password Reset";
               string username = user.FirstName + " " + user.LastName;
               string emailMessage = "Dear " + username + "\n" +
                   "We received your password reset request.\n" +
                   "Please copy the following token and paste it in the Password Reset Form:\n" +
                   token + "\n\n" +
               "Best Regards\n";


               await emailSender.SendEmail(emailSubject, email, username, emailMessage);

               return Ok();
           }

           [HttpPost("ResetPassword")]
           public async Task<IActionResult> ResetPassword(string token, string password)
           {
               var pwdReset = _context.PasswordResets.FirstOrDefault(r => r.Token == token);
               if (pwdReset == null)
               {
                   ModelState.AddModelError("Token", "Wrong or Expired Token");
                   return BadRequest(ModelState);
               }


               var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == pwdReset.Email);
               if (user == null)
               {
                   ModelState.AddModelError("Token", "Wrong or Expired Token");
                   return BadRequest(ModelState);
               }
               var passwordHasher = new PasswordHasher<User>();

               string encryptedPassword = passwordHasher.HashPassword(new User(), password);

               user.Password = encryptedPassword;

               _context.PasswordResets.Remove(pwdReset);

               await _context.SaveChangesAsync();

               return Ok();
           }



           [Authorize]
           [HttpPut("UpdateProfile")]
           public async Task<IActionResult> UpdateProfile(UserProfileUpdateDto userProfileUpdateDto)
           {
               int id = JwtReader.GetUserId(User);
               var user = await _context.Users.FindAsync(id);
               if (user == null)
               {
                   return Unauthorized();
               }
               user.FirstName = userProfileUpdateDto.FirstName;
               user.LastName = userProfileUpdateDto.LastName;
               user.Email = userProfileUpdateDto.Email;
               user.Phone = userProfileUpdateDto.Phone ?? "";
               user.Address = userProfileUpdateDto.Address;

               await _context.SaveChangesAsync();

               var res=user.ToUserResponse();
               return  Ok(res);
           }

           [Authorize]
           [HttpPut("UpdatePassword")]

          public async Task<IActionResult> UpdatePassword([Required, MinLength(8), MaxLength(100)] string password)
           {

               int id = JwtReader.GetUserId(User);

               var user = await _context.Users.FindAsync(id);
               if (user == null)
               {
                   return Unauthorized();
               }

              var passwordHasher = new PasswordHasher<User>();
               string encryptedPassword = passwordHasher.HashPassword(new User(), password);
               user.Password = encryptedPassword;

               await _context.SaveChangesAsync();
               return Ok();
           }










           -----no need---already comment-------------
           /*   [HttpGet]
              public  IActionResult TestToken()
              {
                  User user = new User() { Id = 2, Role = "Admin" };
                  string jwt = CreateJWToken(user);
                  var res = new
                  {

                      JwtSecurityToken = jwt

                  };
                  return Ok(res);

              }
             */
        /* private string CreateJWToken(User user)
         {

             List<Claim> claims = new List<Claim>()
             {
                 new Claim("id",""+user.Id),
                 new Claim("role",""+user.Role)
             };

             string strKey = _configuration["JwtSettings:Key"]!;
             var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(strKey));
             var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

             var token = new JwtSecurityToken(

                    issuer: _configuration["JwtSettings:Issuer"],
                    audience: _configuration["JwtSettings:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                     signingCredentials: creds

                  );

             var jwt = new JwtSecurityTokenHandler().WriteToken(token);


             return jwt;
         }
        */
    }
}
