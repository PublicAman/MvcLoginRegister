using AutoMapper;
using MvcLoginRegister.Dtos;
using MvcLoginRegister.Models;

namespace MvcLoginRegister.AutoMapper
{
    public class MappingClass:Profile
    {
        public MappingClass()
        {
            CreateMap<ApplicationUser,LoginDto >().ReverseMap();
            CreateMap<ApplicationUser, RegisterDto>().ReverseMap();
            CreateMap<ApplicationUser, RegisterDto>().ReverseMap();
            CreateMap<ApplicationUser, UpdateUserDto>().ReverseMap();
            CreateMap<ApplicationUser, UserResponseDto>().ReverseMap();
            CreateMap<ApplicationUser, UserListDto>().ReverseMap();
        }
    }
}
