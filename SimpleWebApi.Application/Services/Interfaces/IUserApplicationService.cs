using SimpleWebApi.Domain.Models;

namespace SimpleWebApi.Application.Services.Interfaces
{
    public interface IUserApplicationService
    {
        public Task<UserDto> RegisterUserAsync(UserDto request, string password);
        public Task<UserDto> GetUserAsync(string email);
        public Task<UserDto> UpdateUserAsync(int id, string? email, string? password);
    }
}
