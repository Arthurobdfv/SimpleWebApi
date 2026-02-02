using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SimpleWebApi.Application.Services.Interfaces;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Models.UserModels;

namespace SimpleWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUserApplicationService _userApplicationService;
        public UserController(IMapper mapper, IUserApplicationService userApplicationService)
        {
            _mapper = mapper;
            _userApplicationService = userApplicationService;
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = _mapper.Map<UserDto>(request);
            var createdUser = await _userApplicationService.RegisterUserAsync(user, request.Password);

            return CreatedAtAction(nameof(Register), new { id = createdUser.Id }, _mapper.Map<RegisterUserResponse>(createdUser));
        }

        [HttpGet]
        public async Task<IActionResult> GetUser(GetUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await _userApplicationService.GetUserAsync(request.Email);
            return Ok(_mapper.Map<GetUserResponse>(user));
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateUser(UpdateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var updatedUser = await _userApplicationService.UpdateUserAsync(request.Id, request.Email, request.Password);
            return Ok(_mapper.Map<UpdateUserResponse>(updatedUser));
        }
    }
}
