using AutoMapper;
using SimpleWebApi.Application.Services;
using SimpleWebApi.Application.Services.Interfaces;
using SimpleWebApi.Domain.Mapping.DbModelMapping;
using SimpleWebApi.Domain.Services;
using SimpleWebApi.Domain.Services.Interfaces;
using SimpleWebApi.Filters;
using SimpleWebApi.Infra.ServiceRegistration;
using SimpleWebApi.Mapping.User;

namespace SimpleWebApi.Extensions
{
    public static class DiExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddInfraServices(configuration);
            services.AddApiMappingServices(configuration);
            services.AddDomainServices(configuration);
            services.AddApplicationServices(configuration);
            return services;
        }
        public static IServiceCollection AddInfraServices(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddInfrastructureServices();
        }

        public static IServiceCollection AddApiMappingServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(cfg => cfg.AddProfiles(new List<Profile>()
            {
                new UserProfile(),
                new DbMappingProfile(),
            }));
            return services;
        }

        public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IHashService, HashService>();
            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUserApplicationService, UserApplicationService>();
            return services;
        }

        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            return services;
        }
    }
}
