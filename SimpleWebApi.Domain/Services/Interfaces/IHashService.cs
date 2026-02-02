using SimpleWebApi.Domain.Models;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Domain.Services.Interfaces
{
    public interface IHashService
    {
        public void PopulateUserPasswordHash(User user, string password);
    }
}
