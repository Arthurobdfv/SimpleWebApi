using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Common.Enums;
using SimpleWebApi.Common.Exceptions;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Domain.Services.Interfaces;
using SimpleWebApi.Infra.Models;
using SimpleWebApi.Infra.Repositories.Interfaces;

namespace SimpleWebApi.Domain.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IHashService _hashService;
        private readonly IMapper _mapper;

        public UserService(IRepository<User> userRepository, IMapper mapper, IHashService hashService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _hashService = hashService; 
        }

        public async Task<UserDto> GetUserByEmail(string email)
        {
            var existingUser = _userRepository.Find(x => x.Email == email).FirstOrDefault();
            if (existingUser == null)
            {
                throw new NotFoundException(TranslationKeys.UserNotFound);
            }
            return _mapper.Map<UserDto>(existingUser);
        }

        public async Task<UserDto> RegisterUser(UserDto userToRegister, string password)
        {
            var user = _mapper.Map<User>(userToRegister);
            _hashService.PopulateUserPasswordHash(user, password);
            var existingUser = _userRepository.Find(x => x.Email == user.Email).FirstOrDefault();
            if (existingUser != null)
            {
                throw new PreconditionException(TranslationKeys.UserAlreadyExists);
            }   
            await _userRepository.InsertAsync(user);
            await _userRepository.SaveAsync();
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> UpdateUser(int id, string? email, string? password)
        {
            var user = _userRepository.Find(x => x.Id == id).FirstOrDefault();
            if (user == null)
            {
                throw new NotFoundException(TranslationKeys.UserNotFound);
            }
            if (email != null)
            {
                user.Email = email;
            }
            if (password != null)
            {
                _hashService.PopulateUserPasswordHash(user, password);
            }
            await _userRepository.SaveAsync();
            return _mapper.Map<UserDto>(user);
        }
    }
}
