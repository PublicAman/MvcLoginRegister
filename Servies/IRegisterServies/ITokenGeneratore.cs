using MvcLoginRegister.Models;

namespace MvcLoginRegister.Servies.IRegisterServies
{
    public interface ITokenGeneratore
    {
        string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> role);

    }
}
