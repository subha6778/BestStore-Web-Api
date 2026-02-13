using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceContracts;

namespace Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration config)
        {
            _configuration = config;
        }
        public string CreateJWToken(User user)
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
    }
    
}
