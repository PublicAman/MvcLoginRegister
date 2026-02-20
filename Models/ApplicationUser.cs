using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace MvcLoginRegister.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string UFullName { get; set; }
        public string UEmail { get; set; }
        public string City { get; set; }
        public int Age { get; set; }
        public string AadharNo { get; set; }
        public string PanNo { get; set; }
        public string? ManagerId { get; set; }
        [ForeignKey("ManagerId")]
        public ApplicationUser Manager { get; set; }
        public ICollection<ApplicationUser> Team { get; set; } = new List<ApplicationUser>();
    }
}
