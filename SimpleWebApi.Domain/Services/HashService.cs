using SimpleWebApi.Domain.Authentication;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Domain.Services.Interfaces;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Domain.Services
{
    public class HashService : IHashService
    {

        public void PopulateUserPasswordHash(User user, string password)
        {
            user.HashPassword(password);
        }
    }
}
