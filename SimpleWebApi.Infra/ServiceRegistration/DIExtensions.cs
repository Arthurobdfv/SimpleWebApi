using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimpleWebApi.Infra.Contexts;
using SimpleWebApi.Infra.Models;
using SimpleWebApi.Infra.Repositories;
using SimpleWebApi.Infra.Repositories.Interfaces;

namespace SimpleWebApi.Infra.ServiceRegistration
{
    public static class DIExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddDbContext<SimpleWebContext>(options => options.UseInMemoryDatabase("SimpleWebDb"));
            services.AddScoped<IRepository<User>, UserRepository>();
            return services;
        }
    }
}
