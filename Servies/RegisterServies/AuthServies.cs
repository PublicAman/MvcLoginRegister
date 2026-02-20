using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcLoginRegister.Data;
using MvcLoginRegister.Dtos;
using MvcLoginRegister.Models;
using MvcLoginRegister.Servies.IRegisterServies;

namespace MvcLoginRegister.Servies.RegisterServies
{
    public class AuthServies : IAuthServies
    {
        private readonly AppDbContext _appDbcontext;

        private readonly UserManager<ApplicationUser> _user;
        private readonly RoleManager<IdentityRole> _role;
        private readonly ITokenGeneratore _tokenGeneratore;
        private readonly IMapper _mapper;
        public AuthServies(AppDbContext appDbcontext, UserManager<ApplicationUser> user,IMapper mapper, RoleManager<IdentityRole> role, ITokenGeneratore tokenGeneratore)
        {
            _appDbcontext = appDbcontext;
            _user = user;
            _role = role;
            _tokenGeneratore = tokenGeneratore;
            _mapper = mapper;
            
        }
        public async Task CreateNewData(RegisterDto registerDto)
        {
            try
            {
                if (registerDto == null)
                {
                    throw new ArgumentNullException(" User can not be null....");
                }
                var User = await _appDbcontext.applicationsTbl.FirstOrDefaultAsync(x => x.UserName.ToLower() == registerDto.Email.ToLower());
                if (User != null)
                {
                    throw new Exception("User Already Exist...");
                }
                ApplicationUser applicationUser = new ApplicationUser()
                {
                    UserName = registerDto.Email,
                    UFullName = registerDto.UFullName,
                    UEmail =    registerDto .Email,
                    Email =  registerDto.Email,
                    Age = registerDto.Age,
                    PhoneNumber = registerDto.PhoneNumber,
                    City = registerDto.City,
                    PanNo = registerDto.PanNo,
                    AadharNo = registerDto.AadharNo,
                    ManagerId = registerDto.ManagerId
                };
                var result1 = await _user.CreateAsync(applicationUser, registerDto.Password);

                if (result1.Succeeded)
                {
                    if (!await _role.RoleExistsAsync(registerDto.Roles))
                    {
                        await _role.CreateAsync(new IdentityRole(registerDto.Roles.ToUpper()));
                    }

                    await _user.AddToRoleAsync(applicationUser, registerDto.Roles);
                }


            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<RegisterDto>> GetAllUsers()
        {
            try
            {
                var users = await _appDbcontext.Users.ToListAsync();
                var data = _mapper.Map<List<RegisterDto>>(users);
                return data;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
           
        }

        public async Task<RegisterDto> DeleteData(string id)
        {
            try
            {
                var data = await _appDbcontext.applicationsTbl.FindAsync(id);
                if (data == null)
                {
                    throw new Exception("User Not Found....");
                }
                var respons = _mapper.Map<RegisterDto>(data);
                _appDbcontext.Remove(respons);
                return respons;


            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<LoginResponesDtos> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var checkuser = await _appDbcontext.applicationsTbl.FirstOrDefaultAsync(x => x.Email.ToLower() == loginDto.Email.ToLower());
                if (checkuser == null)
                {
                    throw new Exception("User does not exist");
                }
                var passwordmatch = await _user.CheckPasswordAsync(checkuser, loginDto.Password);
                if (!passwordmatch)
                {
                    var respons = new LoginResponesDtos()
                    {
                        User = null,
                        Token = " "
                    };
                    return respons;
                }
                else
                {
                    var getrole = await _user.GetRolesAsync(checkuser);
                    var respons = new LoginResponesDtos()
                    {
                        User = new User()
                        {
                            Id = checkuser.Id,
                            Name = checkuser.UFullName,

                            PhoneNo = checkuser.PhoneNumber,
                            Email = checkuser.Email
                        },
                        Token = _tokenGeneratore.GenerateToken(checkuser, getrole)
                    };
                    return respons;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<RegisterDto> GetDataById(string Name)
        {
            try
            {
                var data = await _appDbcontext.applicationsTbl.FindAsync(Name);
                if (data == null)
                {
                    throw new Exception("User Not Found....");
                }
                var respons = _mapper.Map<RegisterDto>(data);
                return respons;


            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
