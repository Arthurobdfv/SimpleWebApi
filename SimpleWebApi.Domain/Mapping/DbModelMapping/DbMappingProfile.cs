using AutoMapper;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Domain.Mapping.DbModelMapping
{
    public class DbMappingProfile : Profile
    {
        public DbMappingProfile()
        {
            CreateMap<UserDto, User>().ReverseMap();
        }
    }
}
