using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MvcLoginRegister.Models;

namespace MvcLoginRegister.Data
{    public class AppDbContext : IdentityDbContext<ApplicationUser>

    {
        public AppDbContext(DbContextOptions<AppDbContext>options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<ApplicationUser> applicationsTbl { get; set; }

    }
}
