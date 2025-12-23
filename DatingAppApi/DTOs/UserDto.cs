using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DatingAppApi.DTOs
{
    public class UserDto
    {
        public required string id {get; set; }
        public required string Email { get; set; }
        public required string DisplayName { get; set; }
        public required string Token { get; set; }
        public string? ImageUrl { get; set; }
    }
}