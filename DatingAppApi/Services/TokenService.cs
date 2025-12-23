using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using DatingAppApi.Entites;
using DatingAppApi.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace DatingAppApi.Services
{
    public class TokenService(IConfiguration configuration) : ITokenService
    {
        public string CreateToken(AppUser user)
        {
             var tokenKey=configuration["TokenKey"] ?? throw new Exception("Token key not found in configuration");

             if(tokenKey?.Length<64) throw new Exception("Token key must be at least 64 characters long");

             var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(tokenKey));
             var claim = new List<Claim>
             {
                    new Claim(ClaimTypes.Email,user.Email),
                    new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()), 
             };
             var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha512Signature);

             var tokenDescriptor = new SecurityTokenDescriptor
             {
                Subject = new ClaimsIdentity(claim),
                Expires= DateTime.Now.AddDays(7),
                SigningCredentials= creds
             };

             var tokenhandler = new JwtSecurityTokenHandler();
             var token= tokenhandler.CreateToken(tokenDescriptor);  
                return tokenhandler.WriteToken(token);
        }
    }
}