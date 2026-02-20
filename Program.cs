using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MvcLoginRegister.AutoMapper;
using MvcLoginRegister.Data;
using MvcLoginRegister.Models;
using MvcLoginRegister.Servies.IRegisterServies;
using MvcLoginRegister.Servies.RegisterServies;
using System.Text;

namespace MvcLoginRegister
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ================= DATABASE =================
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // ================= IDENTITY =================
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            // ================= JWT CONFIG =================
            var jwtSection = builder.Configuration.GetSection("ApiSetting:JwtToken");
            builder.Services.Configure<JwtToken>(jwtSection);

            var jwtSettings = jwtSection.Get<JwtToken>();
            var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddAuthorization();

            // ================= CUSTOM SERVICES =================
            builder.Services.AddScoped<IAuthServies, AuthServies>();
            builder.Services.AddScoped<ITokenGeneratore, TokenGeneratore>();

            builder.Services.AddAutoMapper(typeof(MappingClass));
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // ================= MIDDLEWARE ORDER (VERY IMPORTANT) =================

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();   // ✅ ONLY ONCE
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
