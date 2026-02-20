using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MvcLoginRegister.Dtos
{
    public class RegisterDto: IdentityUser
    {
        [Required]
        public string UFullName { get; set; }

        [Required]
        public string Email { get; set; }

        public string City { get; set; }
        public int Age { get; set; }
        public string AadharNo { get; set; }
        public string PanNo { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Roles { get; set; }

        public string PhoneNumber { get; set; }

        public string? ManagerId { get; set; }
    }
}
