using SimpleWebApi.Domain.Models;

namespace SimpleWebApi.Domain.Services.Interfaces
{
    public interface IUserService
    {
        public Task<UserDto> GetUserByEmail(string email);
        public Task<UserDto> RegisterUser(UserDto userToRegister, string password);
        public Task<UserDto> UpdateUser(int id, string? email, string? password);
    }
}
