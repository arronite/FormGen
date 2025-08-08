namespace Auth.Mapper;

using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Auth.Dto;

public class AppMappingProfile : Profile
{
    public AppMappingProfile()
    {
        CreateMap<IdentityUser, CreateUserDto>();
    }
}
