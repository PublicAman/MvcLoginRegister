using MvcLoginRegister.Dtos;

namespace MvcLoginRegister.Servies.IRegisterServies
{
    public interface IAuthServies
    {
        Task CreateNewData(RegisterDto registerDto);
        Task<LoginResponesDtos> LoginAsync(LoginDto loginDto);
        Task<List<RegisterDto>> GetAllUsers();
        Task<RegisterDto> DeleteData(string id);
        Task<RegisterDto> GetDataById(string Name);


    }
}
