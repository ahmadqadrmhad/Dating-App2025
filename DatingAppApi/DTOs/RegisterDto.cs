using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DatingAppApi.DTOs
{
    public class RegisterDto
    {
        [Required]
        public  string displayName { get; set; } = "";
        [Required]
        [EmailAddress]
        public  string email { get; set; } = "";

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public  string password { get; set; } ="";
    }
}