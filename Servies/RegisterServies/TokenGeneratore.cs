using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MvcLoginRegister.Models;
using MvcLoginRegister.Servies.IRegisterServies;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MvcLoginRegister.Servies.RegisterServies
{
    public class TokenGeneratore : ITokenGeneratore
    {
        private readonly JwtToken _jwtToken;
        public TokenGeneratore(IOptions<JwtToken> jwttoken)
        {
            _jwtToken = jwttoken.Value;
        }
        public string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> role)
        {
            var Tokenhandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtToken.Secret);

            var claims = new List<Claim>()
            {
               new Claim("UserName", applicationUser.UFullName),
               new Claim("ID", applicationUser.Id)
            };

            claims.AddRange(role.Select(x => new Claim(ClaimTypes.Role, x)));

            var tokenDescripter = new SecurityTokenDescriptor
            {
                Issuer = _jwtToken.Issuer,
                Audience = _jwtToken.Audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = Tokenhandler.CreateToken(tokenDescripter);

            return Tokenhandler.WriteToken(token);
        }
    }
}
