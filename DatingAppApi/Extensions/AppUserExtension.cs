using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DatingAppApi.DTOs;
using DatingAppApi.Interfaces;

namespace DatingAppApi.Extensions
{
    public static class AppUserExtension
    {
        public static UserDto ToDto(this Entites.AppUser user, ITokenService tokenService)
        {
            return new UserDto
            {
                id = user.Id,
                Email = user.Email,
                Token = tokenService.CreateToken(user),
                DisplayName = user.DisplayName,
        };
    }
}
    }