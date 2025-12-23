using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DatingAppApi.Data;
using DatingAppApi.DTOs;
using DatingAppApi.Entites;
using DatingAppApi.Extensions;
using DatingAppApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatingAppApi.Controllers
{
    public class AccountController(AppDbContext context , ITokenService tokenService):BaseApiController
    {
        [HttpPost("register")]//api/account/register
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            if (await EmailExists(registerDto.email)) return BadRequest("Email is already taken");
            using var hmac= new HMACSHA512();
             var user = new AppUser
             {
                 DisplayName = registerDto.displayName,
                 Email = registerDto.email,
                 PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.password)),
                 PasswordSalt = hmac.Key
             };
                context.Users.Add(user);
                await context.SaveChangesAsync();
               return user.ToDto(tokenService);

             }
                [HttpPost("login")]//api/account/login
             public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
             {
                var user= await context.Users.SingleOrDefaultAsync(u=>u.Email.ToLower() ==loginDto.email.ToLower());
                if(user==null) return Unauthorized("Invalid email");
                using var hmac=new HMACSHA512(user.PasswordSalt);
                var computedHash= hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if(computedHash[i] != user.PasswordHash[i]) return Unauthorized("Invalid password");
                }
               return user.ToDto(tokenService);
            }
             private async Task<bool>EmailExists(string email)
             {
                return await context.Users.AnyAsync(u=>u.Email.ToLower() ==email.ToLower());
             }
    }
}