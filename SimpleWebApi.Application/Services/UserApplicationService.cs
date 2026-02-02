using SimpleWebApi.Application.Services.Interfaces;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Domain.Services.Interfaces;

namespace SimpleWebApi.Application.Services
{
    public class UserApplicationService : IUserApplicationService
    {
        private readonly IUserService _userService;

        public UserApplicationService(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<UserDto> GetUserAsync(string email)
        {
            return await _userService.GetUserByEmail(email);
        }

        public async Task<UserDto> RegisterUserAsync(UserDto user, string password)
        {
            return await _userService.RegisterUser(user, password);
        }

        public async Task<UserDto> UpdateUserAsync(int id, string? email, string? password)
        {
            return await _userService.UpdateUser(id, email, password);
        }
    }
}
