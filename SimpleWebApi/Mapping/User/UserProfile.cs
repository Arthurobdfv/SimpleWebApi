using AutoMapper;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Models.UserModels;

namespace SimpleWebApi.Mapping.User
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterUserRequest, UserDto>();
            CreateMap<UserDto, RegisterUserResponse>();
            CreateMap<UserDto, GetUserResponse>(); 
            CreateMap<UserDto, UpdateUserResponse>();
        }
    }
}
