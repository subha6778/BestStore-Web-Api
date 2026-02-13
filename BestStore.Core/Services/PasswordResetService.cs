using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Exceptions.Enum;
using BestStoreApi.Models;
using Microsoft.AspNetCore.Identity;
using RepositoryContracts;
using ServiceContracts;
using ServicesException;

namespace Services
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly IAccountRepository _userRepo;
        private readonly IPasswordResetRepository _resetRepo;
        private readonly IEmailRepository _email;

        public PasswordResetService(IAccountRepository userRepo,IPasswordResetRepository resetRepo, IEmailRepository email)
        {
            _userRepo = userRepo;
            _resetRepo = resetRepo;
            _email = email;
        }
        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userRepo.GetByEmailAsync(email)
                ?? throw new BusinessException("User not found", StatusCode.NotFound);
           

            await _resetRepo.RemoveByEmailAsync(email);

            string token = $"{Guid.NewGuid()}-{Guid.NewGuid()}";

            await _resetRepo.AddAsync(new PasswordReset
            {
                Email = email,
                Token = token,
                CreatedAt = DateTime.Now
            });

            await _resetRepo.SaveAsync();

            string emailSubject = "Password Reset";
            string username = user.FirstName + " " + user.LastName;
            string emailMessage = "Dear " + username + "\n" +
                "We received your password reset request.\n" +
                "Please copy the following token and paste it in the Password Reset Form:\n" +
                token + "\n\n" +
            "Best Regards\n";


            await _email.SendEmail(emailSubject, email, username, emailMessage);
        }

        public async Task ResetPasswordAsync(string token, string newPassword)
        {
            var reset = await _resetRepo.GetByTokenAsync(token)
                ?? throw new BusinessException("User not found", StatusCode.Unauthorized);

            var user = await _userRepo.GetByEmailAsync(reset.Email)
                ?? throw new BusinessException("User not found", StatusCode.Unauthorized);

            var passwordHasher = new PasswordHasher<User>();

            string encryptedPassword = passwordHasher.HashPassword(new User(), newPassword);

            user.Password = encryptedPassword;

            await _resetRepo.RemoveAsync(reset);

            await _resetRepo.SaveAsync();
        }
    }
}
